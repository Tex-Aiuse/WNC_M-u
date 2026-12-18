namespace SacThaoMoc.Core.Dtos;

public record NhomMauDto(
    string Ma,
    string Ten,
    short ThuTu);

public record LoaiSoiDto(
    string Ma,
    string Ten,
    string? MoTa,
    decimal HeSoHapThu,
    short DiemCongBen,
    decimal DoBong,
    decimal DoCung,
    decimal DoTho,
    decimal BuocDet);

public record ChatCamMauDto(
    string Ma,
    string Ten,
    string? MoTa,
    short LechHue,
    short LechBaoHoa,
    short LechSang,
    short LechBen,
    string? GhiChuHoaHoc);
