using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SacThaoMoc.Core.Chat;

namespace SacThaoMoc.Web.Chat;

public sealed class GeminiChatModel : IChatModel
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly HttpClient _http;
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly ILogger<GeminiChatModel> _logger;

    public GeminiChatModel(HttpClient http, IConfiguration config, ILogger<GeminiChatModel> logger)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(20);
        _apiKey = config["Gemini:ApiKey"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        _model = string.IsNullOrWhiteSpace(config["Gemini:Model"]) ? "gemini-2.5-flash" : config["Gemini:Model"]!;
        _logger = logger;
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_apiKey);

    public async Task<ChatModelReply> HoanThanhAsync(ChatModelRequest request, CancellationToken ct = default)
    {
        if (!IsConfigured)
            return new ChatModelReply(false, null, [], 0, 0, "not_configured", "Chưa cấu hình Gemini:ApiKey");

        var contents = new List<object>();
        foreach (var m in request.Messages)
        {
            if (m.Role == "user")
            {
                contents.Add(new { role = "user", parts = new object[] { new { text = m.Text ?? "" } } });
            }
            else if (m.Role == "assistant")
            {
                var parts = new List<object>();
                if (!string.IsNullOrWhiteSpace(m.Text)) parts.Add(new { text = m.Text });
                if (m.ToolCalls != null)
                {
                    foreach (var tc in m.ToolCalls)
                        parts.Add(new { functionCall = new { name = tc.Name, args = tc.Arguments } });
                }
                contents.Add(new { role = "model", parts });
            }
            else if (m.Role == "tool")
            {
                using var respDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(m.ToolResponseJson) ? "{}" : m.ToolResponseJson);
                contents.Add(new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new
                        {
                            functionResponse = new
                            {
                                name = m.ToolName ?? "tool",
                                response = respDoc.RootElement.Clone(),
                            },
                        },
                    },
                });
            }
        }

        var payload = new
        {
            systemInstruction = new { parts = new object[] { new { text = request.SystemPrompt } } },
            contents,
            tools = request.Tools.Count > 0
                ? new object[]
                {
                    new
                    {
                        functionDeclarations = request.Tools.Select(t => new
                        {
                            name = t.Name,
                            description = t.Description,
                            parameters = t.ParametersSchema,
                        }),
                    },
                }
                : null,
            generationConfig = new
            {
                maxOutputTokens = request.MaxTokens,
                temperature = 0.35,
            },
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(_model)}:generateContent?key={Uri.EscapeDataString(_apiKey!)}";
        var jsonBody = JsonSerializer.Serialize(payload, JsonOpts);

        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                using var resp = await _http.PostAsync(url, content, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (resp.StatusCode == HttpStatusCode.TooManyRequests || (int)resp.StatusCode >= 500)
                {
                    if (attempt == 0)
                    {
                        await Task.Delay(500, ct);
                        continue;
                    }
                    return new ChatModelReply(false, null, [], 0, 0, "het_han_muc", $"Gemini trả mã {(int)resp.StatusCode}");
                }

                if (!resp.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini API error {Status}: {Body}", (int)resp.StatusCode, body.Length > 200 ? body[..200] : body);
                    return new ChatModelReply(false, null, [], 0, 0, "api_error", $"Gemini lỗi {(int)resp.StatusCode}");
                }

                return PhanTichPhanHoi(body);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (attempt == 0) continue;
                _logger.LogWarning(ex, "Gemini request failed");
                return new ChatModelReply(false, null, [], 0, 0, "network_error", ex.Message);
            }
        }

        return new ChatModelReply(false, null, [], 0, 0, "unknown", "Không thể gọi Gemini.");
    }

    private static ChatModelReply PhanTichPhanHoi(string body)
    {
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        int tokenIn = 0, tokenOut = 0;
        if (root.TryGetProperty("usageMetadata", out var usage))
        {
            if (usage.TryGetProperty("promptTokenCount", out var p)) tokenIn = p.GetInt32();
            if (usage.TryGetProperty("candidatesTokenCount", out var c)) tokenOut = c.GetInt32();
        }

        var textParts = new List<string>();
        var toolCalls = new List<ChatToolCall>();

        if (root.TryGetProperty("candidates", out var cands) && cands.GetArrayLength() > 0)
        {
            var first = cands[0];
            if (first.TryGetProperty("content", out var cont) && cont.TryGetProperty("parts", out var parts))
            {
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                        textParts.Add(t.GetString() ?? "");

                    if (part.TryGetProperty("functionCall", out var fc))
                    {
                        var name = fc.TryGetProperty("name", out var nEl) ? nEl.GetString() ?? "" : "";
                        var args = fc.TryGetProperty("args", out var aEl)
                            ? aEl.Clone()
                            : JsonDocument.Parse("{}").RootElement.Clone();
                        if (!string.IsNullOrWhiteSpace(name))
                            toolCalls.Add(new ChatToolCall(name, args));
                    }
                }
            }
        }

        return new ChatModelReply(true, string.Join("", textParts), toolCalls, tokenIn, tokenOut);
    }
}
