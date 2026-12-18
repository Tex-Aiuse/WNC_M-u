namespace SacThaoMoc.Core.Entities;

public class MauThuNghiem
{
    public Guid Id { get; set; }
    public Guid NguyenLieuId { get; set; }
    public short LoaiSoiId { get; set; }
    public short ChatCamMauId { get; set; }
    public short GioNgam { get; set; }
    public short SoLanNhung { get; set; }
    public short MucPhoiSang { get; set; }
    public string? TyLeGhiChu { get; set; }
    public string MaHexKetQua { get; set; } = string.Empty;
    public decimal H { get; set; }
    public decimal S { get; set; }
    public decimal L { get; set; }
    public short DiemBen { get; set; }
    public string MucBen { get; set; } = string.Empty;
    public string Nguon { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "da_duyet";
    public string CheDo { get; set; } = "don";
    public Guid? AnonId { get; set; }
    public string? GhiChu { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public NguyenLieu? NguyenLieu { get; set; }
    public LoaiSoi? LoaiSoi { get; set; }
    public ChatCamMau? ChatCamMau { get; set; }
    public ICollection<MauThuNghiemThanhPhan> ThanhPhans { get; set; } = new List<MauThuNghiemThanhPhan>();
}
