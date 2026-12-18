using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface IMauThuNghiemRepository
{
    Task<MauThuNghiem> ThemAsync(MauThuNghiem entity, CancellationToken ct = default);
}
