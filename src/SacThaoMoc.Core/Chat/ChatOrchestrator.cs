using System.Text;
using System.Text.Json;

namespace SacThaoMoc.Core.Chat;

public sealed record ChatTurnResult(
    bool Success,
    string Answer,
    int TokenVao,
    int TokenRa,
    bool BiTuChoi,
    string? ErrorCode = null);

public sealed class ChatOrchestrator(
    IChatModel chatModel,
    KnowledgeLoader knowledge,
    Retriever retriever,
    ChatTools tools)
{
    private const int MaxToolRounds = 3;
    private const int MaxHistoryTurns = 8;

    public async Task<ChatTurnResult> XuLyAsync(
        ChatRequestDto req,
        Func<string, string, Task>? onEvent = null,
        CancellationToken ct = default)
    {
        var tinNhan = (req.TinNhan ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(tinNhan) || tinNhan.Length > 500)
        {
            return new ChatTurnResult(false, "Tin nhắn phải dài từ 1 đến 500 ký tự.", 0, 0, true, "invalid_input");
        }

        var verdict = ChatGuard.KiemTra(tinNhan);
        if (verdict != GuardVerdict.Allow)
        {
            var msg = ChatGuard.LoiTuChoi(verdict);
            if (onEvent != null) await PhatChuAsync(msg, onEvent);
            return new ChatTurnResult(true, msg, 0, 0, true, "tu_choi_ngoai_pham_vi");
        }

        // 1. Truy xuất tri thức + dữ liệu thật từ DB
        var kb = knowledge.TimLienQuan(tinNhan, top: 3);
        var dbData = await retriever.TruyXuatTheoCauHoiAsync(tinNhan, ct);

        var contextSb = new StringBuilder();
        contextSb.AppendLine("<du_lieu>");
        if (req.NguCanh != null)
        {
            contextSb.AppendLine($"Trang hiện tại: {req.NguCanh.Trang ?? "khong-ro"}");
            if (req.NguCanh.DuDoanId is Guid did)
                contextSb.AppendLine($"duDoanId đang xem: {did}");
        }
        if (dbData.NguyenLieus.Count > 0)
        {
            contextSb.AppendLine("Nguyên liệu khớp trong DB:");
            foreach (var nl in dbData.NguyenLieus)
                contextSb.AppendLine($"- {nl.Ten} (slug={nl.Slug}, hex={nl.MaHexGoc}, bền={nl.DiemBenCoSo}/{nl.MucBenCoSo}, bộ phận={nl.BoPhanDung}): {nl.TomTat}");
        }
        if (dbData.LoaiSois.Count > 0)
        {
            contextSb.AppendLine("Loại sợi khớp:");
            foreach (var s in dbData.LoaiSois)
                contextSb.AppendLine($"- {s.Ten} (ma={s.Ma}, hấp thụ={s.HeSoHapThu}, cộng bền={s.DiemCongBen})");
        }
        if (dbData.ChatCamMaus.Count > 0)
        {
            contextSb.AppendLine("Chất cầm màu khớp:");
            foreach (var c in dbData.ChatCamMaus)
                contextSb.AppendLine($"- {c.Ten} (ma={c.Ma}, lệch bền={c.LechBen})");
        }
        if (kb.Count > 0)
        {
            contextSb.AppendLine("Tài liệu nội bộ:");
            foreach (var chunk in kb)
                contextSb.AppendLine($"[{chunk.Source}] {chunk.Content}");
        }
        contextSb.AppendLine("</du_lieu>");

        // Nếu chưa cấu hình API key Gemini -> dùng bộ trả lời cục bộ kết hợp tra cứu/dự đoán thật
        if (!chatModel.IsConfigured)
        {
            var local = await TraLoiCucBoThongMinhAsync(tinNhan, req.NguCanh, dbData, onEvent, ct);
            if (onEvent != null) await PhatChuAsync(local, onEvent);
            return new ChatTurnResult(true, local, 0, 0, false);
        }

        // 2. Gọi IChatModel với vòng lặp tool-use <= 3 lượt
        var messages = new List<ChatModelMessage>();
        if (req.LichSu != null)
        {
            foreach (var h in req.LichSu.TakeLast(MaxHistoryTurns))
            {
                if (string.IsNullOrWhiteSpace(h.NoiDung)) continue;
                var role = h.VaiTro == "assistant" ? "assistant" : "user";
                messages.Add(new ChatModelMessage(role, h.NoiDung.Trim()));
            }
        }
        messages.Add(new ChatModelMessage("user", $"{contextSb}\n\nCâu hỏi người dùng: {tinNhan}"));

        int totalIn = 0, totalOut = 0;
        for (int round = 0; round <= MaxToolRounds; round++)
        {
            var reply = await chatModel.HoanThanhAsync(
                new ChatModelRequest(knowledge.SystemPrompt, messages, ChatTools.Declarations, 600),
                ct);

            totalIn += reply.TokenVao;
            totalOut += reply.TokenRa;

            if (!reply.Success)
            {
                // Dự phòng khi API lỗi / hết quota miễn phí
                var fallback = await TraLoiCucBoThongMinhAsync(tinNhan, req.NguCanh, dbData, onEvent, ct);
                var note = $"{fallback}\n\n_(Ghi chú: Dịch vụ AI trực tuyến đang tạm nghỉ, câu trả lời được tổng hợp từ dữ liệu cục bộ của Sắc Thảo Mộc.)_";
                if (onEvent != null) await PhatChuAsync(note, onEvent);
                return new ChatTurnResult(true, note, totalIn, totalOut, false);
            }

            if (reply.ToolCalls.Count == 0 || round == MaxToolRounds)
            {
                var finalText = string.IsNullOrWhiteSpace(reply.Text)
                    ? await TraLoiCucBoThongMinhAsync(tinNhan, req.NguCanh, dbData, onEvent, ct)
                    : reply.Text.Trim();
                if (onEvent != null) await PhatChuAsync(finalText, onEvent);
                return new ChatTurnResult(true, finalText, totalIn, totalOut, false);
            }

            messages.Add(new ChatModelMessage("assistant", reply.Text, reply.ToolCalls));
            foreach (var call in reply.ToolCalls)
            {
                if (onEvent != null)
                    await onEvent("cong-cu", JsonSerializer.Serialize(new { ten = call.Name }));
                var toolJson = await tools.ThucThiAsync(call, ct);
                messages.Add(new ChatModelMessage("tool", ToolName: call.Name, ToolResponseJson: toolJson));
            }
        }

        var fallbackEnd = await TraLoiCucBoThongMinhAsync(tinNhan, req.NguCanh, dbData, onEvent, ct);
        if (onEvent != null) await PhatChuAsync(fallbackEnd, onEvent);
        return new ChatTurnResult(true, fallbackEnd, totalIn, totalOut, false);
    }

    private async Task<string> TraLoiCucBoThongMinhAsync(
        string tinNhan,
        ChatNguCanhDto? nguCanh,
        RetrievalResult dbData,
        Func<string, string, Task>? onEvent,
        CancellationToken ct)
    {
        // Nếu đang hỏi về kết quả vừa dự đoán
        if (nguCanh?.DuDoanId is Guid did && TextNormalizer.BoDau(tinNhan).Contains("ket qua", StringComparison.Ordinal))
        {
            if (onEvent != null) await onEvent("cong-cu", JsonSerializer.Serialize(new { ten = "giai_thich_ket_qua" }));
            using var doc = JsonDocument.Parse(JsonSerializer.Serialize(new { duDoanId = did.ToString() }));
            var raw = await tools.ThucThiAsync(new ChatToolCall("giai_thich_ket_qua", doc.RootElement), ct);
            using var res = JsonDocument.Parse(raw);
            if (res.RootElement.TryGetProperty("found", out var f) && f.GetBoolean())
            {
                var r = res.RootElement;
                return $"Kết quả bạn đang xem: **{r.GetProperty("TenSacDo").GetString()}** (`{r.GetProperty("HexDuDoan").GetString()}`), " +
                       $"nguyên liệu **{r.GetProperty("NguyenLieu").GetString()}** trên **{r.GetProperty("LoaiSoi").GetString()}** " +
                       $"(cầm màu: {r.GetProperty("ChatCamMau").GetString()}), điểm bền **{r.GetProperty("DiemBen").GetInt32()}/100**. " +
                       $"Đây là ước lượng từ mô hình K-NN/Logistic để bạn tham khảo trước khi thử mẫu thật.";
            }
        }

        // Nếu hỏi pha/ra màu gì với 1-2 nguyên liệu có trong DB -> chạy dự đoán thật!
        var norm = TextNormalizer.BoDau(tinNhan);
        bool hoiMau = norm.Contains("ra mau", StringComparison.Ordinal) || norm.Contains("mau gi", StringComparison.Ordinal) ||
                      norm.Contains("du doan", StringComparison.Ordinal) || norm.Contains("chong", StringComparison.Ordinal) ||
                      norm.Contains("tron", StringComparison.Ordinal);
        if (hoiMau && dbData.NguyenLieus.Count >= 1)
        {
            if (onEvent != null) await onEvent("cong-cu", JsonSerializer.Serialize(new { ten = "du_doan_mau" }));
            var soi = dbData.LoaiSois.FirstOrDefault()?.Ma ?? "lua";
            var cam = dbData.ChatCamMaus.FirstOrDefault()?.Ma ?? "phen-chua";
            object argsObj = dbData.NguyenLieus.Count >= 2
                ? new
                {
                    cheDo = norm.Contains("tron", StringComparison.Ordinal) ? "tron" : "chong_lop",
                    thanhPhan = dbData.NguyenLieus.Take(2).Select(x => new { nguyenLieu = x.Slug, tiLe = 50, soLanNhung = 2 }).ToArray(),
                    loaiSoi = soi,
                    chatCamMau = cam,
                }
                : new
                {
                    cheDo = "don",
                    nguyenLieu = dbData.NguyenLieus[0].Slug,
                    loaiSoi = soi,
                    chatCamMau = cam,
                };
            using var doc = JsonDocument.Parse(JsonSerializer.Serialize(argsObj));
            var raw = await tools.ThucThiAsync(new ChatToolCall("du_doan_mau", doc.RootElement), ct);
            using var res = JsonDocument.Parse(raw);
            if (res.RootElement.TryGetProperty("ok", out var ok) && ok.GetBoolean())
            {
                var r = res.RootElement;
                return $"Theo mô hình Sắc Thảo Mộc: **{r.GetProperty("TenSacDo").GetString()}** (`{r.GetProperty("MaHex").GetString()}`), " +
                       $"điểm bền **{r.GetProperty("DiemBen").GetInt32()}/100** (giữ màu ~{r.GetProperty("TiLeGiuMauPhanTram").GetInt32()}%). " +
                       $"{r.GetProperty("CachPha").GetString()} _(Ước lượng tham khảo, bạn nên thử mẫu nhỏ thực tế.)_";
            }
        }

        if (dbData.NguyenLieus.Count > 0)
        {
            var nl = dbData.NguyenLieus[0];
            return $"**{nl.Ten}** (*{nl.TenKhoaHoc ?? "thực vật tự nhiên"}*, bộ phận dùng: {nl.BoPhanDung}) có màu gốc `{nl.MaHexGoc}`, " +
                   $"độ bền cơ sở **{nl.DiemBenCoSo}/100** ({nl.MucBenCoSo}). {nl.TomTat}";
        }

        var faq = FaqFallback.TimTraLoi(tinNhan);
        if (!string.IsNullOrWhiteSpace(faq)) return faq;

        return "Mình có thể hỗ trợ tra cứu nguyên liệu (ví dụ: chàm, nghệ vàng, củ nâu, gỗ vang), giải thích sợi/chất cầm màu hoặc dự đoán màu phối. Bạn muốn hỏi cụ thể nguyên liệu nào?";
    }

    private static async Task PhatChuAsync(string text, Func<string, string, Task> onEvent)
    {
        const int step = 28;
        for (int i = 0; i < text.Length; i += step)
        {
            var chunk = text.Substring(i, Math.Min(step, text.Length - i));
            await onEvent("chu", JsonSerializer.Serialize(new { t = chunk }));
        }
    }
}
