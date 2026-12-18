namespace SacThaoMoc.Core.Ml;

public sealed class LogisticFastnessModel
{
    public static readonly string[] Classes = ["cao", "vua", "nhay_cam"];

    public double[][] Weights { get; init; } = []; // 3 x 16
    public double[] Bias { get; init; } = [];      // 3
    public List<double> LossHistory { get; init; } = [];

    public static int ClassToIndex(string mucBen) => mucBen switch
    {
        "cao" => 0,
        "vua" => 1,
        _ => 2,
    };

    public static LogisticFastnessModel Fit(
        double[][] xTrain,
        int[] yTrain,
        double learningRate = 0.1,
        double lambda = 0.01,
        int maxEpochs = 3000,
        double tol = 1e-6)
    {
        int n = xTrain.Length;
        int d = xTrain[0].Length;
        const int c = 3;

        var w = new double[c][];
        for (int k = 0; k < c; k++) w[k] = new double[d];
        var b = new double[c];
        var gradW = new double[c][];
        for (int k = 0; k < c; k++) gradW[k] = new double[d];
        var gradB = new double[c];
        var lossHistory = new List<double>();

        double prevLoss = double.MaxValue;

        for (int epoch = 0; epoch < maxEpochs; epoch++)
        {
            for (int k = 0; k < c; k++)
            {
                Array.Clear(gradW[k]);
                gradB[k] = 0;
            }

            double ceLoss = 0;
            for (int i = 0; i < n; i++)
            {
                var xi = xTrain[i];
                var probs = Softmax(w, b, xi);
                int yi = yTrain[i];
                ceLoss -= Math.Log(Math.Max(probs[yi], 1e-12));

                for (int k = 0; k < c; k++)
                {
                    double err = probs[k] - (k == yi ? 1.0 : 0.0);
                    gradB[k] += err;
                    for (int j = 0; j < d; j++)
                    {
                        gradW[k][j] += err * xi[j];
                    }
                }
            }

            double reg = 0;
            for (int k = 0; k < c; k++)
            {
                for (int j = 0; j < d; j++) reg += w[k][j] * w[k][j];
            }

            double loss = ceLoss / n + lambda * reg;
            lossHistory.Add(loss);

            if (Math.Abs(prevLoss - loss) < tol)
                break;
            prevLoss = loss;

            for (int k = 0; k < c; k++)
            {
                b[k] -= learningRate * (gradB[k] / n);
                for (int j = 0; j < d; j++)
                {
                    double g = gradW[k][j] / n + 2.0 * lambda * w[k][j];
                    w[k][j] -= learningRate * g;
                }
            }
        }

        return new LogisticFastnessModel { Weights = w, Bias = b, LossHistory = lossHistory };
    }

    public (string MucBen, int DiemBen, Dictionary<string, double> XacSuat) Predict(double[] z)
    {
        var p = Softmax(Weights, Bias, z);

        int bestIdx = 0;
        if (p[1] > p[bestIdx]) bestIdx = 1;
        if (p[2] > p[bestIdx]) bestIdx = 2;

        double pCao = Math.Round(p[0], 4);
        double pVua = Math.Round(p[1], 4);
        double pNhay = Math.Round(Math.Max(0, 1.0 - pCao - pVua), 4);

        int diem = (int)Math.Clamp(
            Math.Round(0.85 * p[0] * 100.0 + 0.55 * p[1] * 100.0 + 0.25 * p[2] * 100.0),
            0, 100);

        var xacSuat = new Dictionary<string, double>
        {
            ["cao"] = pCao,
            ["vua"] = pVua,
            ["nhay_cam"] = pNhay,
        };

        return (Classes[bestIdx], diem, xacSuat);
    }

    public static double[] Softmax(double[][] w, double[] b, double[] x)
    {
        const int c = 3;
        var logits = new double[c];
        double maxLogit = double.NegativeInfinity;

        for (int k = 0; k < c; k++)
        {
            double sum = b[k];
            var wk = w[k];
            for (int j = 0; j < x.Length; j++) sum += wk[j] * x[j];
            logits[k] = sum;
            if (sum > maxLogit) maxLogit = sum;
        }

        var exp = new double[c];
        double sumExp = 0;
        for (int k = 0; k < c; k++)
        {
            exp[k] = Math.Exp(logits[k] - maxLogit);
            sumExp += exp[k];
        }

        for (int k = 0; k < c; k++) exp[k] /= sumExp;
        return exp;
    }
}
