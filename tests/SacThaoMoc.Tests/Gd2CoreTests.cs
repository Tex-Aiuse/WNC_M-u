using System.Net;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class Gd2CoreTests
{
    private sealed class ThrowingCacheRepo : ICacheApiNgoaiRepository
    {
        public Task<CacheApiNgoai?> LayTheoKhoaAsync(string khoa, CancellationToken ct = default)
            => throw new InvalidOperationException("DB chưa sẵn sàng");

        public Task LuuAsync(CacheApiNgoai entry, CancellationToken ct = default)
            => throw new InvalidOperationException("DB chưa sẵn sàng");
    }

    private sealed class FailingHttpHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromException<HttpResponseMessage>(new HttpRequestException("Mất mạng"));
    }

    private sealed class FakeLookupRepo : ILookupRepository
    {
        public Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NhomMau>>([
                new NhomMau { Id = 1, Ma = "cham-xanh", Ten = "Chàm & Xanh trầm", ThuTu = 1 }
            ]);

        public Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<LoaiSoi>>([
                new LoaiSoi { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm", HeSoHapThu = 1.08m, DiemCongBen = 6, DoBong = 0.72m, DoCung = 0.22m, DoTho = 0.14m, BuocDet = 3.5m }
            ]);

        public Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ChatCamMau>>([
                new ChatCamMau { Id = 1, Ma = "phen-chua", Ten = "Phèn chua (Alum)", LechHue = 2, LechBaoHoa = 6, LechSang = 2, LechBen = 14 }
            ]);
    }

    private sealed class FakeNguyenLieuRepo : INguyenLieuRepository
    {
        private static readonly NguyenLieu Cham = new()
        {
            Id = Guid.NewGuid(),
            Slug = "cham-tu-nhien",
            Ten = "Lá Chàm Bản Địa",
            TenKhoaHoc = "Strobilanthes cusia",
            BoPhanDung = "lá",
            NhomMauId = 1,
            NhomMau = new NhomMau { Id = 1, Ma = "cham-xanh", Ten = "Chàm & Xanh trầm" },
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

        public Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
            NguyenLieuQueryDto query, CancellationToken ct = default)
            => Task.FromResult<(IReadOnlyList<(NguyenLieu, int)>, int)>(([(Cham, 39)], 1));

        public Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default)
            => Task.FromResult<NguyenLieu?>(slug == "cham-tu-nhien" ? Cham : null);
    }

    [Fact]
    public void TaoMauDuPhong_ChuyenDoiRgbVaHslChinhXac()
    {
        var dto = ApiNgoaiService.TaoMauDuPhong("2F4A6D");
        Assert.Equal("#2F4A6D", dto.Hex);
        Assert.Equal(47, dto.Rgb.R);
        Assert.Equal(74, dto.Rgb.G);
        Assert.Equal(109, dto.Rgb.B);
        Assert.Equal(214, dto.Hsl.H);
        Assert.True(dto.LaDuPhong);
        Assert.Equal("du_phong", dto.Nguon);
    }

    [Fact]
    public async Task ApiNgoaiService_MatMangVaLoiDb_VanTraDuPhongKhongNemLoi()
    {
        using var http = new HttpClient(new FailingHttpHandler());
        var svc = new ApiNgoaiService(http, new ThrowingCacheRepo());

        var mau = await svc.LayThongTinMauAsync("2F4A6D");
        Assert.True(mau.LaDuPhong);
        Assert.Equal("#2F4A6D", mau.Hex);

        var cay = await svc.LayThongTinThucVatAsync(343957);
        Assert.True(cay.LaDuPhong);
        Assert.Equal("Strobilanthes cusia", cay.TenKhoaHoc);
    }

    [Fact]
    public async Task LookupService_MapDungDto()
    {
        var svc = new LookupService(new FakeLookupRepo());
        var nhoms = await svc.LayNhomMauAsync();
        var sois = await svc.LayLoaiSoiAsync();
        var cams = await svc.LayChatCamMauAsync();

        Assert.Single(nhoms);
        Assert.Equal("cham-xanh", nhoms[0].Ma);
        Assert.Equal("lua", sois[0].Ma);
        Assert.Equal(1.08m, sois[0].HeSoHapThu);
        Assert.Equal("phen-chua", cams[0].Ma);
    }

    [Fact]
    public async Task NguyenLieuService_ClampPhanTrangVaLayChiTiet()
    {
        var svc = new NguyenLieuService(new FakeNguyenLieuRepo());

        var page = await svc.TimKiemAsync(new NguyenLieuQueryDto(Trang: 0, KichThuoc: 999));
        Assert.Equal(1, page.Trang);
        Assert.Equal(50, page.KichThuoc);
        Assert.Equal(39, page.Items[0].SoCongThuc);

        var detail = await svc.LayChiTietTheoSlugAsync("cham-tu-nhien");
        Assert.NotNull(detail);
        Assert.Equal("nuoc-tro", detail.QuyTrinh.ChatCamMauMacDinh);
        Assert.Equal(343957, detail.InaturalistTaxonId);

        var missing = await svc.LayChiTietTheoSlugAsync("khong-ton-tai");
        Assert.Null(missing);
    }
}
