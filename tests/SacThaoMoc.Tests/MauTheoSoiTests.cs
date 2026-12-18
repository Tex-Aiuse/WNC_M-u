using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class MauTheoSoiTests
{
    private sealed class FakeNlRepo : INguyenLieuRepository
    {
        public static readonly NguyenLieu Cham = new()
        {
            Id = Guid.NewGuid(),
            Slug = "cham-tu-nhien",
            Ten = "Lá Chàm Bản Địa",
            BoPhanDung = "lá",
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

    private sealed class FakeMauRepo : IMauTheoSoiRepository
    {
        private static readonly LoaiSoi Lua = new() { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm" };
        private static readonly LoaiSoi Lanh = new() { Id = 2, Ma = "lanh", Ten = "Vải lanh" };
        private static readonly ChatCamMau Phen = new() { Id = 1, Ma = "phen-chua", Ten = "Phèn chua" };
        private static readonly ChatCamMau Tro = new() { Id = 2, Ma = "nuoc-tro", Ten = "Nước tro" };

        public Task<IReadOnlyList<MauThuNghiem>> LayMauDaDuyetTheoNguyenLieuAsync(
            Guid nguyenLieuId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<MauThuNghiem>>([
                new MauThuNghiem { LoaiSoiId = 1, LoaiSoi = Lua, ChatCamMauId = 1, ChatCamMau = Phen, H = 350m, S = 50m, L = 40m, DiemBen = 80, Nguon = "du_lieu_goc" },
                new MauThuNghiem { LoaiSoiId = 1, LoaiSoi = Lua, ChatCamMauId = 1, ChatCamMau = Phen, H = 10m, S = 50m, L = 40m, DiemBen = 84, Nguon = "tong_hop" },
                new MauThuNghiem { LoaiSoiId = 2, LoaiSoi = Lanh, ChatCamMauId = 2, ChatCamMau = Tro, H = 210m, S = 40m, L = 30m, DiemBen = 62, Nguon = "tong_hop" },
            ]);
    }

    [Fact]
    public async Task LayMaTran_GomNhomVaDemSoMauThat()
    {
        var svc = new MauTheoSoiService(new FakeNlRepo(), new FakeMauRepo());

        var res = await svc.LayMaTranAsync("cham-tu-nhien");

        Assert.NotNull(res);
        Assert.Equal(2, res.MaTran.Count);

        var oLua = res.MaTran[0];
        Assert.Equal("lua", oLua.LoaiSoi);
        Assert.Equal("phen-chua", oLua.ChatCamMau);
        Assert.Equal(2, oLua.SoMau);
        Assert.Equal(1, oLua.SoMauThat);
        Assert.Equal((short)82, oLua.DiemBen);
        Assert.Equal("cao", oLua.MucBen);

        var oLanh = res.MaTran[1];
        Assert.Equal("lanh", oLanh.LoaiSoi);
        Assert.Equal(1, oLanh.SoMau);
        Assert.Equal(0, oLanh.SoMauThat);
        Assert.Equal("vua", oLanh.MucBen);
    }

    [Fact]
    public async Task LayMaTran_SlugKhongTonTai_TraNull()
    {
        var svc = new MauTheoSoiService(new FakeNlRepo(), new FakeMauRepo());
        Assert.Null(await svc.LayMaTranAsync("khong-co-dau"));
    }

    [Fact]
    public void TrungBinhVongHue_350Va10_Gan0KhongPhai180()
    {
        var avg = MauTheoSoiService.TrungBinhVongHue([350, 10]);
        var distToZero = Math.Min(avg, 360 - avg);
        Assert.True(distToZero < 0.01, $"Expected ~0° but got {avg}°");
    }
}
