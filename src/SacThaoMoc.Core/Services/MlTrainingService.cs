using System.Text.Json;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Ml;

namespace SacThaoMoc.Core.Services;

public sealed record KetQuaDanhGiaMl(
    double MaeMau,
    double DoChinhXac,
    int[][] MaTranNhamLan,
    int SoMauTrain,
    int SoMauTest);

public sealed record KetQuaHuanLuyen(
    MoHinhMl Entity,
    MoHinhArtifact Artifact,
    KetQuaDanhGiaMl DanhGia,
    bool DaKichHoat);

public sealed class MlModelHolder
{
    private readonly Lock _sync = new();
    private Guid? _moHinhId;
    private MoHinhArtifact? _artifact;

    public bool HasModel
    {
        get { lock (_sync) return _artifact is not null; }
    }

    public (Guid? Id, MoHinhArtifact? Artifact) Get()
    {
        lock (_sync) return (_moHinhId, _artifact);
    }

    public void Set(Guid id, MoHinhArtifact artifact)
    {
        lock (_sync)
        {
            _moHinhId = id;
            _artifact = artifact;
        }
    }
}

public class MlTrainingService(IMoHinhMlRepository repository, MlModelHolder holder)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly SemaphoreSlim TrainLock = new(1, 1);

    public async Task<(Guid? Id, MoHinhArtifact Artifact)> BaoDamMoHinhSanSangAsync(CancellationToken ct = default)
    {
        var (id, cached) = holder.Get();
        if (cached is not null) return (id, cached);

        await TrainLock.WaitAsync(ct);
        try
        {
            (id, cached) = holder.Get();
            if (cached is not null) return (id, cached);

            var active = await repository.LayDangDungAsync(ct);
            if (active is not null)
            {
                var artifact = JsonSerializer.Deserialize<MoHinhArtifact>(active.ThamSo, JsonOptions);
                if (artifact is not null)
                {
                    holder.Set(active.Id, artifact);
                    return (active.Id, artifact);
                }
            }

            var trained = await HuanLuyenVaLuuCoreAsync(buocKichHoat: true, nguongAccuracy: 0.0, ct);
            return (trained.Entity.Id, trained.Artifact);
        }
        finally
        {
            TrainLock.Release();
        }
    }

    public async Task<KetQuaHuanLuyen> HuanLuyenLaiAsync(double nguongAccuracy = 0.70, CancellationToken ct = default)
    {
        await TrainLock.WaitAsync(ct);
        try
        {
            return await HuanLuyenVaLuuCoreAsync(buocKichHoat: false, nguongAccuracy: nguongAccuracy, ct);
        }
        finally
        {
            TrainLock.Release();
        }
    }

    private async Task<KetQuaHuanLuyen> HuanLuyenVaLuuCoreAsync(
        bool buocKichHoat,
        double nguongAccuracy,
        CancellationToken ct)
    {
        var allSamples = await repository.LayTapHuanLuyenDaDuyetAsync(ct);
        var valid = allSamples
            .Where(x => x.NguyenLieu is not null && x.LoaiSoi is not null && x.ChatCamMau is not null)
            .ToList();

        if (valid.Count < 10)
            throw new InvalidOperationException("Không đủ mẫu đã duyệt (cần tối thiểu 10 mẫu) để huấn luyện mô hình.");

        var (trainSet, testSet) = ChiaPhanTang8020(valid, seed: 42);
        var evalArtifact = HuanLuyenArtifact("eval", trainSet);
        var danhGia = DanhGiaTrenTapTest(evalArtifact, testSet, trainSet.Count);

        int countSo = await repository.DemSoPhienBanAsync(ct);
        string phienBan = $"v{countSo + 1}";
        var fullArtifact = HuanLuyenArtifact(phienBan, valid, fixedK: evalArtifact.Knn.K);

        bool datChuan = buocKichHoat || danhGia.DoChinhXac >= nguongAccuracy;
        var entity = new MoHinhMl
        {
            Id = Guid.NewGuid(),
            PhienBan = phienBan,
            ThuatToan = "knn-hoi-quy + logistic-softmax",
            SoMau = valid.Count,
            MaeMau = Math.Round((decimal)danhGia.MaeMau, 2),
            DoChinhXac = Math.Round((decimal)danhGia.DoChinhXac, 4),
            MaTranNhamLan = JsonSerializer.Serialize(danhGia.MaTranNhamLan, JsonOptions),
            ThamSo = JsonSerializer.Serialize(fullArtifact, JsonOptions),
            DangDung = datChuan,
            HuanLuyenLuc = DateTimeOffset.UtcNow,
        };

        await repository.LuuMoHinhMoiAsync(entity, datChuan, ct);
        if (datChuan)
        {
            holder.Set(entity.Id, fullArtifact);
        }

        return new KetQuaHuanLuyen(entity, fullArtifact, danhGia, datChuan);
    }

    public static List<ThanhPhanDaGiai> LayThanhPhanMau(MauThuNghiem m)
    {
        if (m.CheDo != "don" && m.ThanhPhans is { Count: > 0 })
        {
            return m.ThanhPhans
                .Where(tp => tp.NguyenLieu is not null)
                .OrderBy(tp => tp.ThuTu)
                .Select(tp => new ThanhPhanDaGiai(tp.NguyenLieu!, tp.TiLe, tp.SoLanNhung ?? m.SoLanNhung))
                .ToList();
        }

        return [new ThanhPhanDaGiai(m.NguyenLieu!, 100, m.SoLanNhung)];
    }

    public static MoHinhArtifact HuanLuyenArtifact(
        string phienBan,
        IReadOnlyList<MauThuNghiem> samples,
        int? fixedK = null)
    {
        var vectors = new double[samples.Count][];
        var yColor = new (double H, double S, double L)[samples.Count];
        var yFastness = new int[samples.Count];

        for (int i = 0; i < samples.Count; i++)
        {
            var m = samples[i];
            var tps = LayThanhPhanMau(m);
            vectors[i] = FeatureBuilder.TrichDacTrungV2(
                tps, m.CheDo, m.LoaiSoi!, m.ChatCamMau!,
                m.GioNgam, m.SoLanNhung, m.MucPhoiSang);
            yColor[i] = ((double)m.H, (double)m.S, (double)m.L);
            yFastness[i] = LogisticFastnessModel.ClassToIndex(m.MucBen);
        }

        var scaler = ZScoreScaler.Fit(vectors);
        var z = scaler.TransformAll(vectors);
        var knn = KnnColorModel.Fit(z, yColor, fixedK);
        var logistic = LogisticFastnessModel.Fit(z, yFastness);

        return new MoHinhArtifact
        {
            PhienBan = phienBan,
            Scaler = scaler,
            Knn = knn,
            Logistic = logistic,
        };
    }

    public static (List<MauThuNghiem> Train, List<MauThuNghiem> Test) ChiaPhanTang8020(
        IReadOnlyList<MauThuNghiem> items,
        int seed = 42)
    {
        var rng = new Random(seed);
        var train = new List<MauThuNghiem>();
        var test = new List<MauThuNghiem>();

        foreach (var group in items.GroupBy(x => x.MucBen).OrderBy(g => g.Key))
        {
            var shuffled = group.OrderBy(_ => rng.Next()).ToList();
            int testCount = Math.Max(1, (int)Math.Round(shuffled.Count * 0.2));
            if (testCount >= shuffled.Count && shuffled.Count > 1) testCount = shuffled.Count - 1;

            test.AddRange(shuffled.Take(testCount));
            train.AddRange(shuffled.Skip(testCount));
        }

        return (train, test);
    }

    public static KetQuaDanhGiaMl DanhGiaTrenTapTest(
        MoHinhArtifact model,
        IReadOnlyList<MauThuNghiem> testSet,
        int soMauTrain)
    {
        double sumDeltaE = 0;
        int correct = 0;
        var matrix = new[] { new int[3], new int[3], new int[3] };

        foreach (var m in testSet)
        {
            var tps = LayThanhPhanMau(m);
            var x = FeatureBuilder.TrichDacTrungV2(
                tps, m.CheDo, m.LoaiSoi!, m.ChatCamMau!,
                m.GioNgam, m.SoLanNhung, m.MucPhoiSang);
            var z = model.Scaler.Transform(x);

            var (h, s, l) = model.Knn.Predict(z);
            string hexPred = ColorMath.HslSangHex(h, s, l);
            sumDeltaE += ColorMath.TinhDeltaE76(hexPred, m.MaHexKetQua);

            var (mucPred, _, _) = model.Logistic.Predict(z);
            int actualIdx = LogisticFastnessModel.ClassToIndex(m.MucBen);
            int predIdx = LogisticFastnessModel.ClassToIndex(mucPred);
            matrix[actualIdx][predIdx]++;
            if (actualIdx == predIdx) correct++;
        }

        double mae = testSet.Count > 0 ? sumDeltaE / testSet.Count : 0;
        double acc = testSet.Count > 0 ? (double)correct / testSet.Count : 0;

        return new KetQuaDanhGiaMl(mae, acc, matrix, soMauTrain, testSet.Count);
    }
}
