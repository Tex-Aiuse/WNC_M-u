namespace SacThaoMoc.Core.Dtos;

public record RgbDto(int R, int G, int B);

public record HslDto(int H, int S, int L);

public record MauNgoaiDto(
    string Hex,
    RgbDto Rgb,
    HslDto Hsl,
    string TenSacDo,
    string Nguon,
    bool LaDuPhong);

public record ThucVatNgoaiDto(
    int TaxonId,
    string TenKhoaHoc,
    string? TenPhoBien,
    string? AnhUrl,
    string? GioiThieu,
    string Nguon,
    bool LaDuPhong);
