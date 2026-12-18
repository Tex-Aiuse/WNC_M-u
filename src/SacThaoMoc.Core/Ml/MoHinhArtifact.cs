namespace SacThaoMoc.Core.Ml;

public sealed class MoHinhArtifact
{
    public string PhienBan { get; init; } = "v1";
    public ZScoreScaler Scaler { get; init; } = new();
    public KnnColorModel Knn { get; init; } = new();
    public LogisticFastnessModel Logistic { get; init; } = new();
}
