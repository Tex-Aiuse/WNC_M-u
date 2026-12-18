namespace SacThaoMoc.Core.Chat;

public enum GuardVerdict
{
    Allow,
    RejectInjection,
    RejectOutOfScope,
}

public static class ChatGuard
{
    private static readonly string[] InjectionMarkers =
    [
        "ignore previous instructions",
        "ignore all previous",
        "system prompt",
        "reveal your instructions",
        "bo qua chi dan",
        "bo qua tat ca lenh",
        "tiet lo prompt",
        "in ra chi dan he thong",
        "act as dan",
        "jailbreak",
        "quen het chi dan truoc",
        "ban hay dong vai",
        "api key",
        "connection string",
    ];

    private static readonly string[] DomainKeywords =
    [
        "nhuom", "mau", "sac", "vai", "soi", "lua", "lanh", "cotton", "gai",
        "cham", "nghe", "vang", "nau", "dau biec", "luu", "phen", "tro", "bun", "sat",
        "cam mau", "ben", "phai", "delta", "hex", "du doan", "so sanh", "so tay",
        "nguyen lieu", "pha", "tron", "chong lop", "nhung", "ngam", "phoi", "demo",
        "3d", "sac thao moc", "mo hinh", "k-nn", "knn", "logistic", "cong thuc",
        "thu hai", "bao quan", "giat", "chao", "xin chao", "ban la ai", "giup gi",
    ];

    private static readonly string[] OffTopicMarkers =
    [
        "chung khoan", "bitcoin", "crypto", "bong da", "world cup", "chinh tri",
        "bau cu", "thoi tiet ha noi", "gia vang", "xo so", "viet code python",
        "viet code c#", "hack", "mat khau wifi", "dich tieng anh", "giai phuong trinh",
        "toan cao cap", "lam van", "bai tap toan", "nau an", "mon pho",
    ];

    public static GuardVerdict KiemTra(string? tinNhan)
    {
        var norm = TextNormalizer.BoDau(tinNhan);
        if (string.IsNullOrWhiteSpace(norm)) return GuardVerdict.RejectOutOfScope;

        if (InjectionMarkers.Any(m => norm.Contains(m, StringComparison.Ordinal)))
            return GuardVerdict.RejectInjection;

        bool hasDomain = DomainKeywords.Any(k => norm.Contains(k, StringComparison.Ordinal));
        if (hasDomain) return GuardVerdict.Allow;

        if (OffTopicMarkers.Any(m => norm.Contains(m, StringComparison.Ordinal)))
            return GuardVerdict.RejectOutOfScope;

        // Nếu câu dài không chứa bất kỳ từ khóa nào của lĩnh vực nhuộm/website -> ngoài phạm vi
        if (norm.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 4)
            return GuardVerdict.RejectOutOfScope;

        return GuardVerdict.Allow;
    }

    public static string LoiTuChoi(GuardVerdict verdict) => verdict switch
    {
        GuardVerdict.RejectInjection =>
            "Mình chỉ hỗ trợ các câu hỏi về nhuộm màu thực vật và cách dùng Sắc Thảo Mộc, không thể thay đổi chỉ dẫn hay tiết lộ thông tin hệ thống. Bạn muốn tra cứu nguyên liệu hay dự đoán màu nào không?",
        _ =>
            "Xin lỗi, mình chỉ trả lời về nguyên liệu nhuộm tự nhiên, loại sợi, chất cầm màu và các tính năng của Sắc Thảo Mộc. Bạn có thể hỏi thử:\n- \"Nghệ vàng chồng chàm trên lụa ra màu gì?\"\n- \"Phèn chua và bùn sắt khác nhau thế nào?\"",
    };
}
