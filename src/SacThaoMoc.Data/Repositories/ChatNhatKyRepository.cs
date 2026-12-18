using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class ChatNhatKyRepository(AppDbContext db) : IChatNhatKyRepository
{
    public Task<int> DemHomNayAsync(Guid anonId, DateTimeOffset tuUtc, CancellationToken ct = default)
        => db.ChatNhatKys.CountAsync(x => x.AnonId == anonId && x.CreatedAt >= tuUtc, ct);

    public async Task LuuAsync(ChatNhatKy item, CancellationToken ct = default)
    {
        db.ChatNhatKys.Add(item);
        await db.SaveChangesAsync(ct);
    }

    public Task<KetQuaDuDoan?> LayKetQuaDuDoanTheoIdAsync(Guid id, CancellationToken ct = default)
        => db.KetQuaDuDoans
            .AsNoTracking()
            .Include(x => x.NguyenLieu)
            .Include(x => x.LoaiSoi)
            .Include(x => x.ChatCamMau)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
}
