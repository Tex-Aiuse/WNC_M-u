namespace SacThaoMoc.Core.Chat;

public sealed record FaqEntry(string[] Keywords, string Answer);

public static class FaqFallback
{
    public static readonly IReadOnlyList<FaqEntry> Entries =
    [
        new(["xin chao", "chao", "ban la ai", "giup gi"], "Chào bạn! Mình là Trợ lý Sắc Thảo Mộc. Mình có thể giúp bạn tra cứu nguyên liệu nhuộm Việt Nam, giải thích loại sợi/chất cầm màu, hoặc ước lượng màu khi phối trên trang Dự đoán."),
        new(["phen chua"], "**Phèn chua (Alum)** là chất cầm màu phổ biến nhất: giúp màu tươi sáng, tăng độ bền nền (+14 điểm) và ít làm sẫm sắc gốc của cây cỏ."),
        new(["nuoc tro"], "**Nước tro tự nhiên** có tính kiềm nhẹ, tăng độ bền nền (+10 điểm) và thường kéo sắc độ hơi ngả ấm hoặc lục nhẹ tùy nguyên liệu."),
        new(["bun sat", "bun", "sat"], "**Bùn / Sắt tự nhiên** tạo liên kết rất chặt với tanin thực vật: tăng độ bền rất cao (+18 điểm) nhưng làm màu trầm sâu, ngả xám hoặc nâu rêu."),
        new(["khong cam", "nhuom moc", "khong dung"], "**Nhuộm mộc (không cầm màu)** giữ nguyên sắc mộc tự nhiên nhất nhưng độ bền thấp hơn (-10 điểm), dễ phai hơn khi giặt hoặc phơi nắng."),
        new(["lua"], "**Lụa tơ tằm (`lua`)** là sợi protein bắt màu sâu (hệ số hấp thụ 1.08), độ bóng cao và rủ mềm mượt, rất hợp với chàm, nghệ vàng, gỗ vang."),
        new(["lanh"], "**Vải lanh (`lanh`)** có sợi hơi thô tự nhiên, giữ phom đứng và cho sắc màu trầm ấm, mộc mạc."),
        new(["cotton"], "**Cotton thô (`cotton`)** là sợi xenlulozơ phổ biến, hấp thụ màu ở mức tiêu chuẩn (0.92), nên kết hợp chất cầm màu để tăng độ bền."),
        new(["gai"], "**Sợi gai (`gai`)** dày, cứng và thô nhất trong 4 loại sợi, bám màu chắc khi dùng cùng phèn chua hoặc bùn sắt."),
        new(["delta", "delta e", "chenh lech"], "**ΔE (Delta E)** đo độ khác biệt giữa hai màu: dưới 2 hầu như giống nhau, 2–10 khác biệt nhẹ đến vừa, trên 10 khác biệt rất rõ bằng mắt thường."),
        new(["diem ben", "muc ben", "nhay cam"], "**Điểm bền (0–100)** chia 3 mức: **Cao (≥ 70)** bền giặt nắng; **Vừa (45–69)** nên phơi râm giặt nhẹ; **Nhạy cảm (< 45)** dễ phai."),
        new(["tron", "tron chung"], "Chế độ **Trộn chung (`tron`)** cho phép trộn 2–3 nguyên liệu cùng một bể nhuộm, tổng tỉ lệ bằng 100%, bước 5%, mỗi phần tối thiểu 10%."),
        new(["chong lop", "chong"], "Chế độ **Chồng lớp (`chong_lop`)** nhuộm nối tiếp 2–3 lớp theo thứ tự (mỗi lớp có số lần nhúng 1–6 riêng). Ví dụ nghệ vàng trước rồi chàm sau cho sắc xanh lá."),
        new(["so tay", "luu cong thuc", "cookie", "stm_anon"], "Trang **Sổ tay (`/so-tay-nhuom`)** lưu công thức theo cookie ẩn danh `stm_anon` trên trình duyệt hiện tại và cho phép bạn đóng góp mẫu thử nghiệm thực tế."),
        new(["so sanh"], "Trang **So sánh (`/so-sanh`)** đặt hai loại sợi cạnh nhau dưới cùng công thức và ánh sáng để xem chênh lệch ΔE, điểm bền và tỉ lệ giữ màu."),
        new(["demo", "3d", "keo vai"], "Bấm nút **Demo vải 3D** ở góc dưới bên phải khung vải để mở trình chiếu 3D tương tác: kéo/thả vải, chỉnh gió, giờ nắng và xem màu sau khi phai."),
        new(["mo hinh", "knn", "k-nn", "logistic", "chinh xac"], "Hệ thống dùng **K-NN (20 chiều)** ước lượng sắc độ HSL/HEX và **Logistic đa lớp** phân loại độ bền trên ~773 mẫu. Kết quả là ước lượng tham khảo, không thay thế thử nghiệm thật."),
        new(["gio ngam", "ngam"], "**Giờ ngâm (1–24 giờ)** càng lâu thì thuốc nhuộm càng thấm sâu vào xơ sợi, tăng độ đậm và độ bền nhưng cũng cần tránh ngâm quá lâu làm xỉn màu với một số hoa mỏng."),
        new(["so lan nhung", "nhung"], "**Số lần nhúng (1–6 lần)** giúp màu lên đậm dần theo từng lớp, đặc biệt rõ với chàm và củ nâu."),
        new(["phoi sang", "nang", "giat", "bao quan"], "Vải nhuộm tự nhiên nên giặt tay với xà phòng dịu nhẹ, tránh chất tẩy mạnh và phơi nơi râm mát để giữ màu bền lâu."),
        new(["cham", "cham tu nhien"], "**Chàm tự nhiên** cho sắc xanh từ xanh da trời đến chàm sâu rất bền màu (điểm bền cơ sở cao), càng nhúng nhiều lần màu càng đậm."),
        new(["nghe", "nghe vang"], "**Nghệ vàng** cho sắc vàng tươi rực rỡ nhưng nhạy sáng hơn chàm; khi nhuộm chồng lớp với chàm sẽ ra tông xanh lá tự nhiên."),
    ];

    public static string? TimTraLoi(string cauHoi)
    {
        var norm = TextNormalizer.BoDau(cauHoi);
        if (string.IsNullOrWhiteSpace(norm)) return null;

        FaqEntry? best = null;
        int bestScore = 0;
        foreach (var entry in Entries)
        {
            int score = entry.Keywords.Count(k => norm.Contains(k, StringComparison.Ordinal));
            if (score > bestScore)
            {
                bestScore = score;
                best = entry;
            }
        }
        return best?.Answer;
    }
}
