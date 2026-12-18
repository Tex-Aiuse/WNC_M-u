using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface ISoTayRepository
{
    Task<IReadOnlyList<SoTayCongThuc>> LayDanhSachTheoAnonAsync(
        Guid anonId,
        string? nhomMau = null,
        CancellationToken ct = default);

    Task<SoTayCongThuc?> LayTheoIdVaAnonAsync(
        Guid id,
        Guid anonId,
        CancellationToken ct = default);

    Task<KetQuaDuDoan?> LayKetQuaDuDoanAsync(Guid id, CancellationToken ct = default);

    Task<SoTayCongThuc> ThemAsync(SoTayCongThuc entity, CancellationToken ct = default);

    Task XoaAsync(SoTayCongThuc entity, CancellationToken ct = default);
}
