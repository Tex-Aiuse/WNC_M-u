using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class SoSanhTests
{
    private sealed class FakeLookupRepo : ILookupRepository
    {
        public Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NhomMau>>([]);

        public Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<LoaiSoi>>([
                new LoaiSoi { Id = 1, Ma = "lua", Ten = "Lụa tơ tằm", HeSoHapThu = 1.08m, DiemCongBen = 6, DoBong = 0.72m, DoCung = 0.22m, DoTho = 0.14m, BuocDet = 3.5m },
                new LoaiSoi { Id = 2, Ma = "lanh", Ten = "Vải lanh (Linen)", HeSoHapThu = 0.96m, DiemCongBen = 2, DoBong = 0.24m, DoCung = 0.56m, DoTho = 0.55m, BuocDet = 6.2m },
                new LoaiSoi { Id = 3, Ma = "cotton", Ten = "Cotton thô", HeSoHapThu = 0.92m, DiemCongBen = 0, DoBong = 0.14m, DoCung = 0.44m, DoTho = 0.34m, BuocDet = 4.8m },
                new LoaiSoi { Id = 4, Ma = "gai", Ten = "Sợi gai truyền thống", HeSoHapThu = 1.02m, DiemCongBen = 5, DoBong = 0.18m, DoCung = 0.72m, DoTho = 0.78m, BuocDet = 7.5m },
            ]);

        public Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<ChatCamMau>>([]);
    }

    private sealed class RecordingPredictionService : IPredictionService
    {
        public int CallCount { get; private set; }
        public List<string> RequestedFibers { get; } = [];

        public Task<DuDoanResponseDto> DuDoanAsync(DuDoanRequestDto request, CancellationToken ct = default)
        {
            CallCount++;
            RequestedFibers.Add(request.LoaiSoi);

            var (hex, diem, giu) = request.LoaiSoi switch
            {
                "lua" => ("#2A4F8A", 82, 69),
                "lanh" => ("#3E6294", 75, 63),
                "gai" => ("#2F4C7A", 79, 66),
                _ => ("#486E9E", 72, 60),
            };

            return Task.FromResult(new DuDoanResponseDto(
                Id: Guid.NewGuid(),
                MoHinh: "test-v1",
                MaHex: hex,
                MaHexPhaiMau: "#708EB4",
                TenSacDo: "Xanh chàm",
                MoTaThiGiac: "Mô tả",
                DiemBen: diem,
                MucBen: "cao",
                XacSuatBen: new Dictionary<string, double> { ["cao"] = 0.8, ["vua"] = 0.18, ["nhay_cam"] = 0.02 },
                TiLeGiuMauPhanTram: giu,
                LoiKhuyenChamSoc: "Phơi râm",
                AnhHuong: [],
                VatLySoi: new VatLySoiDto("Cân bằng", "Lì nhẹ")));
        }
    }

    [Fact]
    public async Task SoSanh_LuaVaLanh_GoiPredictionHaiLanVaTinhDungChenhLech()
    {
        var pred = new RecordingPredictionService();
        var svc = new SoSanhService(pred, new FakeLookupRepo());

        var result = await svc.SoSanhAsync(new SoSanhRequestDto
        {
            NguyenLieu = "cham-tu-nhien",
            SoiA = "lua",
            SoiB = "lanh",
            ChatCamMau = "phen-chua",
            GioNgam = 6,
            SoLanNhung = 3,
            MucPhoiSang = 3,
        });

        Assert.True(result.IsValid);
        Assert.Equal(2, pred.CallCount);
        Assert.Equal(["lua", "lanh"], pred.RequestedFibers);
        Assert.Equal(7, result.Response!.ChenhLech.DiemBen);
        Assert.Equal(6, result.Response.ChenhLech.DoPhai);
        Assert.True(result.Response.ChenhLech.DeltaE > 0);
        Assert.Contains("Lụa tơ tằm bền hơn Vải lanh", result.Response.ChenhLech.NhanDinh);
        Assert.Contains("1.08", result.Response.ChenhLech.NhanDinh);
    }

    [Fact]
    public async Task SoSanh_TrungHaiSoi_TraLoiValidation()
    {
        var pred = new RecordingPredictionService();
        var svc = new SoSanhService(pred, new FakeLookupRepo());

        var result = await svc.SoSanhAsync(new SoSanhRequestDto
        {
            NguyenLieu = "cham-tu-nhien",
            SoiA = "lua",
            SoiB = "LUA",
            ChatCamMau = "phen-chua",
        });

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("soiB"));
        Assert.Equal(0, pred.CallCount);
    }

    [Fact]
    public async Task SoSanh_MaSoiKhongTonTai_TraLoiValidation()
    {
        var pred = new RecordingPredictionService();
        var svc = new SoSanhService(pred, new FakeLookupRepo());

        var result = await svc.SoSanhAsync(new SoSanhRequestDto
        {
            NguyenLieu = "cham-tu-nhien",
            SoiA = "nylon",
            SoiB = "polyester",
            ChatCamMau = "phen-chua",
        });

        Assert.False(result.IsValid);
        Assert.True(result.Errors.ContainsKey("soiA"));
        Assert.True(result.Errors.ContainsKey("soiB"));
        Assert.Equal(0, pred.CallCount);
    }

    [Fact]
    public async Task SoSanh_CottonVaGai_DaoChieuNhanDinhChinhXac()
    {
        var pred = new RecordingPredictionService();
        var svc = new SoSanhService(pred, new FakeLookupRepo());

        var result = await svc.SoSanhAsync(new SoSanhRequestDto
        {
            NguyenLieu = "cham-tu-nhien",
            SoiA = "cotton",
            SoiB = "gai",
            ChatCamMau = "nuoc-tro",
        });

        Assert.True(result.IsValid);
        Assert.Contains("Sợi gai truyền thống bền hơn Cotton thô", result.Response!.ChenhLech.NhanDinh);
        Assert.Contains("1.02", result.Response.ChenhLech.NhanDinh);
    }

    [Fact]
    public void TinhDeltaE76_MauGiongNhauBang0_TrangDenGan100()
    {
        Assert.Equal(0.0, SoSanhService.TinhDeltaE76("#2A4F8A", "#2A4F8A"), 3);
        var bw = SoSanhService.TinhDeltaE76("#000000", "#FFFFFF");
        Assert.InRange(bw, 99.0, 101.0);
    }
}
