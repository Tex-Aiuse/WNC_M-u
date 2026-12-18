using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface IMoHinhMlRepository
{
    Task<IReadOnlyList<MauThuNghiem>> LayTapHuanLuyenDaDuyetAsync(CancellationToken ct = default);
    Task<MoHinhMl?> LayDangDungAsync(CancellationToken ct = default);
    Task<int> DemSoPhienBanAsync(CancellationToken ct = default);
    Task<MoHinhMl> LuuMoHinhMoiAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default);
    Task LuuKetQuaDuDoanAsync(KetQuaDuDoan ketQua, CancellationToken ct = default);
}
