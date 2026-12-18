using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public class NguyenLieuService(INguyenLieuRepository repository)
{
    public async Task<PagedResultDto<NguyenLieuItemDto>> TimKiemAsync(
        NguyenLieuQueryDto query,
        CancellationToken ct = default)
    {
        var trang = Math.Max(1, query.Trang);
        var kichThuoc = Math.Clamp(query.KichThuoc, 1, 50);
        var chuanHoa = query with { Trang = trang, KichThuoc = kichThuoc };

        var (rows, tongSo) = await repository.TimKiemAsync(chuanHoa, ct);

        var items = rows.Select(r => new NguyenLieuItemDto(
            r.Entity.Slug,
            r.Entity.Ten,
            r.Entity.TenKhoaHoc,
            r.Entity.BoPhanDung,
            r.Entity.NhomMau?.Ma ?? string.Empty,
            r.Entity.MaHexGoc.Trim(),
            r.Entity.TomTat,
            r.Entity.MucBenCoSo,
            r.Entity.ThangThuHai,
            r.SoCongThuc)).ToList();

        return new PagedResultDto<NguyenLieuItemDto>(items, trang, kichThuoc, tongSo);
    }

    public async Task<NguyenLieuChiTietDto?> LayChiTietTheoSlugAsync(
        string slug,
        CancellationToken ct = default)
    {
        var nl = await repository.LayTheoSlugAsync(slug, ct);
        if (nl is null) return null;

        return new NguyenLieuChiTietDto(
            nl.Slug,
            nl.Ten,
            nl.TenKhoaHoc,
            nl.BoPhanDung,
            nl.VungMien,
            nl.NhomMau?.Ma ?? string.Empty,
            nl.MaHexGoc.Trim(),
            nl.TomTat,
            nl.CauChuyen,
            nl.DacDiemSacDo,
            nl.CamGiacBeMat,
            nl.LuuYChamSoc,
            new QuyTrinhDto(
                nl.ChatCamMauMacDinh?.Ma,
                nl.GioNgamMacDinh,
                nl.SoLanNhungMacDinh,
                nl.TyLeTrenKg,
                nl.KhoangNhietDo,
                nl.GhiChuCamMau),
            nl.DiemBenCoSo,
            nl.MucBenCoSo,
            nl.ThangThuHai,
            nl.InaturalistTaxonId,
            nl.AnhUrl);
    }
}
