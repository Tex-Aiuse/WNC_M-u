using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface IMauTheoSoiRepository
{
    Task<IReadOnlyList<MauThuNghiem>> LayMauDaDuyetTheoNguyenLieuAsync(
        Guid nguyenLieuId,
        CancellationToken ct = default);
}
