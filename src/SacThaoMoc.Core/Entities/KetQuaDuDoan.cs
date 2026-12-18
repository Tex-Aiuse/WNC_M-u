namespace SacThaoMoc.Core.Entities;

public class KetQuaDuDoan
{
    public Guid Id { get; set; }
    public Guid? AnonId { get; set; }
    public Guid NguyenLieuId { get; set; }
    public short LoaiSoiId { get; set; }
    public short ChatCamMauId { get; set; }
    public short GioNgam { get; set; }
    public short SoLanNhung { get; set; }
    public short MucPhoiSang { get; set; }
    public Guid? MoHinhId { get; set; }
    public string HexDuDoan { get; set; } = string.Empty;
    public string HexPhaiMau { get; set; } = string.Empty;
    public string? TenSacDo { get; set; }
    public short DiemBen { get; set; }
    public string MucBen { get; set; } = string.Empty;
    public string XacSuatBen { get; set; } = "{}";
    public string AnhHuong { get; set; } = "[]";
    public string CheDo { get; set; } = "don";
    public string? ThanhPhan { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public NguyenLieu? NguyenLieu { get; set; }
    public LoaiSoi? LoaiSoi { get; set; }
    public ChatCamMau? ChatCamMau { get; set; }
    public MoHinhMl? MoHinh { get; set; }
}
