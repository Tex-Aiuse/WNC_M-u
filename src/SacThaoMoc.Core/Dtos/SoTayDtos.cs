using System.ComponentModel.DataAnnotations;

namespace SacThaoMoc.Core.Dtos;

public class SoTayCreateDto
{
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(120, ErrorMessage = "Tiêu đề tối đa 120 ký tự")]
    public string TieuDe { get; set; } = string.Empty;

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

    public Guid? KetQuaDuDoanId { get; set; }

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự")]
    public string? GhiChuCaNhan { get; set; }
}

public record SoTayNguyenLieuDto(
    string Slug,
    string Ten,
    string NhomMau);

public record SoTayItemDto(
    Guid Id,
    string TieuDe,
    SoTayNguyenLieuDto NguyenLieu,
    string LoaiSoi,
    string ChatCamMau,
    int GioNgam,
    int SoLanNhung,
    int MucPhoiSang,
    string MaHexDuDoan,
    string? TenSacDo,
    string MucBen,
    string? GhiChuCaNhan,
    DateTimeOffset TaoLuc,
    string CheDo = "don",
    IReadOnlyList<ThanhPhanOutputDto>? ThanhPhan = null);

public class MauThuNghiemCreateDto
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

    [StringLength(200, ErrorMessage = "Ghi chú tỷ lệ tối đa 200 ký tự")]
    public string? TyLeGhiChu { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã màu HEX")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu phải có dạng #RRGGBB")]
    public string MaHexKetQua { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Điểm bền phải từ 0 đến 100")]
    public int DiemBen { get; set; }

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự")]
    public string? GhiChu { get; set; }
}

public record MauThuNghiemResponseDto(
    Guid Id,
    string NguyenLieu,
    string LoaiSoi,
    string ChatCamMau,
    int GioNgam,
    int SoLanNhung,
    int MucPhoiSang,
    string? TyLeGhiChu,
    string MaHexKetQua,
    int DiemBen,
    string MucBen,
    string Nguon,
    string TrangThai,
    string? GhiChu,
    DateTimeOffset TaoLuc,
    string CheDo = "don",
    IReadOnlyList<ThanhPhanOutputDto>? ThanhPhan = null);
