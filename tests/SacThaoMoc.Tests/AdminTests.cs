using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class AdminTests
{
    private sealed class InMemoryAdminRepo : IAdminRepository
    {
        public List<QuanTriVien> Admins { get; } = [];
        public List<NguyenLieu> NguyenLieus { get; } = [];
        public List<MauThuNghiem> MauThuNghiems { get; } = [];

        public Task<QuanTriVien?> LayAdminTheoEmailAsync(string email, CancellationToken ct = default)
            => Task.FromResult(Admins.FirstOrDefault(x => x.Email == email.Trim().ToLowerInvariant()));

        public Task<int> DemAdminAsync(CancellationToken ct = default)
            => Task.FromResult(Admins.Count);

        public Task ThemAdminAsync(QuanTriVien admin, CancellationToken ct = default)
        {
            Admins.Add(admin);
            return Task.CompletedTask;
        }

        public Task CapNhatAdminAsync(QuanTriVien admin, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task<IReadOnlyList<NguyenLieu>> LayTatCaNguyenLieuAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NguyenLieu>>(NguyenLieus.Where(x => !x.DaXoa).ToList());

        public Task<NguyenLieu?> LayNguyenLieuTheoIdAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(NguyenLieus.FirstOrDefault(x => !x.DaXoa && x.Id == id));

        public Task<bool> TonTaiSlugAsync(string slug, Guid? boQuaId = null, CancellationToken ct = default)
            => Task.FromResult(NguyenLieus.Any(x => !x.DaXoa && x.Slug == slug && (!boQuaId.HasValue || x.Id != boQuaId.Value)));

        public Task<NguyenLieu> ThemNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default)
        {
            NguyenLieus.Add(entity);
            return Task.FromResult(entity);
        }

        public Task CapNhatNguyenLieuAsync(NguyenLieu entity, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task<IReadOnlyList<MauThuNghiem>> LayMauTheoTrangThaiAsync(string trangThai, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<MauThuNghiem>>(MauThuNghiems.Where(x => x.TrangThai == trangThai).ToList());

        public Task<MauThuNghiem?> LayMauTheoIdAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult(MauThuNghiems.FirstOrDefault(x => x.Id == id));

        public Task CapNhatMauAsync(MauThuNghiem entity, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task<MoHinhMl?> LayMoHinhDangDungAsync(CancellationToken ct = default)
            => Task.FromResult<MoHinhMl?>(null);

        public Task<int> DemMauDaDuyetAsync(CancellationToken ct = default)
            => Task.FromResult(MauThuNghiems.Count(x => x.TrangThai == "da_duyet"));

        public Task<int> DemSoPhienBanMoHinhAsync(CancellationToken ct = default)
            => Task.FromResult(0);

        public Task LuuMoHinhAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default)
            => Task.CompletedTask;
    }

    private sealed class FakeLookupRepo : ILookupRepository
    {
        public Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NhomMau>>([new NhomMau { Id = 1, Ma = "cham-xanh", Ten = "Chàm & Xanh trầm" }]);

        public Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<LoaiSoi>>([]);

        public Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ChatCamMau>>([new ChatCamMau { Id = 1, Ma = "phen-chua", Ten = "Phèn chua" }]);
    }

    [Fact]
    public async Task DangNhap_Sai5Lan_KhoaTam15Phut()
    {
        var repo = new InMemoryAdminRepo();
        var auth = new AdminAuthService(repo);
        await auth.BaoDamAdminMacDinhAsync("admin@local.test", "Secret123!", "Admin");

        var t0 = DateTimeOffset.UtcNow;
        for (int i = 1; i <= 4; i++)
        {
            var r = await auth.DangNhapAsync("admin@local.test", "wrong", t0);
            Assert.False(r.Success);
            Assert.False(r.IsLocked);
        }

        // Lần thứ 5 sai -> khóa
        var locked = await auth.DangNhapAsync("admin@local.test", "wrong", t0);
        Assert.False(locked.Success);
        Assert.True(locked.IsLocked);

        // Dù nhập đúng khi đang khóa vẫn bị từ chối
        var blocked = await auth.DangNhapAsync("admin@local.test", "Secret123!", t0.AddMinutes(5));
        Assert.False(blocked.Success);
        Assert.True(blocked.IsLocked);

        // Sau 16 phút -> hết khóa và đăng nhập thành công
        var ok = await auth.DangNhapAsync("admin@local.test", "Secret123!", t0.AddMinutes(16));
        Assert.True(ok.Success);
        Assert.Equal("quan_tri", ok.Admin!.VaiTro);
    }

    [Fact]
    public async Task AdminData_ThemSuaXoaMemNguyenLieu_VaChanTrungSlug()
    {
        var repo = new InMemoryAdminRepo();
        var data = new AdminDataService(repo, new FakeLookupRepo());

        var created = await data.ThemNguyenLieuAsync(new AdminNguyenLieuUpsertDto
        {
            Slug = "cham-rung",
            Ten = "Chàm rừng",
            BoPhanDung = "lá",
            NhomMau = "cham-xanh",
            MaHexGoc = "#2F4A6D",
            TomTat = "Tóm tắt",
            DiemBenCoSo = 80,
        });

        Assert.True(created.IsValid);
        Assert.Equal("cao", created.Data!.MucBen);

        var dup = await data.ThemNguyenLieuAsync(new AdminNguyenLieuUpsertDto
        {
            Slug = "cham-rung",
            Ten = "Chàm rừng 2",
            BoPhanDung = "lá",
            NhomMau = "cham-xanh",
            MaHexGoc = "#2F4A6D",
            TomTat = "Tóm tắt",
        });
        Assert.False(dup.IsValid);
        Assert.True(dup.Errors.ContainsKey("slug"));

        Assert.True(await data.XoaMemNguyenLieuAsync(created.Data.Id));
        Assert.Empty(await data.LayDanhSachNguyenLieuAsync());
    }

    [Fact]
    public async Task AdminData_DuyetMau_ChiNhanDaDuyetHoacTuChoi()
    {
        var repo = new InMemoryAdminRepo();
        var mauId = Guid.NewGuid();
        repo.MauThuNghiems.Add(new MauThuNghiem
        {
            Id = mauId,
            MaHexKetQua = "#2F4A6D",
            DiemBen = 80,
            MucBen = "cao",
            Nguon = "nguoi_dung",
            TrangThai = "cho_duyet",
        });

        var data = new AdminDataService(repo, new FakeLookupRepo());

        var (_, bad) = await data.DuyetMauAsync(mauId, "khong_hop_le");
        Assert.False(bad.IsValid);

        var (notFound, ok) = await data.DuyetMauAsync(mauId, "da_duyet");
        Assert.False(notFound);
        Assert.True(ok.IsValid);
        Assert.Equal("da_duyet", repo.MauThuNghiems[0].TrangThai);
    }
}
