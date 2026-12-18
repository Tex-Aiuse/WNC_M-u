namespace SacThaoMoc.Core.Ml;

public sealed record KnnSample(double[] Z, double H, double S, double L);

public sealed class KnnColorModel
{
    private const double Epsilon = 1e-6;
    private static readonly int[] UngVienK = [3, 5, 7, 9];

    public int K { get; init; } = 5;
    public KnnSample[] Samples { get; init; } = [];

    public static KnnColorModel Fit(double[][] zTrain, (double H, double S, double L)[] yTrain, int? fixedK = null)
    {
        var samples = new KnnSample[zTrain.Length];
        for (int i = 0; i < zTrain.Length; i++)
        {
            samples[i] = new KnnSample(zTrain[i], yTrain[i].H, yTrain[i].S, yTrain[i].L);
        }

        int bestK = fixedK ?? ChonKQua5Fold(samples);
        return new KnnColorModel { K = bestK, Samples = samples };
    }

    public (double H, double S, double L) Predict(double[] z)
        => PredictCore(z, Samples, K);

    private static int ChonKQua5Fold(KnnSample[] all)
    {
        if (all.Length < 10) return Math.Min(5, Math.Max(1, all.Length));

        const int folds = 5;
        int bestK = 5;
        double bestMae = double.MaxValue;

        foreach (int k in UngVienK)
        {
            if (k >= all.Length) continue;
            double sumDeltaE = 0;
            int count = 0;

            for (int f = 0; f < folds; f++)
            {
                var train = new List<KnnSample>();
                var val = new List<KnnSample>();
                for (int i = 0; i < all.Length; i++)
                {
                    if (i % folds == f) val.Add(all[i]);
                    else train.Add(all[i]);
                }

                if (train.Count == 0 || val.Count == 0) continue;
                int kEff = Math.Min(k, train.Count);
                foreach (var item in val)
                {
                    var pred = PredictCore(item.Z, train, kEff);
                    string hexPred = ColorMath.HslSangHex(pred.H, pred.S, pred.L);
                    string hexTrue = ColorMath.HslSangHex(item.H, item.S, item.L);
                    sumDeltaE += ColorMath.TinhDeltaE76(hexPred, hexTrue);
                    count++;
                }
            }

            double mae = count > 0 ? sumDeltaE / count : double.MaxValue;
            if (mae < bestMae)
            {
                bestMae = mae;
                bestK = k;
            }
        }

        return bestK;
    }

    private static (double H, double S, double L) PredictCore(
        double[] z,
        IReadOnlyList<KnnSample> pool,
        int k)
    {
        int kEff = Math.Clamp(k, 1, pool.Count);
        var nearest = new (double Dist, KnnSample Sample)[pool.Count];

        for (int i = 0; i < pool.Count; i++)
        {
            double d2 = 0;
            var zi = pool[i].Z;
            for (int j = 0; j < z.Length; j++)
            {
                double diff = z[j] - zi[j];
                // Ưu tiên 4 đặc trưng màu gốc (sin(h0), cos(h0), s0, l0) trong không gian Euclid
                double weight = j < 4 ? 2.0 : 1.0;
                d2 += weight * diff * diff;
            }
            nearest[i] = (Math.Sqrt(d2), pool[i]);
        }

        Array.Sort(nearest, static (a, b) => a.Dist.CompareTo(b.Dist));

        double sumW = 0, sumS = 0, sumL = 0;
        var hueWeights = new (double HueDeg, double Weight)[kEff];

        for (int i = 0; i < kEff; i++)
        {
            double w = 1.0 / (nearest[i].Dist + Epsilon);
            var s = nearest[i].Sample;
            sumW += w;
            sumS += w * s.S;
            sumL += w * s.L;
            hueWeights[i] = (s.H, w);
        }

        double h = ColorMath.TrungBinhVongHue(hueWeights);
        return (h, Math.Clamp(sumS / sumW, 0, 100), Math.Clamp(sumL / sumW, 0, 100));
    }
}
