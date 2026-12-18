using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class NguyenLieuServiceTests
{
    private sealed class RecordingNguyenLieuRepo : INguyenLieuRepository
    {
        public NguyenLieuQueryDto? LastQuery { get; private set; }
        public string? LastSlug { get; private set; }
        public bool SlugCalled { get; private set; }

        private static readonly NhomMau NhomCham = new() { Id = 1, Ma = "cham-xanh", Ten = "Chàm & Xanh trầm" };
        private static readonly NhomMau NhomVang = new() { Id = 2, Ma = "vang-nghe", Ten = "Vàng & Nghệ ấm" };

        private static readonly NguyenLieu Cham = new()
        {
            Id = Guid.NewGuid(),
            Slug = "cham-tu-nhien",
            Ten = "Lá Chàm Bản Địa",
            TenKhoaHoc = "Strobilanthes cusia",
            BoPhanDung = "lá",
            VungMien = "Cao Bằng",
            NhomMauId = 1,
            NhomMau = NhomCham,
            ChatCamMauMacDinh = new ChatCamMau { Id = 2, Ma = "nuoc-tro", Ten = "Nước tro tự nhiên" },
            MaHexGoc = "#284664",
            TomTat = "Xanh chàm sâu",
            GioNgamMacDinh = 6,
            SoLanNhungMacDinh = 3,
            DiemBenCoSo = 84,
            MucBenCoSo = "cao",
            ThangThuHai = [5, 6, 7, 8, 9, 10],
            InaturalistTaxonId = 343957,
        };

        private static readonly NguyenLieu Nghe = new()
        {
            Id = Guid.NewGuid(),
            Slug = "nghe-vang",
            Ten = "Củ Nghệ Vàng",
            TenKhoaHoc = "Curcuma longa",
            BoPhanDung = "củ",
            NhomMauId = 2,
            NhomMau = NhomVang,
            MaHexGoc = "#CF8E26",
            TomTat = "Vàng rực ấm áp",
            DiemBenCoSo = 52,
            MucBenCoSo = "vua",
            ThangThuHai = [12, 1, 2, 3],
        };

        public Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
            NguyenLieuQueryDto query, CancellationToken ct = default)
        {
            LastQuery = query;
            var all = new (NguyenLieu Entity, int SoCongThuc)[] { (Cham, 39), (Nghe, 32) };

            IEnumerable<(NguyenLieu Entity, int SoCongThuc)> filtered = all;
            if (query.NhomMau is not null)
                filtered = filtered.Where(x => x.Entity.NhomMau?.Ma == query.NhomMau);
            if (query.Mua is not null)
                filtered = filtered.Where(x => x.Entity.ThangThuHai.Contains((short)query.Mua.Value));
            if (query.Q is not null)
                filtered = filtered.Where(x =>
                    x.Entity.Ten.Contains(query.Q, StringComparison.OrdinalIgnoreCase) ||
                    (x.Entity.TenKhoaHoc?.Contains(query.Q, StringComparison.OrdinalIgnoreCase) ?? false));

            var list = filtered.ToList();
            return Task.FromResult<(IReadOnlyList<(NguyenLieu, int)>, int)>((list, list.Count));
        }

        public Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default)
        {
            SlugCalled = true;
            LastSlug = slug;
            return Task.FromResult<NguyenLieu?>(slug == "cham-tu-nhien" ? Cham : null);
        }
    }

    [Fact]
    public async Task TimKiem_ChuanHoaPhanTrang_TrangAmVaKichThuocQuaLon()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.TimKiemAsync(new NguyenLieuQueryDto(Trang: -3, KichThuoc: 200));

        Assert.Equal(1, res.Trang);
        Assert.Equal(50, res.KichThuoc);
        Assert.Equal(1, repo.LastQuery!.Trang);
        Assert.Equal(50, repo.LastQuery.KichThuoc);
    }

    [Fact]
    public async Task TimKiem_KichThuocAmHoacBang0_DuaVe1()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.TimKiemAsync(new NguyenLieuQueryDto(KichThuoc: 0));

        Assert.Equal(1, res.KichThuoc);
        Assert.Equal(1, repo.LastQuery!.KichThuoc);
    }

    [Fact]
    public async Task TimKiem_ChuanHoaNhomMauVaTuKhoa()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.TimKiemAsync(new NguyenLieuQueryDto(
            NhomMau: "  CHAM-XANH  ",
            Q: "  Chàm  "));

        Assert.Equal("cham-xanh", repo.LastQuery!.NhomMau);
        Assert.Equal("Chàm", repo.LastQuery.Q);
        Assert.Single(res.Items);
        Assert.Equal("cham-tu-nhien", res.Items[0].Slug);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(13)]
    public async Task TimKiem_MuaNgoaiKhoang_ChuanHoaThanhNull(int muaKhongHopLe)
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        await svc.TimKiemAsync(new NguyenLieuQueryDto(Mua: muaKhongHopLe));

        Assert.Null(repo.LastQuery!.Mua);
    }

    [Fact]
    public async Task TimKiem_SapXepKhongHopLe_DuaVeTen()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        await svc.TimKiemAsync(new NguyenLieuQueryDto(SapXep: "hack-sql"));

        Assert.Equal("ten", repo.LastQuery!.SapXep);
    }

    [Fact]
    public async Task TimKiem_KetHopNhieuBoLoc_TraDungSoCongThuc()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.TimKiemAsync(new NguyenLieuQueryDto(
            NhomMau: "cham-xanh",
            Mua: 6,
            Q: "Strobilanthes",
            SapXep: "benNhat"));

        Assert.Equal("benNhat", repo.LastQuery!.SapXep);
        Assert.Equal(6, repo.LastQuery.Mua);
        Assert.Single(res.Items);
        Assert.Equal(39, res.Items[0].SoCongThuc);
    }

    [Fact]
    public async Task LayChiTiet_SlugRong_TraNullKhongGoiRepo()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.LayChiTietTheoSlugAsync("   ");

        Assert.Null(res);
        Assert.False(repo.SlugCalled);
    }

    [Fact]
    public async Task LayChiTiet_ChuanHoaSlugVaMapQuyTrinh()
    {
        var repo = new RecordingNguyenLieuRepo();
        var svc = new NguyenLieuService(repo);

        var res = await svc.LayChiTietTheoSlugAsync("  CHAM-TU-NHIEN ");

        Assert.NotNull(res);
        Assert.Equal("cham-tu-nhien", repo.LastSlug);
        Assert.Equal("nuoc-tro", res.QuyTrinh.ChatCamMauMacDinh);
        Assert.Equal(343957, res.InaturalistTaxonId);
    }
}
