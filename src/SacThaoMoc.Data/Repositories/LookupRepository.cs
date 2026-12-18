using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class LookupRepository(AppDbContext db) : ILookupRepository
{
    public async Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
        => await db.NhomMaus
            .AsNoTracking()
            .OrderBy(x => x.ThuTu)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
        => await db.LoaiSois
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
        => await db.ChatCamMaus
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
}
