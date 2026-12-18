using System.Reflection;

namespace SacThaoMoc.Core.Chat;

public sealed record KnowledgeChunk(string Source, string Content, string Normalized);

public sealed class KnowledgeLoader
{
    private const int MaxChunkLen = 800;
    private readonly List<KnowledgeChunk> _chunks;
    public string SystemPrompt { get; }

    public KnowledgeLoader()
    {
        var asm = typeof(KnowledgeLoader).Assembly;
        SystemPrompt = DocResource(asm, "Chat.SystemPrompt.vi.md")
            ?? "Bạn là Trợ lý Sắc Thảo Mộc. Trả lời tiếng Việt ngắn gọn, trung thực.";

        _chunks = [];
        var names = asm.GetManifestResourceNames()
            .Where(n => n.Contains(".Chat.Knowledge.", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.Ordinal))
            .OrderBy(n => n, StringComparer.Ordinal);

        foreach (var resName in names)
        {
            var text = DocResource(asm, resName, exactName: true);
            if (string.IsNullOrWhiteSpace(text)) continue;

            var shortName = resName.Split(".Chat.Knowledge.")[^1];
            foreach (var part in ChiaDoan(text, MaxChunkLen))
            {
                _chunks.Add(new KnowledgeChunk(shortName, part, TextNormalizer.BoDau(part)));
            }
        }
    }

    public IReadOnlyList<KnowledgeChunk> TatCaDoan() => _chunks;

    public IReadOnlyList<KnowledgeChunk> TimLienQuan(string cauHoi, int top = 3)
    {
        var tokens = TextNormalizer.TachTuKhoa(cauHoi);
        if (tokens.Count == 0) return _chunks.Take(top).ToList();

        return _chunks
            .Select(c => (Chunk: c, Score: tokens.Count(t => c.Normalized.Contains(t, StringComparison.Ordinal))))
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(top)
            .Select(x => x.Chunk)
            .ToList();
    }

    private static IEnumerable<string> ChiaDoan(string text, int maxLen)
    {
        var normalized = text.Replace("\r\n", "\n").Trim();
        if (normalized.Length <= maxLen)
        {
            yield return normalized;
            yield break;
        }

        var paragraphs = normalized.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        var current = "";
        foreach (var p in paragraphs)
        {
            var candidate = string.IsNullOrEmpty(current) ? p : $"{current}\n\n{p}";
            if (candidate.Length <= maxLen)
            {
                current = candidate;
            }
            else
            {
                if (!string.IsNullOrEmpty(current)) yield return current;
                current = p.Length <= maxLen ? p : p[..maxLen];
            }
        }
        if (!string.IsNullOrEmpty(current)) yield return current;
    }

    private static string? DocResource(Assembly asm, string suffixOrExact, bool exactName = false)
    {
        var name = exactName
            ? suffixOrExact
            : asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith(suffixOrExact, StringComparison.Ordinal));
        if (name is null) return null;
        using var stream = asm.GetManifestResourceStream(name);
        if (stream is null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
