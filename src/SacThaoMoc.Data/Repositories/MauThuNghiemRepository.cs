using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class MauThuNghiemRepository(AppDbContext db) : IMauThuNghiemRepository
{
    public async Task<MauThuNghiem> ThemAsync(MauThuNghiem entity, CancellationToken ct = default)
    {
        db.MauThuNghiems.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }
}
