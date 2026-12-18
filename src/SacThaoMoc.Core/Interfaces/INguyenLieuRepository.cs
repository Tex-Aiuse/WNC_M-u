using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface INguyenLieuRepository
{
    Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
        NguyenLieuQueryDto query,
        CancellationToken ct = default);

    Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default);
}
