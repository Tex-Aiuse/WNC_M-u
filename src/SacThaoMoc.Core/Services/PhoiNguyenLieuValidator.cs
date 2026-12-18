using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public sealed record ThanhPhanDaGiai(
    NguyenLieu NguyenLieu,
    int TiLe,
    int SoLanNhung);

public static class PhoiNguyenLieuValidator
{
    public static async Task<(string CheDo, List<ThanhPhanDaGiai> ThanhPhans, Dictionary<string, string[]> Errors)> GiaiVaKiemTraAsync(
        string? cheDoRaw,
        string? nguyenLieuDon,
        IReadOnlyList<ThanhPhanInputDto>? thanhPhanInputs,
        int soLanNhungChung,
        INguyenLieuRepository nguyenLieuRepo,
        CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string[]>();
        var cheDo = string.IsNullOrWhiteSpace(cheDoRaw) ? "don" : cheDoRaw.Trim().ToLowerInvariant();
        if (cheDo is not ("don" or "tron" or "chong_lop"))
        {
            errors["cheDo"] = ["Chế độ phải là don, tron hoặc chong_lop"];
            return (cheDo, [], errors);
        }

        // Chế độ đơn (1.0 compatible)
        if (cheDo == "don")
        {
            var slug = !string.IsNullOrWhiteSpace(nguyenLieuDon)
                ? nguyenLieuDon.Trim().ToLowerInvariant()
                : thanhPhanInputs is { Count: > 0 }
                    ? thanhPhanInputs[0].NguyenLieu.Trim().ToLowerInvariant()
                    : string.Empty;

            if (string.IsNullOrWhiteSpace(slug))
            {
                errors["nguyenLieu"] = ["Vui lòng chọn nguyên liệu"];
                return (cheDo, [], errors);
            }

            var nl = await nguyenLieuRepo.LayTheoSlugAsync(slug, ct);
            if (nl is null)
            {
                errors["nguyenLieu"] = ["Nguyên liệu không tồn tại"];
                return (cheDo, [], errors);
            }

            return (cheDo, [new ThanhPhanDaGiai(nl, 100, soLanNhungChung)], errors);
        }

        // Chế độ phối: tron | chong_lop
        if (thanhPhanInputs is null || thanhPhanInputs.Count < 2)
        {
            errors["thanhPhan"] = [cheDo == "chong_lop"
                ? "Nhuộm chồng lớp cần tối thiểu 2 lớp nguyên liệu"
                : "Trộn chung bể cần tối thiểu 2 nguyên liệu"];
            return (cheDo, [], errors);
        }

        if (thanhPhanInputs.Count > 3)
        {
            errors["thanhPhan"] = ["Chỉ hỗ trợ tối đa 3 nguyên liệu trong một công thức"];
            return (cheDo, [], errors);
        }

        var seenSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var resolved = new List<ThanhPhanDaGiai>(thanhPhanInputs.Count);
        int sumTiLe = 0;

        for (int i = 0; i < thanhPhanInputs.Count; i++)
        {
            var tp = thanhPhanInputs[i];
            var slug = (tp.NguyenLieu ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(slug))
            {
                errors["thanhPhan"] = ["Mỗi thành phần phải chọn nguyên liệu hợp lệ"];
                return (cheDo, [], errors);
            }

            if (!seenSlugs.Add(slug))
            {
                errors["thanhPhan"] = ["Không được chọn trùng nguyên liệu trong cùng công thức"];
                return (cheDo, [], errors);
            }

            var nl = await nguyenLieuRepo.LayTheoSlugAsync(slug, ct);
            if (nl is null)
            {
                errors["thanhPhan"] = [$"Nguyên liệu '{slug}' không tồn tại"];
                return (cheDo, [], errors);
            }

            if (cheDo == "tron")
            {
                if (tp.TiLe is < 10 or > 100 || tp.TiLe % 5 != 0)
                {
                    errors["thanhPhan"] = ["Tỉ lệ mỗi thành phần khi trộn phải từ 10% đến 100% và chia hết cho 5"];
                    return (cheDo, [], errors);
                }
                sumTiLe += tp.TiLe;
                resolved.Add(new ThanhPhanDaGiai(nl, tp.TiLe, soLanNhungChung));
            }
            else // chong_lop
            {
                int nhungLop = tp.SoLanNhung ?? soLanNhungChung;
                if (nhungLop is < 1 or > 6)
                {
                    errors["thanhPhan"] = ["Số lần nhúng mỗi lớp phải từ 1 đến 6"];
                    return (cheDo, [], errors);
                }
                resolved.Add(new ThanhPhanDaGiai(nl, 100, nhungLop));
            }
        }

        if (cheDo == "tron" && sumTiLe != 100)
        {
            errors["thanhPhan"] = [$"Tổng tỉ lệ các thành phần phải đúng 100% (hiện tại là {sumTiLe}%)"];
            return (cheDo, [], errors);
        }

        return (cheDo, resolved, errors);
    }

    public static List<ThanhPhanOutputDto> TaoOutput(IReadOnlyList<ThanhPhanDaGiai> items, string cheDo)
        => items.Select(x => new ThanhPhanOutputDto(
            NguyenLieu: x.NguyenLieu.Slug,
            Ten: x.NguyenLieu.Ten,
            MaHexGoc: x.NguyenLieu.MaHexGoc.Trim(),
            TiLe: x.TiLe,
            SoLanNhung: cheDo == "chong_lop" ? x.SoLanNhung : null)).ToList();

    public static string TaoCachPha(IReadOnlyList<ThanhPhanDaGiai> items, string cheDo)
    {
        if (cheDo == "don" || items.Count <= 1)
            return $"{items[0].NguyenLieu.Ten} nhuộm đơn thuần.";

        if (cheDo == "tron")
        {
            var parts = items.Select(x => $"{x.NguyenLieu.Ten} ({x.TiLe}%)");
            return $"Trộn chung bể theo tỉ lệ {string.Join(" + ", parts)}.";
        }

        var steps = items.Select((x, idx) => $"lớp {idx + 1}: {x.NguyenLieu.Ten} ({x.SoLanNhung} lần nhúng)");
        return $"Nhuộm chồng lớp theo thứ tự {string.Join(" → ", steps)}.";
    }
}
