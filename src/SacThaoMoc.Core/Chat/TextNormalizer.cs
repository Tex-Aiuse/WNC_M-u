using System.Globalization;
using System.Text;

namespace SacThaoMoc.Core.Chat;

public static class TextNormalizer
{
    public static string BoDau(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var formD = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;
            sb.Append(ch switch
            {
                'đ' => 'd',
                'Đ' => 'd',
                _ when char.IsLetterOrDigit(ch) || char.IsWhiteSpace(ch) || ch == '-' => ch,
                _ => ' ',
            });
        }

        // Thu gọn khoảng trắng
        return string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public static HashSet<string> TachTuKhoa(string? input)
    {
        var clean = BoDau(input);
        return clean.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 2)
            .ToHashSet(StringComparer.Ordinal);
    }
}
