using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class SoTayTests
{
    private sealed class FakeNlRepo : INguyenLieuRepository
    {
        public static readonly NguyenLieu Cham = new()
        {
            Id = Guid.NewGuid(),
            Slug = "cham-tu-nhien",
            Ten = "Lá Chàm Bản Địa",
            BoPhanDung = "lá",
            NhomMauId = 1,
            NhomMau = new NhomMau { Id = 1, Ma = "cham-xanh", Ten = "Chàm & Xanh trầm" },
            MaHexGoc = "#284664",
            TomTat = "Xanh chàm sâu",
            MucBenCoSo = "cao",
        };

        public Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
            NguyenLieuQueryDto query, CancellationToken ct = default)
            => Task.FromResult<(IReadOnlyList<(NguyenLieu, int)>, int)>(([], 0));

        public Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default)
            => Task.FromResult<NguyenLieu?>(slug == "cham-tu-nhien" ? Cham : null);
    }

    private sealed class FakeLookupRepo : ILookupRepository
    {
        public Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NhomMau>>([]);

        public Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<LoaiSoi>>([
                new LoaiSoi { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm" },
            ]);

        public Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ChatCamMau>>([
                new ChatCamMau { Id = 2, Ma = "nuoc-tro", Ten = "Nước tro tự nhiên" },
            ]);
    }

    private sealed class InMemorySoTayRepo : ISoTayRepository
    {
        public List<SoTayCongThuc> Items { get; } = [];

        public Task<IReadOnlyList<SoTayCongThuc>> LayDanhSachTheoAnonAsync(
            Guid anonId, string? nhomMau = null, CancellationToken ct = default)
        {
            var q = Items.Where(x => x.AnonId == anonId);
            if (!string.IsNullOrWhiteSpace(nhomMau))
                q = q.Where(x => x.NguyenLieu?.NhomMau?.Ma == nhomMau.Trim().ToLowerInvariant());
            return Task.FromResult<IReadOnlyList<SoTayCongThuc>>(q.OrderByDescending(x => x.CreatedAt).ToList());
        }

        public Task<SoTayCongThuc?> LayTheoIdVaAnonAsync(Guid id, Guid anonId, CancellationToken ct = default)
            => Task.FromResult(Items.FirstOrDefault(x => x.Id == id && x.AnonId == anonId));

        public Task<KetQuaDuDoan?> LayKetQuaDuDoanAsync(Guid id, CancellationToken ct = default)
            => Task.FromResult<KetQuaDuDoan?>(null);

        public Task<SoTayCongThuc> ThemAsync(SoTayCongThuc entity, CancellationToken ct = default)
        {
            entity.NguyenLieu = FakeNlRepo.Cham;
            entity.LoaiSoi = new LoaiSoi { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm" };
            entity.ChatCamMau = new ChatCamMau { Id = 2, Ma = "nuoc-tro", Ten = "Nước tro tự nhiên" };
            Items.Add(entity);
            return Task.FromResult(entity);
        }

        public Task XoaAsync(SoTayCongThuc entity, CancellationToken ct = default)
        {
            Items.Remove(entity);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeMauRepo : IMauThuNghiemRepository
    {
        public MauThuNghiem? LastSaved { get; private set; }

        public Task<MauThuNghiem> ThemAsync(MauThuNghiem entity, CancellationToken ct = default)
        {
            LastSaved = entity;
            return Task.FromResult(entity);
        }
    }

    [Fact]
    public async Task SoTay_NguoiAKhongThayVaKhongXoaDuocCuaNguoiB()
    {
        var repo = new InMemorySoTayRepo();
        var svc = new SoTayService(repo, new FakeNlRepo(), new FakeLookupRepo());
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        var created = await svc.ThemAsync(userA, new SoTayCreateDto
        {
            TieuDe = "Chàm trên lụa A",
            NguyenLieu = "cham-tu-nhien",
            LoaiSoi = "lua",
            ChatCamMau = "nuoc-tro",
            GioNgam = 6,
            SoLanNhung = 3,
            MucPhoiSang = 2,
        });

        Assert.True(created.IsValid);
        Assert.Single(await svc.LayDanhSachAsync(userA));
        Assert.Empty(await svc.LayDanhSachAsync(userB));

        Assert.False(await svc.XoaAsync(created.Data!.Id, userB));
        Assert.True(await svc.XoaAsync(created.Data.Id, userA));
        Assert.Empty(await svc.LayDanhSachAsync(userA));
    }

    [Fact]
    public async Task SoTay_LocTheoNhomMau()
    {
        var repo = new InMemorySoTayRepo();
        var svc = new SoTayService(repo, new FakeNlRepo(), new FakeLookupRepo());
        var userA = Guid.NewGuid();

        await svc.ThemAsync(userA, new SoTayCreateDto
        {
            TieuDe = "Công thức chàm",
            NguyenLieu = "cham-tu-nhien",
            LoaiSoi = "lua",
            ChatCamMau = "nuoc-tro",
            GioNgam = 6,
            SoLanNhung = 3,
            MucPhoiSang = 2,
        });

        Assert.Single(await svc.LayDanhSachAsync(userA, "cham-xanh"));
        Assert.Empty(await svc.LayDanhSachAsync(userA, "vang-nghe"));
    }

    [Fact]
    public async Task SoTay_NguyenLieuKhongTonTai_TraLoiValidation()
    {
        var svc = new SoTayService(new InMemorySoTayRepo(), new FakeNlRepo(), new FakeLookupRepo());

        var outcome = await svc.ThemAsync(Guid.NewGuid(), new SoTayCreateDto
        {
            TieuDe = "Sai nguyên liệu",
            NguyenLieu = "khong-ton-tai",
            LoaiSoi = "lua",
            ChatCamMau = "nuoc-tro",
            GioNgam = 6,
            SoLanNhung = 3,
            MucPhoiSang = 2,
        });

        Assert.False(outcome.IsValid);
        Assert.True(outcome.Errors.ContainsKey("nguyenLieu"));
    }

    [Fact]
    public async Task MauThuNghiem_HopLe_DatNguonNguoiDungVaChoDuyet()
    {
        var mauRepo = new FakeMauRepo();
        var svc = new MauThuNghiemService(mauRepo, new FakeNlRepo(), new FakeLookupRepo());
        var anon = Guid.NewGuid();

        var outcome = await svc.ThemAsync(anon, new MauThuNghiemCreateDto
        {
            NguyenLieu = "cham-tu-nhien",
            LoaiSoi = "lua",
            ChatCamMau = "nuoc-tro",
            GioNgam = 6,
            SoLanNhung = 3,
            MucPhoiSang = 2,
            TyLeGhiChu = "1 kg / 1 kg",
            MaHexKetQua = "#2b4e88",
            DiemBen = 80,
            GhiChu = "Thử nghiệm thực tế",
        });

        Assert.True(outcome.IsValid);
        Assert.Equal("nguoi_dung", outcome.Data!.Nguon);
        Assert.Equal("cho_duyet", outcome.Data.TrangThai);
        Assert.Equal("#2B4E88", outcome.Data.MaHexKetQua);
        Assert.Equal("cao", outcome.Data.MucBen);
        Assert.Equal(anon, mauRepo.LastSaved!.AnonId);
    }

    [Fact]
    public async Task MauThuNghiem_DuLieuSai_TraLoiTungTruong()
    {
        var svc = new MauThuNghiemService(new FakeMauRepo(), new FakeNlRepo(), new FakeLookupRepo());

        var outcome = await svc.ThemAsync(Guid.NewGuid(), new MauThuNghiemCreateDto
        {
            NguyenLieu = "sai-slug",
            LoaiSoi = "lua",
            ChatCamMau = "nuoc-tro",
            GioNgam = 30,
            SoLanNhung = 9,
            MucPhoiSang = 0,
            MaHexKetQua = "not-hex",
            DiemBen = 150,
        });

        Assert.False(outcome.IsValid);
        Assert.True(outcome.Errors.ContainsKey("nguyenLieu"));
        Assert.True(outcome.Errors.ContainsKey("gioNgam"));
        Assert.True(outcome.Errors.ContainsKey("soLanNhung"));
        Assert.True(outcome.Errors.ContainsKey("mucPhoiSang"));
        Assert.True(outcome.Errors.ContainsKey("maHexKetQua"));
        Assert.True(outcome.Errors.ContainsKey("diemBen"));
    }
}
