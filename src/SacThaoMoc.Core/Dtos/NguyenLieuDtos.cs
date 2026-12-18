namespace SacThaoMoc.Core.Dtos;

public record NguyenLieuQueryDto(
    string? NhomMau = null,
    int? Mua = null,
    string? Q = null,
    string? SapXep = null,
    int Trang = 1,
    int KichThuoc = 12);

public record NguyenLieuItemDto(
    string Slug,
    string Ten,
    string? TenKhoaHoc,
    string BoPhanDung,
    string NhomMau,
    string MaHexGoc,
    string TomTat,
    string MucBen,
    short[] ThangThuHai,
    int SoCongThuc);

public record QuyTrinhDto(
    string? ChatCamMauMacDinh,
    short GioNgam,
    short SoLanNhung,
    string? TyLeTrenKg,
    string? KhoangNhietDo,
    string? GhiChuCamMau);

public record NguyenLieuChiTietDto(
    string Slug,
    string Ten,
    string? TenKhoaHoc,
    string BoPhanDung,
    string? VungMien,
    string NhomMau,
    string MaHexGoc,
    string TomTat,
    string? CauChuyen,
    string? DacDiemSacDo,
    string? CamGiacBeMat,
    string? LuuYChamSoc,
    QuyTrinhDto QuyTrinh,
    short DiemBenCoSo,
    string MucBen,
    short[] ThangThuHai,
    int? InaturalistTaxonId,
    string? AnhUrl);

public record MauTheoSoiItemDto(
    string LoaiSoi,
    string ChatCamMau,
    string MaHex,
    string TenSacDo,
    short DiemBen,
    string MucBen,
    int SoMau,
    int SoMauThat);

public record MauTheoSoiResponseDto(
    string Slug,
    IReadOnlyList<MauTheoSoiItemDto> MaTran);
