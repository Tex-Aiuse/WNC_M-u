using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public record ValidationOutcome<T>(T? Data, IDictionary<string, string[]> Errors)
{
    public bool IsValid => Errors.Count == 0 && Data is not null;
}

public class SoTayService(
    ISoTayRepository soTayRepository,
    INguyenLieuRepository nguyenLieuRepository,
    ILookupRepository lookupRepository)
{
    public async Task<IReadOnlyList<SoTayItemDto>> LayDanhSachAsync(
        Guid anonId,
        string? nhomMau = null,
        CancellationToken ct = default)
    {
        if (anonId == Guid.Empty) return [];

        var items = await soTayRepository.LayDanhSachTheoAnonAsync(anonId, nhomMau, ct);
        return items.Select(x => MapToDto(
            x,
            x.NguyenLieu?.Slug ?? string.Empty,
            x.NguyenLieu?.Ten ?? string.Empty,
            x.NguyenLieu?.NhomMau?.Ma ?? string.Empty,
            x.LoaiSoi?.Ma ?? string.Empty,
            x.ChatCamMau?.Ma ?? string.Empty)).ToList();
    }

    public async Task<ValidationOutcome<SoTayItemDto>> ThemAsync(
        Guid anonId,
        SoTayCreateDto req,
        CancellationToken ct = default)
    {
        var errors = new Dictionary<string, string[]>();
        if (anonId == Guid.Empty)
        {
            errors["anonId"] = ["Không xác định được phiên ẩn danh"];
            return new ValidationOutcome<SoTayItemDto>(null, errors);
        }

        var nl = await nguyenLieuRepository.LayTheoSlugAsync(req.NguyenLieu, ct);
        if (nl is null) errors["nguyenLieu"] = ["Nguyên liệu không tồn tại"];

        var sois = await lookupRepository.LayDanhSachLoaiSoiAsync(ct);
        var soi = sois.FirstOrDefault(x => string.Equals(x.Ma, req.LoaiSoi?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (soi is null) errors["loaiSoi"] = ["Loại sợi không hợp lệ"];

        var cams = await lookupRepository.LayDanhSachChatCamMauAsync(ct);
        var cam = cams.FirstOrDefault(x => string.Equals(x.Ma, req.ChatCamMau?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (cam is null) errors["chatCamMau"] = ["Chất cầm màu không hợp lệ"];

        if (req.GioNgam is < 1 or > 24) errors["gioNgam"] = ["Giờ ngâm phải từ 1 đến 24"];
        if (req.SoLanNhung is < 1 or > 6) errors["soLanNhung"] = ["Số lần nhúng phải từ 1 đến 6"];
        if (req.MucPhoiSang is < 1 or > 5) errors["mucPhoiSang"] = ["Mức phơi sáng phải từ 1 đến 5"];
        if (string.IsNullOrWhiteSpace(req.TieuDe)) errors["tieuDe"] = ["Vui lòng nhập tiêu đề"];

        if (errors.Count > 0) return new ValidationOutcome<SoTayItemDto>(null, errors);

        KetQuaDuDoan? ketQua = null;
        if (req.KetQuaDuDoanId.HasValue)
        {
            ketQua = await soTayRepository.LayKetQuaDuDoanAsync(req.KetQuaDuDoanId.Value, ct);
        }

        var hex = (ketQua?.HexDuDoan ?? nl!.MaHexGoc).Trim().ToUpperInvariant();
        var tenSac = ketQua?.TenSacDo ?? ApiNgoaiService.TaoMauDuPhong(hex).TenSacDo;
        var mucBen = ketQua?.MucBen ?? nl!.MucBenCoSo;

        var entity = new SoTayCongThuc
        {
            Id = Guid.NewGuid(),
            AnonId = anonId,
            TieuDe = req.TieuDe.Trim(),
            NguyenLieuId = nl!.Id,
            LoaiSoiId = soi!.Id,
            ChatCamMauId = cam!.Id,
            GioNgam = (short)req.GioNgam,
            SoLanNhung = (short)req.SoLanNhung,
            MucPhoiSang = (short)req.MucPhoiSang,
            HexDuDoan = hex,
            TenSacDo = tenSac,
            MucBen = mucBen,
            GhiChuCaNhan = string.IsNullOrWhiteSpace(req.GhiChuCaNhan) ? null : req.GhiChuCaNhan.Trim(),
            KetQuaDuDoanId = ketQua?.Id,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var saved = await soTayRepository.ThemAsync(entity, ct);
        var dto = MapToDto(saved, nl.Slug, nl.Ten, nl.NhomMau?.Ma ?? string.Empty, soi.Ma, cam.Ma);
        return new ValidationOutcome<SoTayItemDto>(dto, errors);
    }

    public async Task<bool> XoaAsync(Guid id, Guid anonId, CancellationToken ct = default)
    {
        if (anonId == Guid.Empty) return false;

        var entity = await soTayRepository.LayTheoIdVaAnonAsync(id, anonId, ct);
        if (entity is null) return false;

        await soTayRepository.XoaAsync(entity, ct);
        return true;
    }

    private static SoTayItemDto MapToDto(
        SoTayCongThuc x,
        string nlSlug,
        string nlTen,
        string nhomMauMa,
        string soiMa,
        string camMa)
        => new(
            Id: x.Id,
            TieuDe: x.TieuDe,
            NguyenLieu: new SoTayNguyenLieuDto(nlSlug, nlTen, nhomMauMa),
            LoaiSoi: soiMa,
            ChatCamMau: camMa,
            GioNgam: x.GioNgam,
            SoLanNhung: x.SoLanNhung,
            MucPhoiSang: x.MucPhoiSang,
            MaHexDuDoan: x.HexDuDoan.Trim(),
            TenSacDo: x.TenSacDo,
            MucBen: x.MucBen,
            GhiChuCaNhan: x.GhiChuCaNhan,
            TaoLuc: x.CreatedAt);
}
