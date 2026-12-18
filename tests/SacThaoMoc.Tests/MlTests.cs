using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Ml;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Tests;

public class MlTests
{
    private static readonly NguyenLieu Cham = new()
    {
        Id = Guid.NewGuid(),
        Slug = "cham-tu-nhien",
        Ten = "Lá Chàm Bản Địa",
        BoPhanDung = "lá",
        MaHexGoc = "#284664",
        TomTat = "Chàm",
        DiemBenCoSo = 84,
        MucBenCoSo = "cao",
    };

    private static readonly NguyenLieu DauBiec = new()
    {
        Id = Guid.NewGuid(),
        Slug = "dau-biec",
        Ten = "Hoa Đậu Biếc",
        BoPhanDung = "hoa",
        MaHexGoc = "#6B5CA5",
        TomTat = "Đậu biếc",
        DiemBenCoSo = 38,
        MucBenCoSo = "nhay_cam",
    };

    private static readonly LoaiSoi Lua = new()
    {
        Id = 1, Ma = "lua", Ten = "Lụa tơ tằm",
        HeSoHapThu = 1.08m, DiemCongBen = 6, DoBong = 0.72m, DoCung = 0.22m, DoTho = 0.14m, BuocDet = 3.5m,
    };

    private static readonly ChatCamMau PhenChua = new()
    {
        Id = 1, Ma = "phen-chua", Ten = "Phèn chua",
        LechHue = 2, LechBaoHoa = 6, LechSang = 2, LechBen = 14,
    };

    private static readonly ChatCamMau KhongCam = new()
    {
        Id = 4, Ma = "khong", Ten = "Không cầm màu",
        LechHue = 0, LechBaoHoa = -6, LechSang = 7, LechBen = -10,
    };

    [Fact]
    public void FeatureBuilder_CungDauVao_TraCungVector16Chieu()
    {
        var v1 = FeatureBuilder.TrichDacTrung(Cham, Lua, PhenChua, 6, 3, 2);
        var v2 = FeatureBuilder.TrichDacTrung(Cham, Lua, PhenChua, 6, 3, 2);

        Assert.Equal(FeatureBuilder.SoChieu, v1.Length);
        Assert.Equal(v1, v2);
    }

    [Fact]
    public void KnnColorModel_K1TrenMauHuanLuyen_TraDungMauDo()
    {
        double[][] z = [[0.0, 0.0], [2.0, 2.0], [-2.0, -2.0]];
        (double H, double S, double L)[] y = [(210, 50, 30), (45, 80, 55), (340, 40, 60)];

        var model = KnnColorModel.Fit(z, y, fixedK: 1);
        var pred = model.Predict([2.0, 2.0]);

        Assert.InRange(Math.Abs(pred.H - 45.0), 0, 0.1);
        Assert.InRange(Math.Abs(pred.S - 80.0), 0, 0.1);
        Assert.InRange(Math.Abs(pred.L - 55.0), 0, 0.1);
    }

    [Fact]
    public void TrungBinhVongHue_350Va10_Gan0KhongPhai180()
    {
        double avg = ColorMath.TrungBinhVongHue([(350.0, 1.0), (10.0, 1.0)]);
        double distToZero = Math.Min(avg, 360.0 - avg);
        Assert.True(distToZero < 0.01, $"Expected ~0° but got {avg}°");
    }

    [Fact]
    public void Softmax_TongXacSuatBang1_VaLossGiamSauCacVong()
    {
        double[][] x =
        [
            [1.5, 1.2], [1.2, 1.0],
            [0.0, 0.0], [-0.2, 0.1],
            [-1.5, -1.2], [-1.3, -1.4],
        ];
        int[] y = [0, 0, 1, 1, 2, 2];

        var model = LogisticFastnessModel.Fit(x, y, learningRate: 0.2, lambda: 0.005, maxEpochs: 100);
        var (_, _, probs) = model.Predict([1.0, 1.0]);

        double sum = probs["cao"] + probs["vua"] + probs["nhay_cam"];
        Assert.InRange(sum, 0.999, 1.001);
        Assert.True(model.LossHistory.Count > 5);
        Assert.True(model.LossHistory[^1] < model.LossHistory[0]);
    }

    [Fact]
    public void AnhHuong_TongPhanTramLuonBang100()
    {
        var samples = TaoTapMauNho();
        var artifact = MlTrainingService.HuanLuyenArtifact("v-test", samples, fixedK: 3);

        var raw = FeatureBuilder.TrichDacTrung(Cham, Lua, PhenChua, 6, 3, 2);
        var z = artifact.Scaler.Transform(raw);
        var (h, s, l) = artifact.Knn.Predict(z);
        string hex = ColorMath.HslSangHex(h, s, l);
        var (_, diem, _) = artifact.Logistic.Predict(z);

        var anhHuong = PredictionService.TinhAnhHuong(
            artifact, z, hex, diem, Lua, PhenChua, 6, 3, 2);

        Assert.Equal(4, anhHuong.Count);
        Assert.Equal(100, anhHuong.Sum(x => x.PhanTram));
    }

    [Fact]
    public void TangLechBen_PhenChuaSoVoiKhongCamMau_KhongLamGiamDiemBen()
    {
        var samples = TaoTapMauNho();
        var artifact = MlTrainingService.HuanLuyenArtifact("v-test", samples, fixedK: 3);

        var zKhong = artifact.Scaler.Transform(FeatureBuilder.TrichDacTrung(DauBiec, Lua, KhongCam, 6, 3, 3));
        var zPhen = artifact.Scaler.Transform(FeatureBuilder.TrichDacTrung(DauBiec, Lua, PhenChua, 6, 3, 3));

        var (_, diemKhong, _) = artifact.Logistic.Predict(zKhong);
        var (_, diemPhen, _) = artifact.Logistic.Predict(zPhen);

        Assert.True(diemPhen >= diemKhong, $"Expected phen-chua ({diemPhen}) >= khong ({diemKhong})");
    }

    private static List<MauThuNghiem> TaoTapMauNho()
    {
        var list = new List<MauThuNghiem>();
        foreach (var nl in new[] { Cham, DauBiec })
        {
            foreach (var cam in new[] { PhenChua, KhongCam })
            {
                for (int phoi = 1; phoi <= 5; phoi += 2)
                {
                    int diem = Math.Clamp(nl.DiemBenCoSo + Lua.DiemCongBen + cam.LechBen - (phoi - 1) * 6, 5, 98);
                    string muc = diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";
                    list.Add(new MauThuNghiem
                    {
                        NguyenLieu = nl,
                        LoaiSoi = Lua,
                        ChatCamMau = cam,
                        GioNgam = 6,
                        SoLanNhung = 3,
                        MucPhoiSang = (short)phoi,
                        H = nl.Slug == "cham-tu-nhien" ? 210m : 250m,
                        S = 45m,
                        L = 40m,
                        MaHexKetQua = nl.MaHexGoc,
                        DiemBen = (short)diem,
                        MucBen = muc,
                        Nguon = "tong_hop",
                        TrangThai = "da_duyet",
                    });
                }
            }
        }
        return list;
    }
}
