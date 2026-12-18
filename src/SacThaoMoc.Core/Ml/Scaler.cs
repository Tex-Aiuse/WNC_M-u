namespace SacThaoMoc.Core.Ml;

public sealed class ZScoreScaler
{
    public double[] Mean { get; init; } = [];
    public double[] Std { get; init; } = [];

    public static ZScoreScaler Fit(IReadOnlyList<double[]> vectors)
    {
        if (vectors.Count == 0)
            throw new InvalidOperationException("Không có dữ liệu để chuẩn hóa.");

        int dim = vectors[0].Length;
        var mean = new double[dim];
        var std = new double[dim];

        foreach (var v in vectors)
        {
            for (int j = 0; j < dim; j++) mean[j] += v[j];
        }
        for (int j = 0; j < dim; j++) mean[j] /= vectors.Count;

        foreach (var v in vectors)
        {
            for (int j = 0; j < dim; j++)
            {
                double diff = v[j] - mean[j];
                std[j] += diff * diff;
            }
        }

        for (int j = 0; j < dim; j++)
        {
            double s = Math.Sqrt(std[j] / vectors.Count);
            std[j] = s < 1e-9 ? 1.0 : s;
        }

        return new ZScoreScaler { Mean = mean, Std = std };
    }

    public double[] Transform(double[] x)
    {
        var z = new double[x.Length];
        for (int j = 0; j < x.Length; j++)
        {
            z[j] = (x[j] - Mean[j]) / Std[j];
        }
        return z;
    }

    public double[][] TransformAll(IReadOnlyList<double[]> vectors)
    {
        var result = new double[vectors.Count][];
        for (int i = 0; i < vectors.Count; i++)
        {
            result[i] = Transform(vectors[i]);
        }
        return result;
    }
}
