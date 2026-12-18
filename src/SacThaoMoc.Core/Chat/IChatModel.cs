using System.Text.Json;

namespace SacThaoMoc.Core.Chat;

public sealed record ChatMessageDto(string VaiTro, string NoiDung);

public sealed record ChatNguCanhDto(string? Trang = null, Guid? DuDoanId = null);

public sealed class ChatRequestDto
{
    public string TinNhan { get; set; } = string.Empty;
    public List<ChatMessageDto>? LichSu { get; set; }
    public ChatNguCanhDto? NguCanh { get; set; }
}

public sealed record ChatToolDeclaration(
    string Name,
    string Description,
    object ParametersSchema);

public sealed record ChatToolCall(
    string Name,
    JsonElement Arguments);

public sealed record ChatModelMessage(
    string Role, // "user" | "assistant" | "tool"
    string? Text = null,
    IReadOnlyList<ChatToolCall>? ToolCalls = null,
    string? ToolName = null,
    string? ToolResponseJson = null);

public sealed record ChatModelRequest(
    string SystemPrompt,
    IReadOnlyList<ChatModelMessage> Messages,
    IReadOnlyList<ChatToolDeclaration> Tools,
    int MaxTokens = 600);

public sealed record ChatModelReply(
    bool Success,
    string? Text,
    IReadOnlyList<ChatToolCall> ToolCalls,
    int TokenVao,
    int TokenRa,
    string? ErrorCode = null,
    string? ErrorMessage = null);

public interface IChatModel
{
    bool IsConfigured { get; }
    Task<ChatModelReply> HoanThanhAsync(ChatModelRequest request, CancellationToken ct = default);
}
