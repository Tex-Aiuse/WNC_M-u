using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class AdminRepository(AppDbContext db) : IAdminRepository
{
    public async Task<QuanTriVien?> LayAdminTheoEmailAsync(string email, CancellationToken ct = default)
        => await db.QuanTriViens
            .FirstOrDefaultAsync(x => x.Email == email.Trim().ToLowerInvariant(), ct);

    public async Task<int> DemAdminAsync(CancellationToken ct = default)
        => await db.QuanTriViens.CountAsync(ct);

    public async Task ThemAdminAsync(QuanTriVien admin, CancellationToken ct = default)
    {
        db.QuanTriViens.Add(admin);
        await db.SaveChangesAsync(ct);
    }

    public async Task CapNhatAdminAsync(QuanTriVien admin, CancellationToken ct = default)
    {
        db.QuanTriViens.Update(admin);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<NguyenLieu>> LayTatCaNguyenLieuAsync(CancellationToken ct = default)
        => await db.NguyenLieus
            .AsNoTracking()
            .Include(x => x.NhomMau)
            .Include(x => x.ChatCamMauMacDinh)
            .Where(x => !x.DaXoa)
            .OrderBy(x => x.Ten)
            .ToListAsync(ct);

    public async Task<NguyenLieu?> LayNguyenLieuTheoIdAsync(Guid id, CancellationToken ct = default)
        => await db.NguyenLieus
            .FirstOrDefaultAsync(x => !x.DaXoa && x.Id == id, ct);

    public async Task<bool> TonTaiSlugAsync(string slug, Guid? boQuaId = null, CancellationToken ct = default)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        return await db.NguyenLieus.AnyAsync(
            x => !x.DaXoa && x.Slug == normalized && (!boQuaId.HasValue || x.Id != boQuaId.Value),
            ct);
    }

    public async Task<NguyenLieu> ThemNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default)
    {
        db.NguyenLieus.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task CapNhatNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default)
    {
        db.NguyenLieus.Update(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<MauThuNghiem>> LayMauTheoTrangThaiAsync(string trangThai, CancellationToken ct = default)
        => await db.MauThuNghiems
            .AsNoTracking()
            .Include(x => x.NguyenLieu)
            .Include(x => x.LoaiSoi)
            .Include(x => x.ChatCamMau)
            .Include(x => x.ThanhPhans)
                .ThenInclude(tp => tp.NguyenLieu)
            .Where(x => x.TrangThai == trangThai)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public async Task<MauThuNghiem?> LayMauTheoIdAsync(Guid id, CancellationToken ct = default)
        => await db.MauThuNghiems.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task CapNhatMauAsync(MauThuNghiem entity, CancellationToken ct = default)
    {
        db.MauThuNghiems.Update(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<MoHinhMl?> LayMoHinhDangDungAsync(CancellationToken ct = default)
        => await db.MoHinhMls.AsNoTracking().FirstOrDefaultAsync(x => x.DangDung, ct);

    public async Task<int> DemMauDaDuyetAsync(CancellationToken ct = default)
        => await db.MauThuNghiems.CountAsync(x => x.TrangThai == "da_duyet", ct);

    public async Task<int> DemSoPhienBanMoHinhAsync(CancellationToken ct = default)
        => await db.MoHinhMls.CountAsync(ct);

    public async Task LuuMoHinhAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default)
    {
        if (datDangDung)
        {
            await db.MoHinhMls
                .Where(x => x.DangDung)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.DangDung, false), ct);
            moHinh.DangDung = true;
        }

        db.MoHinhMls.Add(moHinh);
        await db.SaveChangesAsync(ct);
    }
}
