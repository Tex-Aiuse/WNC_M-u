using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class NguyenLieuRepository(AppDbContext db) : INguyenLieuRepository
{
    public async Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
        NguyenLieuQueryDto query,
        CancellationToken ct = default)
    {
        var q = db.NguyenLieus
            .AsNoTracking()
            .Where(x => !x.DaXoa);

        if (!string.IsNullOrWhiteSpace(query.NhomMau))
        {
            var nhom = query.NhomMau.Trim().ToLowerInvariant();
            q = q.Where(x => x.NhomMau != null && x.NhomMau.Ma == nhom);
        }

        if (query.Mua is >= 1 and <= 12)
        {
            var thang = (short)query.Mua.Value;
            q = q.Where(x => x.ThangThuHai.Contains(thang));
        }

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var keyword = $"%{query.Q.Trim()}%";
            q = q.Where(x =>
                EF.Functions.ILike(x.Ten, keyword) ||
                (x.TenKhoaHoc != null && EF.Functions.ILike(x.TenKhoaHoc, keyword)));
        }

        var tongSo = await q.CountAsync(ct);

        q = query.SapXep?.Trim() switch
        {
            "moiNhat" => q.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Ten),
            "benNhat" => q.OrderByDescending(x => x.DiemBenCoSo).ThenBy(x => x.Ten),
            _ => q.OrderBy(x => x.Ten),
        };

        var trang = Math.Max(1, query.Trang);
        var kichThuoc = Math.Clamp(query.KichThuoc, 1, 50);

        var rows = await q
            .Skip((trang - 1) * kichThuoc)
            .Take(kichThuoc)
            .Select(x => new
            {
                Entity = x,
                NhomMauMa = x.NhomMau != null ? x.NhomMau.Ma : string.Empty,
                SoCongThuc = x.MauThuNghiems.Count(m => m.TrangThai == "da_duyet"),
            })
            .ToListAsync(ct);

        foreach (var r in rows)
        {
            if (r.Entity.NhomMau is null && !string.IsNullOrEmpty(r.NhomMauMa))
            {
                r.Entity.NhomMau = new NhomMau { Ma = r.NhomMauMa };
            }
        }

        return (rows.Select(r => (r.Entity, r.SoCongThuc)).ToList(), tongSo);
    }

    public async Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        return await db.NguyenLieus
            .AsNoTracking()
            .Include(x => x.NhomMau)
            .Include(x => x.ChatCamMauMacDinh)
            .FirstOrDefaultAsync(x => !x.DaXoa && x.Slug == normalized, ct);
    }
}
