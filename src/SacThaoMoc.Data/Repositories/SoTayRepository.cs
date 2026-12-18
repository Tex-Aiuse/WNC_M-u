using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class SoTayRepository(AppDbContext db) : ISoTayRepository
{
    public async Task<IReadOnlyList<SoTayCongThuc>> LayDanhSachTheoAnonAsync(
        Guid anonId,
        string? nhomMau = null,
        CancellationToken ct = default)
    {
        var q = db.SoTayCongThucs
            .AsNoTracking()
            .Include(x => x.NguyenLieu)
                .ThenInclude(n => n!.NhomMau)
            .Include(x => x.LoaiSoi)
            .Include(x => x.ChatCamMau)
            .Where(x => x.AnonId == anonId);

        if (!string.IsNullOrWhiteSpace(nhomMau))
        {
            var normalized = nhomMau.Trim().ToLowerInvariant();
            q = q.Where(x => x.NguyenLieu != null && x.NguyenLieu.NhomMau != null && x.NguyenLieu.NhomMau.Ma == normalized);
        }

        return await q
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<SoTayCongThuc?> LayTheoIdVaAnonAsync(
        Guid id,
        Guid anonId,
        CancellationToken ct = default)
        => await db.SoTayCongThucs
            .FirstOrDefaultAsync(x => x.Id == id && x.AnonId == anonId, ct);

    public async Task<KetQuaDuDoan?> LayKetQuaDuDoanAsync(Guid id, CancellationToken ct = default)
        => await db.KetQuaDuDoans
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<SoTayCongThuc> ThemAsync(SoTayCongThuc entity, CancellationToken ct = default)
    {
        db.SoTayCongThucs.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task XoaAsync(SoTayCongThuc entity, CancellationToken ct = default)
    {
        db.SoTayCongThucs.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}
