using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Data.Repositories;

public class MoHinhMlRepository(AppDbContext db) : IMoHinhMlRepository
{
    public async Task<IReadOnlyList<MauThuNghiem>> LayTapHuanLuyenDaDuyetAsync(CancellationToken ct = default)
        => await db.MauThuNghiems
            .AsNoTracking()
            .Include(x => x.NguyenLieu)
            .Include(x => x.LoaiSoi)
            .Include(x => x.ChatCamMau)
            .Include(x => x.ThanhPhans)
                .ThenInclude(tp => tp.NguyenLieu)
            .Where(x => x.TrangThai == "da_duyet")
            .ToListAsync(ct);

    public async Task<MoHinhMl?> LayDangDungAsync(CancellationToken ct = default)
        => await db.MoHinhMls
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DangDung, ct);

    public async Task<int> DemSoPhienBanAsync(CancellationToken ct = default)
        => await db.MoHinhMls.CountAsync(ct);

    public async Task<MoHinhMl> LuuMoHinhMoiAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default)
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
        return moHinh;
    }

    public async Task LuuKetQuaDuDoanAsync(KetQuaDuDoan ketQua, CancellationToken ct = default)
    {
        db.KetQuaDuDoans.Add(ketQua);
        await db.SaveChangesAsync(ct);
    }
}
