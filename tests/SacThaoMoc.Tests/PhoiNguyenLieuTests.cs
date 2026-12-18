using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Ml;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class PhoiNguyenLieuTests
{
    private static readonly NguyenLieu Cham = new()
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        Slug = "cham-tu-nhien",
        Ten = "Lá Chàm Bản Địa",
        BoPhanDung = "lá",
        MaHexGoc = "#284664",
        TomTat = "Chàm tự nhiên",
        DiemBenCoSo = 84,
        MucBenCoSo = "cao",
    };

    private static readonly NguyenLieu NgheVang = new()
    {
        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        Slug = "nghe-vang",
        Ten = "Nghệ Vàng",
        BoPhanDung = "củ",
        MaHexGoc = "#E6B422",
        TomTat = "Nghệ vàng",
        DiemBenCoSo = 52,
        MucBenCoSo = "vua",
    };

    private static readonly NguyenLieu Vang = new()
    {
        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
        Slug = "go-vang",
        Ten = "Gỗ Vang",
        BoPhanDung = "lõi gỗ",
        MaHexGoc = "#B83B4B",
        TomTat = "Gỗ vang",
        DiemBenCoSo = 72,
        MucBenCoSo = "cao",
    };

    private static readonly NguyenLieu CuNau = new()
    {
        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
        Slug = "cu-nau",
        Ten = "Củ Nâu",
        BoPhanDung = "củ",
        MaHexGoc = "#6D412C",
        TomTat = "Củ nâu",
        DiemBenCoSo = 86,
        MucBenCoSo = "cao",
    };

    private static readonly LoaiSoi Lua = new()
    {
        Id = 1,
        Ma = "lua",
        Ten = "Lụa tơ tằm",
        HeSoHapThu = 1.08m,
        DiemCongBen = 6,
        DoBong = 0.72m,
        DoCung = 0.22m,
        DoTho = 0.14m,
        BuocDet = 3.5m,
    };

    private static readonly ChatCamMau PhenChua = new()
    {
        Id = 1,
        Ma = "phen-chua",
        Ten = "Phèn chua",
        LechHue = 2,
        LechBaoHoa = 6,
        LechSang = 2,
        LechBen = 14,
    };

    private sealed class FakeNguyenLieuRepo : INguyenLieuRepository
    {
        private readonly Dictionary<string, NguyenLieu> _bySlug = new(StringComparer.OrdinalIgnoreCase)
        {
            [Cham.Slug] = Cham,
            [NgheVang.Slug] = NgheVang,
            [Vang.Slug] = Vang,
            [CuNau.Slug] = CuNau,
        };

        public Task<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)> Items, int TongSo)> TimKiemAsync(
            NguyenLieuQueryDto query, CancellationToken ct = default)
            => Task.FromResult<(IReadOnlyList<(NguyenLieu Entity, int SoCongThuc)>, int)>(([], 0));

        public Task<NguyenLieu?> LayTheoSlugAsync(string slug, CancellationToken ct = default)
            => Task.FromResult(_bySlug.TryGetValue(slug, out var nl) ? nl : null);
    }

    private sealed class FakeLookupRepo : ILookupRepository
    {
        public Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NhomMau>>([]);

        public Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<LoaiSoi>>([Lua]);

        public Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ChatCamMau>>([PhenChua]);
    }

    private sealed class FakeMoHinhRepo : IMoHinhMlRepository
    {
        private readonly List<MauThuNghiem> _samples = TaoMauHuanLuyen();

        public Task<IReadOnlyList<MauThuNghiem>> LayTapHuanLuyenDaDuyetAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<MauThuNghiem>>(_samples);

        public Task<MoHinhMl?> LayDangDungAsync(CancellationToken ct = default)
            => Task.FromResult<MoHinhMl?>(null);

        public Task<int> DemSoPhienBanAsync(CancellationToken ct = default)
            => Task.FromResult(0);

        public Task<MoHinhMl> LuuMoHinhMoiAsync(MoHinhMl moHinh, bool datDangDung, CancellationToken ct = default)
            => Task.FromResult(moHinh);

        public Task LuuKetQuaDuDoanAsync(KetQuaDuDoan ketQua, CancellationToken ct = default)
            => Task.CompletedTask;

        private static List<MauThuNghiem> TaoMauHuanLuyen()
        {
            var list = new List<MauThuNghiem>();
            var dyes = new[] { Cham, NgheVang, Vang, CuNau };
            foreach (var d in dyes)
            {
                for (short nhung = 1; nhung <= 4; nhung++)
                {
                    var hsl = ColorMath.HexSangHsl(d.MaHexGoc);
                    double l = Math.Clamp(hsl.L - nhung * 3.5, 12, 88);
                    list.Add(new MauThuNghiem
                    {
                        Id = Guid.NewGuid(),
                        NguyenLieuId = d.Id,
                        NguyenLieu = d,
                        LoaiSoiId = Lua.Id,
                        LoaiSoi = Lua,
                        ChatCamMauId = PhenChua.Id,
                        ChatCamMau = PhenChua,
                        GioNgam = 6,
                        SoLanNhung = nhung,
                        MucPhoiSang = 2,
                        CheDo = "don",
                        MaHexKetQua = ColorMath.HslSangHex(hsl.H, hsl.S, l),
                        H = (decimal)hsl.H,
                        S = (decimal)hsl.S,
                        L = (decimal)l,
                        DiemBen = (short)Math.Clamp(d.DiemBenCoSo + 4, 20, 98),
                        MucBen = d.MucBenCoSo,
                        TrangThai = "da_duyet",
                    });
                }
            }

            list.Add(new MauThuNghiem
            {
                Id = Guid.NewGuid(),
                NguyenLieuId = NgheVang.Id,
                NguyenLieu = NgheVang,
                LoaiSoiId = Lua.Id,
                LoaiSoi = Lua,
                ChatCamMauId = PhenChua.Id,
                ChatCamMau = PhenChua,
                GioNgam = 6,
                SoLanNhung = 2,
                MucPhoiSang = 2,
                CheDo = "tron",
                MaHexKetQua = "#6B8E23",
                H = 80m,
                S = 60m,
                L = 35m,
                DiemBen = 74,
                MucBen = "cao",
                TrangThai = "da_duyet",
                ThanhPhans =
                [
                    new MauThuNghiemThanhPhan { ThuTu = 1, NguyenLieuId = NgheVang.Id, NguyenLieu = NgheVang, TiLe = 50, SoLanNhung = 2 },
                    new MauThuNghiemThanhPhan { ThuTu = 2, NguyenLieuId = Cham.Id, NguyenLieu = Cham, TiLe = 50, SoLanNhung = 2 },
                ],
            });
            list.Add(new MauThuNghiem
            {
                Id = Guid.NewGuid(),
                NguyenLieuId = NgheVang.Id,
                NguyenLieu = NgheVang,
                LoaiSoiId = Lua.Id,
                LoaiSoi = Lua,
                ChatCamMauId = PhenChua.Id,
                ChatCamMau = PhenChua,
                GioNgam = 6,
                SoLanNhung = 4,
                MucPhoiSang = 2,
                CheDo = "chong_lop",
                MaHexKetQua = "#2E6B3E",
                H = 135m,
                S = 40m,
                L = 30m,
                DiemBen = 80,
                MucBen = "cao",
                TrangThai = "da_duyet",
                ThanhPhans =
                [
                    new MauThuNghiemThanhPhan { ThuTu = 1, NguyenLieuId = NgheVang.Id, NguyenLieu = NgheVang, TiLe = 50, SoLanNhung = 2 },
                    new MauThuNghiemThanhPhan { ThuTu = 2, NguyenLieuId = Cham.Id, NguyenLieu = Cham, TiLe = 50, SoLanNhung = 2 },
                ],
            });
            return list;
        }
    }

    [Fact]
    public void FeatureBuilder_DonMode_Matches16DimAndHasZeroBlendDims()
    {
        var v16 = FeatureBuilder.TrichDacTrung(Cham, Lua, PhenChua, 6, 3, 2);
        var v20 = FeatureBuilder.TrichDacTrungV2(
            [new ThanhPhanDaGiai(Cham, 100, 3)],
            "don",
            Lua,
            PhenChua,
            6,
            3,
            2);

        Assert.Equal(FeatureBuilder.SoChieu, v16.Length);
        Assert.Equal(FeatureBuilder.SoChieuV2, v20.Length);
        for (int i = 0; i < FeatureBuilder.SoChieu; i++)
            Assert.Equal(v16[i], v20[i], 6);

        Assert.Equal(1.0, v20[16], 6); // SoThanhPhan = 1
        Assert.Equal(0.0, v20[17], 6); // DoPhanTanHue = 0 for single dye
        Assert.Equal(0.0, v20[18], 6); // LaTron = 0
        Assert.Equal(0.0, v20[19], 6); // LaChongLop = 0
    }

    [Fact]
    public void NguyenLieuTongHop_DonMode_MatchesSingleIngredient()
    {
        var hsl = ColorMath.HexSangHsl(Cham.MaHexGoc);
        var gop = NguyenLieuTongHop.Gop([new ThanhPhanDaGiai(Cham, 100, 2)], "don");

        Assert.Equal(hsl.H, gop.H0, 4);
        Assert.Equal(hsl.S, gop.S0, 4);
        Assert.Equal(hsl.L, gop.L0, 4);
        Assert.Equal(Cham.DiemBenCoSo, gop.DiemBenCoSo, 4);
        Assert.Equal(1, gop.SoThanhPhan);
        Assert.Equal(0.0, gop.DoPhanTanHue, 6);
    }

    [Fact]
    public async Task Validator_MoreThanThreeComponents_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "tron",
            null,
            [
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 25 },
                new() { NguyenLieu = "nghe-vang", TiLe = 25 },
                new() { NguyenLieu = "go-vang", TiLe = 25 },
                new() { NguyenLieu = "cu-nau", TiLe = 25 },
            ],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_DuplicateIngredient_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "tron",
            null,
            [
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 50 },
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 50 },
            ],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_TronSumNot100_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "tron",
            null,
            [
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 40 },
                new() { NguyenLieu = "nghe-vang", TiLe = 40 },
            ],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_TronRatioNotDivisibleBy5_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "tron",
            null,
            [
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 47 },
                new() { NguyenLieu = "nghe-vang", TiLe = 53 },
            ],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_TronRatioBelow10_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "tron",
            null,
            [
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 95 },
                new() { NguyenLieu = "nghe-vang", TiLe = 5 },
            ],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_ChongLopLessThan2Layers_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "chong_lop",
            null,
            [new() { NguyenLieu = "cham-tu-nhien", SoLanNhung = 2 }],
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Validator_InvalidCheDo_ReturnsError()
    {
        var repo = new FakeNguyenLieuRepo();
        var result = await PhoiNguyenLieuValidator.GiaiVaKiemTraAsync(
            "che_do_la",
            "cham-tu-nhien",
            null,
            2,
            repo);

        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void NguyenLieuTongHop_Tron_RatioShiftsHueAndLightnessMonotonically()
    {
        var r20 = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(NgheVang, 80, 2), new ThanhPhanDaGiai(Cham, 20, 2)],
            "tron");
        var r50 = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(NgheVang, 50, 2), new ThanhPhanDaGiai(Cham, 50, 2)],
            "tron");
        var r80 = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(NgheVang, 20, 2), new ThanhPhanDaGiai(Cham, 80, 2)],
            "tron");

        // As Cham ratio increases (dark blue vs bright yellow), lightness decreases monotonically
        Assert.True(r20.L0 > r50.L0 && r50.L0 > r80.L0, $"Expected L0 decreasing: {r20.L0}, {r50.L0}, {r80.L0}");
        // Hue shifts from yellow (~45°) toward blue (~210°) monotonically
        Assert.True(r20.H0 < r50.H0 && r50.H0 < r80.H0, $"Expected H0 increasing: {r20.H0}, {r50.H0}, {r80.H0}");
    }

    [Fact]
    public void NguyenLieuTongHop_ChongLop_OrderMatters()
    {
        var ngheTruocChamSau = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(NgheVang, 50, 2), new ThanhPhanDaGiai(Cham, 50, 2)],
            "chong_lop");
        var chamTruocNgheSau = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(Cham, 50, 2), new ThanhPhanDaGiai(NgheVang, 50, 2)],
            "chong_lop");

        double deltaH = Math.Abs(ngheTruocChamSau.H0 - chamTruocNgheSau.H0);
        double deltaL = Math.Abs(ngheTruocChamSau.L0 - chamTruocNgheSau.L0);
        Assert.True(deltaH > 1.0 || deltaL > 1.0,
            $"Expected layer order to affect composite color, got H: {ngheTruocChamSau.H0} vs {chamTruocNgheSau.H0}");
    }

    [Fact]
    public void NguyenLieuTongHop_ChongLop_NgheVangThenCham_ProducesGreenishHue()
    {
        var gop = NguyenLieuTongHop.Gop(
            [new ThanhPhanDaGiai(NgheVang, 50, 2), new ThanhPhanDaGiai(Cham, 50, 2)],
            "chong_lop");

        Assert.InRange(gop.H0, 70.0, 170.0);
    }

    [Fact]
    public async Task PredictionService_TronMode_ReturnsCachPhaThanhPhanAnd5FactorsSummingTo100()
    {
        var nlRepo = new FakeNguyenLieuRepo();
        var lookupRepo = new FakeLookupRepo();
        var mlRepo = new FakeMoHinhRepo();
        var trainer = new MlTrainingService(mlRepo, new MlModelHolder());
        var svc = new PredictionService(nlRepo, lookupRepo, mlRepo, trainer);

        var outcome = await svc.DuDoanChiTietAsync(new DuDoanRequestDto
        {
            CheDo = "tron",
            ThanhPhan =
            [
                new() { NguyenLieu = "nghe-vang", TiLe = 50 },
                new() { NguyenLieu = "cham-tu-nhien", TiLe = 50 },
            ],
            LoaiSoi = "lua",
            ChatCamMau = "phen-chua",
            GioNgam = 6,
            SoLanNhung = 2,
            MucPhoiSang = 2,
        }, luuLichSu: false);

        Assert.True(outcome.IsValid);
        Assert.NotNull(outcome.Data);
        Assert.Equal("tron", outcome.Data.CheDo);
        Assert.NotNull(outcome.Data.ThanhPhan);
        Assert.Equal(2, outcome.Data.ThanhPhan!.Count);
        Assert.False(string.IsNullOrWhiteSpace(outcome.Data.CachPha));
        Assert.Equal(5, outcome.Data.AnhHuong.Count);
        Assert.Contains(outcome.Data.AnhHuong, a => a.YeuTo == "Phối nguyên liệu");
        Assert.Equal(100, outcome.Data.AnhHuong.Sum(a => a.PhanTram));
    }

    [Fact]
    public async Task PredictionService_LegacyV1RequestWithoutCheDo_StillWorks()
    {
        var nlRepo = new FakeNguyenLieuRepo();
        var lookupRepo = new FakeLookupRepo();
        var mlRepo = new FakeMoHinhRepo();
        var trainer = new MlTrainingService(mlRepo, new MlModelHolder());
        var svc = new PredictionService(nlRepo, lookupRepo, mlRepo, trainer);

        var outcome = await svc.DuDoanChiTietAsync(new DuDoanRequestDto
        {
            NguyenLieu = "cham-tu-nhien",
            LoaiSoi = "lua",
            ChatCamMau = "phen-chua",
            GioNgam = 6,
            SoLanNhung = 2,
            MucPhoiSang = 2,
        }, luuLichSu: false);

        Assert.True(outcome.IsValid);
        Assert.NotNull(outcome.Data);
        Assert.Equal("don", outcome.Data.CheDo);
        Assert.Matches("^#[0-9A-F]{6}$", outcome.Data.MaHex);
    }
}
