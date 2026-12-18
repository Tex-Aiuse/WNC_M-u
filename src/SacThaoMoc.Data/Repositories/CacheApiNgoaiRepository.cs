using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class CacheApiNgoaiRepository(AppDbContext db) : ICacheApiNgoaiRepository
{
    public async Task<CacheApiNgoai?> LayTheoKhoaAsync(string khoa, CancellationToken ct = default)
        => await db.CacheApiNgoais
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Khoa == khoa, ct);

    public async Task LuuAsync(CacheApiNgoai entry, CancellationToken ct = default)
    {
        var existing = await db.CacheApiNgoais.FirstOrDefaultAsync(x => x.Khoa == entry.Khoa, ct);
        if (existing is null)
        {
            db.CacheApiNgoais.Add(entry);
        }
        else
        {
            existing.NoiDung = entry.NoiDung;
            existing.HetHan = entry.HetHan;
            existing.LaDuPhong = entry.LaDuPhong;
        }

        await db.SaveChangesAsync(ct);
    }
}
