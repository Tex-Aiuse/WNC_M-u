using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface IAdminRepository
{
    Task<QuanTriVien?> LayAdminTheoEmailAsync(string email, CancellationToken ct = default);
    Task<int> DemAdminAsync(CancellationToken ct = default);
    Task ThemAdminAsync(QuanTriVien admin, CancellationToken ct = default);
    Task CapNhatAdminAsync(QuanTriVien admin, CancellationToken ct = default);

    Task<IReadOnlyList<NguyenLieu>> LayTatCaNguyenLieuAsync(CancellationToken ct = default);
    Task<NguyenLieu?> LayNguyenLieuTheoIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> TonTaiSlugAsync(string slug, Guid? boQuaId = null, CancellationToken ct = default);
    Task<NguyenLieu> ThemNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default);
    Task CapNhatNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default);

    Task<IReadOnlyList<MauThuNghiem>> LayMauTheoTrangThaiAsync(string trangThai, CancellationToken ct = default);
    Task<MauThuNghiem?> LayMauTheoIdAsync(Guid id, CancellationToken ct = default);
    Task CapNhatMauAsync(MauThuNghiem entity, CancellationToken ct = default);

    Task<MoHinhMl?> LayMoHinhDangDungAsync(CancellationToken ct = default);
    Task<int> DemMauDaDuyetAsync(CancellationToken ct = default);
    Task<int> DemSoPhienBanMoHinhAsync(CancellationToken ct = default);
    Task LuuMoHinhAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default);
}
