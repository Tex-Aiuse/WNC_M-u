using System.ComponentModel.DataAnnotations;

namespace SacThaoMoc.Core.Dtos;

public class AdminDangNhapDto
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;
}

public record AdminThongTinDto(
    Guid Id,
    string Email,
    string HoTen,
    string VaiTro);

public class AdminNguyenLieuUpsertDto
{
    [Required(ErrorMessage = "Vui lòng nhập slug")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên nguyên liệu")]
    public string Ten { get; set; } = string.Empty;

    public string? TenKhoaHoc { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập bộ phận dùng")]
    public string BoPhanDung { get; set; } = string.Empty;

    public string? VungMien { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhóm màu")]
    public string NhomMau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mã màu HEX gốc")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu phải có dạng #RRGGBB")]
    public string MaHexGoc { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tóm tắt")]
    public string TomTat { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Điểm bền cơ sở phải từ 0 đến 100")]
    public short DiemBenCoSo { get; set; } = 60;

    public short[] ThangThuHai { get; set; } = [];
    public string? ChatCamMauMacDinh { get; set; }
    public short GioNgamMacDinh { get; set; } = 6;
    public short SoLanNhungMacDinh { get; set; } = 3;
    public int? InaturalistTaxonId { get; set; }
}

public class AdminMauDuyetDto
{
    [Required(ErrorMessage = "Vui lòng chọn trạng thái duyệt")]
    [RegularExpression("^(da_duyet|tu_choi)$", ErrorMessage = "Trạng thái phải là da_duyet hoặc tu_choi")]
    public string TrangThai { get; set; } = string.Empty;
}

public record AdminMoHinhDto(
    string PhienBan,
    string ThuatToan,
    int SoMau,
    decimal? MaeMau,
    decimal? DoChinhXac,
    DateTimeOffset HuanLuyenLuc,
    bool DangHuanLuyen);

public record AdminHuanLuyenAcceptedDto(
    string ThongBao,
    bool DangHuanLuyen,
    DateTimeOffset YeuCauLuc);
