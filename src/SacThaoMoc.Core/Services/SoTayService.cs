using System.Text.Json;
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
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<SoTayItemDto>> LayDanhSachAsync(
        Guid anonId,
        string? nhomMau = null,
        CancellationToken ct = default)
    {
        if (anonId == Guid.Empty) return [];

        var items = await soTayRepository.LayDanhSachTheoAnonAsync(anonId, nhomMau, ct);
        return items.Select(x =>
        {
            IReadOnlyList<ThanhPhanOutputDto>? tps = null;
            if (!string.IsNullOrWhiteSpace(x.ThanhPhan))
            {
                try { tps = JsonSerializer.Deserialize<List<ThanhPhanOutputDto>>(x.ThanhPhan, JsonOptions); }
                catch { /* ignore malformed legacy json */ }
            }

            return MapToDto(
                x,
                x.NguyenLieu?.Slug ?? string.Empty,
                x.NguyenLieu?.Ten ?? string.Empty,
                x.NguyenLieu?.NhomMau?.Ma ?? string.Empty,
                x.LoaiSoi?.Ma ?? string.Empty,
                x.ChatCamMau?.Ma ?? string.Empty,
                tps);
        }).ToList();
    }

    public async Task<ValidationOutcome<SoTayItemDto>> ThemAsync(
        Guid anonId,
        SoTayCreateDto req,
        CancellationToken ct = default)
    {
        if (anonId == Guid.Empty)
        {
            return new ValidationOutcome<SoTayItemDto>(null, new Dictionary<string, string[]>
            {
                ["anonId"] = ["Không xác định được phiên ẩn danh"],
            });
        }

        var (cheDo, thanhPhans, errors) = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            req.CheDo, req.NguyenLieu, req.ThanhPhan, req.SoLanNhung, nguyenLieuRepository, ct);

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

        var nlChinh = thanhPhans.OrderByDescending(x => x.TiLe).First().NguyenLieu;
        var hex = (ketQua?.HexDuDoan ?? nlChinh.MaHexGoc).Trim().ToUpperInvariant();
        var tenSac = ketQua?.TenSacDo ?? ApiNgoaiService.TaoMauDuPhong(hex).TenSacDo;
        var mucBen = ketQua?.MucBen ?? nlChinh.MucBenCoSo;
        var tpOutputs = PhoiNguyenLieuValidator.TaoOutput(thanhPhans, cheDo);

        var entity = new SoTayCongThuc
        {
            Id = Guid.NewGuid(),
            AnonId = anonId,
            TieuDe = req.TieuDe.Trim(),
            NguyenLieuId = nlChinh.Id,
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
            CheDo = cheDo,
            ThanhPhan = JsonSerializer.Serialize(tpOutputs, JsonOptions),
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var saved = await soTayRepository.ThemAsync(entity, ct);
        var dto = MapToDto(saved, nlChinh.Slug, nlChinh.Ten, nlChinh.NhomMau?.Ma ?? string.Empty, soi.Ma, cam.Ma, tpOutputs);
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
        string camMa,
        IReadOnlyList<ThanhPhanOutputDto>? tps)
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
            TaoLuc: x.CreatedAt,
            CheDo: x.CheDo,
            ThanhPhan: tps);
}
