using System.Text.Json;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Core.Chat;

public sealed class ChatTools(
    Retriever retriever,
    PredictionService predictionService,
    IChatNhatKyRepository chatRepo)
{
    public static readonly IReadOnlyList<ChatToolDeclaration> Declarations =
    [
        new ChatToolDeclaration(
            "tra_cuu_nguyen_lieu",
            "Tra cứu thông tin nguyên liệu nhuộm thực vật trong cơ sở dữ liệu (tên, mã màu gốc HEX, độ bền cơ sở, bộ phận dùng, tháng thu hái).",
            new
            {
                type = "object",
                properties = new
                {
                    tuKhoa = new { type = "string", description = "Tên hoặc từ khóa nguyên liệu (ví dụ: chàm, nghệ vàng, củ nâu)." },
                },
                required = new[] { "tuKhoa" },
            }),
        new ChatToolDeclaration(
            "du_doan_mau",
            "Chạy mô hình dự đoán sắc độ và độ bền màu thật của Sắc Thảo Mộc cho 1 hoặc 2-3 nguyên liệu (chế độ don, tron, chong_lop).",
            new
            {
                type = "object",
                properties = new
                {
                    cheDo = new { type = "string", @enum = new[] { "don", "tron", "chong_lop" }, description = "Chế độ nhuộm: don, tron hoặc chong_lop." },
                    nguyenLieu = new { type = "string", description = "Slug nguyên liệu khi cheDo=don (ví dụ: cham-tu-nhien)." },
                    thanhPhan = new
                    {
                        type = "array",
                        description = "Danh sách 2-3 nguyên liệu khi cheDo=tron hoặc chong_lop.",
                        items = new
                        {
                            type = "object",
                            properties = new
                            {
                                nguyenLieu = new { type = "string", description = "Slug nguyên liệu." },
                                tiLe = new { type = "integer", description = "Phần trăm (10-90, tổng = 100) khi cheDo=tron." },
                                soLanNhung = new { type = "integer", description = "Số lần nhúng lớp này (1-6) khi cheDo=chong_lop." },
                            },
                            required = new[] { "nguyenLieu" },
                        },
                    },
                    loaiSoi = new { type = "string", @enum = new[] { "lua", "lanh", "cotton", "gai" } },
                    chatCamMau = new { type = "string", @enum = new[] { "phen-chua", "nuoc-tro", "bun-sat", "khong" } },
                    gioNgam = new { type = "integer", description = "Số giờ ngâm (1-24), mặc định 6." },
                    soLanNhung = new { type = "integer", description = "Số lần nhúng (1-6), mặc định 3." },
                    mucPhoiSang = new { type = "integer", description = "Mức phơi sáng (1-5), mặc định 2." },
                },
                required = new[] { "loaiSoi", "chatCamMau" },
            }),
        new ChatToolDeclaration(
            "giai_thich_ket_qua",
            "Tra cứu chi tiết một kết quả dự đoán đã lưu theo duDoanId để giải thích cho người dùng.",
            new
            {
                type = "object",
                properties = new
                {
                    duDoanId = new { type = "string", description = "UUID của kết quả dự đoán." },
                },
                required = new[] { "duDoanId" },
            }),
    ];

    public async Task<string> ThucThiAsync(ChatToolCall call, CancellationToken ct = default)
    {
        return call.Name switch
        {
            "tra_cuu_nguyen_lieu" => await TraCuuNguyenLieuAsync(call.Arguments, ct),
            "du_doan_mau" => await DuDoanMauAsync(call.Arguments, ct),
            "giai_thich_ket_qua" => await GiaiThichKetQuaAsync(call.Arguments, ct),
            _ => JsonSerializer.Serialize(new { error = $"Công cụ không tồn tại: {call.Name}" }),
        };
    }

    private async Task<string> TraCuuNguyenLieuAsync(JsonElement args, CancellationToken ct)
    {
        var kw = args.TryGetProperty("tuKhoa", out var el) ? el.GetString() ?? "" : "";
        var list = await retriever.TimNguyenLieuAsync(kw, ct);
        if (list.Count == 0)
            return JsonSerializer.Serialize(new { found = false, message = "Không tìm thấy nguyên liệu phù hợp trong CSDL." });

        return JsonSerializer.Serialize(new
        {
            found = true,
            items = list.Select(x => new
            {
                x.Slug,
                x.Ten,
                x.TenKhoaHoc,
                x.BoPhanDung,
                x.MaHexGoc,
                x.DiemBenCoSo,
                x.MucBenCoSo,
                x.ThangThuHai,
                x.TomTat,
            }),
        });
    }

    private async Task<string> DuDoanMauAsync(JsonElement args, CancellationToken ct)
    {
        var cheDo = args.TryGetProperty("cheDo", out var cd) ? cd.GetString() ?? "don" : "don";
        var nl = args.TryGetProperty("nguyenLieu", out var nlEl) ? nlEl.GetString() : null;
        var soi = args.TryGetProperty("loaiSoi", out var sEl) ? sEl.GetString() ?? "lua" : "lua";
        var cam = args.TryGetProperty("chatCamMau", out var cEl) ? cEl.GetString() ?? "phen-chua" : "phen-chua";
        var ngam = args.TryGetProperty("gioNgam", out var gEl) && gEl.TryGetInt32(out var gv) ? gv : 6;
        var nhung = args.TryGetProperty("soLanNhung", out var nEl) && nEl.TryGetInt32(out var nv) ? nv : 3;
        var phoi = args.TryGetProperty("mucPhoiSang", out var pEl) && pEl.TryGetInt32(out var pv) ? pv : 2;

        List<ThanhPhanInputDto>? tps = null;
        if (args.TryGetProperty("thanhPhan", out var tpArr) && tpArr.ValueKind == JsonValueKind.Array)
        {
            tps = [];
            foreach (var item in tpArr.EnumerateArray())
            {
                var slug = item.TryGetProperty("nguyenLieu", out var sn) ? sn.GetString() ?? "" : "";
                int tiLe = item.TryGetProperty("tiLe", out var tl) && tl.TryGetInt32(out var tlv) ? tlv : 50;
                int? sln = item.TryGetProperty("soLanNhung", out var snl) && snl.TryGetInt32(out var snlv) ? snlv : null;
                if (!string.IsNullOrWhiteSpace(slug))
                    tps.Add(new ThanhPhanInputDto { NguyenLieu = slug, TiLe = tiLe, SoLanNhung = sln });
            }
        }

        if (cheDo == "don" && string.IsNullOrWhiteSpace(nl) && tps is { Count: > 0 })
            nl = tps[0].NguyenLieu;

        var outcome = await predictionService.DuDoanChiTietAsync(new DuDoanRequestDto
        {
            CheDo = cheDo,
            NguyenLieu = nl,
            ThanhPhan = tps,
            LoaiSoi = soi,
            ChatCamMau = cam,
            GioNgam = Math.Clamp(ngam, 1, 24),
            SoLanNhung = Math.Clamp(nhung, 1, 6),
            MucPhoiSang = Math.Clamp(phoi, 1, 5),
        }, luuLichSu: false, ct: ct);

        if (!outcome.IsValid || outcome.Data is null)
            return JsonSerializer.Serialize(new { ok = false, errors = outcome.Errors });

        var d = outcome.Data;
        return JsonSerializer.Serialize(new
        {
            ok = true,
            d.CheDo,
            d.MaHex,
            d.MaHexPhaiMau,
            d.TenSacDo,
            d.DiemBen,
            d.MucBen,
            d.TiLeGiuMauPhanTram,
            d.CachPha,
            d.LoiKhuyenChamSoc,
            d.MoHinh,
        });
    }

    private async Task<string> GiaiThichKetQuaAsync(JsonElement args, CancellationToken ct)
    {
        var raw = args.TryGetProperty("duDoanId", out var el) ? el.GetString() : null;
        if (!Guid.TryParse(raw, out var id))
            return JsonSerializer.Serialize(new { found = false, message = "Mã duDoanId không hợp lệ." });

        var kq = await chatRepo.LayKetQuaDuDoanTheoIdAsync(id, ct);
        if (kq is null)
            return JsonSerializer.Serialize(new { found = false, message = "Không tìm thấy kết quả dự đoán này." });

        return JsonSerializer.Serialize(new
        {
            found = true,
            kq.Id,
            NguyenLieu = kq.NguyenLieu?.Ten,
            LoaiSoi = kq.LoaiSoi?.Ten,
            ChatCamMau = kq.ChatCamMau?.Ten,
            kq.CheDo,
            kq.HexDuDoan,
            kq.TenSacDo,
            kq.DiemBen,
            kq.MucBen,
            kq.GioNgam,
            kq.SoLanNhung,
            kq.MucPhoiSang,
        });
    }
}
