using System.Globalization;
using System.Text.RegularExpressions;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public partial class MauThuNghiemService(
    IMauThuNghiemRepository mauRepository,
    INguyenLieuRepository nguyenLieuRepository,
    ILookupRepository lookupRepository)
{
    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexRegex();

    public async Task<ValidationOutcome<MauThuNghiemResponseDto>> ThemAsync(
        Guid anonId,
        MauThuNghiemCreateDto req,
        CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string[]>();

        if (req.GioNgam is < 1 or > 24) errors["gioNgam"] = ["Giờ ngâm phải từ 1 đến 24"];
        if (req.SoLanNhung is < 1 or > 6) errors["soLanNhung"] = ["Số lần nhúng phải từ 1 đến 6"];
        if (req.MucPhoiSang is < 1 or > 5) errors["mucPhoiSang"] = ["Mức phơi sáng phải từ 1 đến 5"];
        if (req.DiemBen is < 0 or > 100) errors["diemBen"] = ["Điểm bền phải từ 0 đến 100"];

        var hex = (req.MaHexKetQua ?? string.Empty).Trim();
        if (!HexRegex().IsMatch(hex))
            errors["maHexKetQua"] = ["Mã màu phải có dạng #RRGGBB"];

        var nl = await nguyenLieuRepository.LayTheoSlugAsync(req.NguyenLieu, ct);
        if (nl is null) errors["nguyenLieu"] = ["Nguyên liệu không tồn tại"];

        var sois = await lookupRepository.LayDanhSachLoaiSoiAsync(ct);
        var soi = sois.FirstOrDefault(x => string.Equals(x.Ma, req.LoaiSoi?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (soi is null) errors["loaiSoi"] = ["Loại sợi không hợp lệ"];

        var cams = await lookupRepository.LayDanhSachChatCamMauAsync(ct);
        var cam = cams.FirstOrDefault(x => string.Equals(x.Ma, req.ChatCamMau?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (cam is null) errors["chatCamMau"] = ["Chất cầm màu không hợp lệ"];

        if (errors.Count > 0) return new ValidationOutcome<MauThuNghiemResponseDto>(null, errors);

        var hexUpper = hex.ToUpperInvariant();
        var (h, s, l) = HexSangHsl(hexUpper);
        var mucBen = req.DiemBen >= 70 ? "cao" : req.DiemBen >= 40 ? "vua" : "nhay_cam";

        var entity = new MauThuNghiem
        {
            Id = Guid.NewGuid(),
            NguyenLieuId = nl!.Id,
            LoaiSoiId = soi!.Id,
            ChatCamMauId = cam!.Id,
            GioNgam = (short)req.GioNgam,
            SoLanNhung = (short)req.SoLanNhung,
            MucPhoiSang = (short)req.MucPhoiSang,
            TyLeGhiChu = string.IsNullOrWhiteSpace(req.TyLeGhiChu) ? null : req.TyLeGhiChu.Trim(),
            MaHexKetQua = hexUpper,
            H = Math.Round((decimal)h, 1),
            S = Math.Round((decimal)s, 1),
            L = Math.Round((decimal)l, 1),
            DiemBen = (short)req.DiemBen,
            MucBen = mucBen,
            Nguon = "nguoi_dung",
            TrangThai = "cho_duyet",
            AnonId = anonId == Guid.Empty ? null : anonId,
            GhiChu = string.IsNullOrWhiteSpace(req.GhiChu) ? null : req.GhiChu.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var saved = await mauRepository.ThemAsync(entity, ct);
        var dto = new MauThuNghiemResponseDto(
            Id: saved.Id,
            NguyenLieu: nl.Slug,
            LoaiSoi: soi.Ma,
            ChatCamMau: cam.Ma,
            GioNgam: saved.GioNgam,
            SoLanNhung: saved.SoLanNhung,
            MucPhoiSang: saved.MucPhoiSang,
            TyLeGhiChu: saved.TyLeGhiChu,
            MaHexKetQua: saved.MaHexKetQua,
            DiemBen: saved.DiemBen,
            MucBen: saved.MucBen,
            Nguon: saved.Nguon,
            TrangThai: saved.TrangThai,
            GhiChu: saved.GhiChu,
            TaoLuc: saved.CreatedAt);

        return new ValidationOutcome<MauThuNghiemResponseDto>(dto, errors);
    }

    private static (double H, double S, double L) HexSangHsl(string hex)
    {
        var clean = hex.TrimStart('#');
        double r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), d = max - min;
        double l = (max + min) / 2.0, h = 0, s = 0;

        if (d > 1e-9)
        {
            s = d / (1 - Math.Abs(2 * l - 1));
            if (Math.Abs(max - r) < 1e-9) h = 60 * (((g - b) / d) % 6);
            else if (Math.Abs(max - g) < 1e-9) h = 60 * ((b - r) / d + 2);
            else h = 60 * ((r - g) / d + 4);
            if (h < 0) h += 360;
        }

        return (h, s * 100.0, l * 100.0);
    }
}
