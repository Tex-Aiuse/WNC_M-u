using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class MauTheoSoiRepository(AppDbContext db) : IMauTheoSoiRepository
{
    public async Task<IReadOnlyList<MauThuNghiem>> LayMauDaDuyetTheoNguyenLieuAsync(
        Guid nguyenLieuId,
        CancellationToken ct = default)
        => await db.MauThuNghiems
            .AsNoTracking()
            .Include(x => x.LoaiSoi)
            .Include(x => x.ChatCamMau)
            .Where(x => x.NguyenLieuId == nguyenLieuId &&
                        x.TrangThai == "da_duyet" &&
                        (x.Nguon == "du_lieu_goc" || x.Nguon == "tong_hop"))
            .ToListAsync(ct);
}
