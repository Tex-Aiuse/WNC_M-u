using System.ComponentModel.DataAnnotations;

namespace SacThaoMoc.Core.Dtos;

public class ThanhPhanInputDto
{
    [Required(ErrorMessage = "Vui lòng chọn nguyên liệu thành phần")]
    public string NguyenLieu { get; set; } = string.Empty;

    [Range(10, 100, ErrorMessage = "Tỉ lệ mỗi thành phần phải từ 10 đến 100")]
    public int TiLe { get; set; } = 100;

    [Range(1, 6, ErrorMessage = "Số lần nhúng mỗi lớp phải từ 1 đến 6")]
    public int? SoLanNhung { get; set; }
}

public record ThanhPhanOutputDto(
    string NguyenLieu,
    string Ten,
    string MaHexGoc,
    int TiLe,
    int? SoLanNhung);

public class DuDoanRequestDto
{
    public string? NguyenLieu { get; set; }

    public string CheDo { get; set; } = "don";

    public List<ThanhPhanInputDto>? ThanhPhan { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại sợi")]
    public string LoaiSoi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn chất cầm màu")]
    public string ChatCamMau { get; set; } = string.Empty;

    [Range(1, 24, ErrorMessage = "Giờ ngâm phải từ 1 đến 24")]
    public int GioNgam { get; set; } = 6;

    [Range(1, 6, ErrorMessage = "Số lần nhúng phải từ 1 đến 6")]
    public int SoLanNhung { get; set; } = 3;

    [Range(1, 5, ErrorMessage = "Mức phơi sáng phải từ 1 đến 5")]
    public int MucPhoiSang { get; set; } = 3;
}

public record XacSuatBenDto(
    double Cao,
    double Vua,
    double NhayCam);

public record AnhHuongItemDto(
    string YeuTo,
    int PhanTram,
    string GiaiThich);

public record VatLySoiDto(
    string DoRu,
    string DoBong);

public record DuDoanResponseDto(
    Guid Id,
    string MoHinh,
    string MaHex,
    string MaHexPhaiMau,
    string TenSacDo,
    string MoTaThiGiac,
    int DiemBen,
    string MucBen,
    Dictionary<string, double> XacSuatBen,
    int TiLeGiuMauPhanTram,
    string LoiKhuyenChamSoc,
    IReadOnlyList<AnhHuongItemDto> AnhHuong,
    VatLySoiDto VatLySoi,
    string CheDo = "don",
    IReadOnlyList<ThanhPhanOutputDto>? ThanhPhan = null,
    string? CachPha = null);

public class SoSanhRequestDto
{
    public string? NguyenLieu { get; set; }

    public string CheDo { get; set; } = "don";

    public List<ThanhPhanInputDto>? ThanhPhan { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại sợi A")]
    public string SoiA { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại sợi B")]
    public string SoiB { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn chất cầm màu")]
    public string ChatCamMau { get; set; } = string.Empty;

    [Range(1, 24, ErrorMessage = "Giờ ngâm phải từ 1 đến 24")]
    public int GioNgam { get; set; } = 6;

    [Range(1, 6, ErrorMessage = "Số lần nhúng phải từ 1 đến 6")]
    public int SoLanNhung { get; set; } = 3;

    [Range(1, 5, ErrorMessage = "Mức phơi sáng phải từ 1 đến 5")]
    public int MucPhoiSang { get; set; } = 3;
}

public record ChenhLechDto(
    double DeltaE,
    int DiemBen,
    int DoPhai,
    string NhanDinh);

public record SoSanhResponseDto(
    DuDoanResponseDto A,
    DuDoanResponseDto B,
    ChenhLechDto ChenhLech);
