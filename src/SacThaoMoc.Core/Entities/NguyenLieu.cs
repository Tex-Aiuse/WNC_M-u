namespace SacThaoMoc.Core.Entities;

public class NguyenLieu
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string? TenKhoaHoc { get; set; }
    public string BoPhanDung { get; set; } = string.Empty;
    public string? VungMien { get; set; }
    public short NhomMauId { get; set; }
    public string MaHexGoc { get; set; } = string.Empty;
    public string TomTat { get; set; } = string.Empty;
    public string? CauChuyen { get; set; }
    public string? DacDiemSacDo { get; set; }
    public string? CamGiacBeMat { get; set; }
    public string? LuuYChamSoc { get; set; }
    public short? ChatCamMauMacDinhId { get; set; }
    public short GioNgamMacDinh { get; set; } = 6;
    public short SoLanNhungMacDinh { get; set; } = 3;
    public string? TyLeTrenKg { get; set; }
    public string? KhoangNhietDo { get; set; }
    public string? GhiChuCamMau { get; set; }
    public short DiemBenCoSo { get; set; }
    public string MucBenCoSo { get; set; } = string.Empty;
    public short[] ThangThuHai { get; set; } = [];
    public int? InaturalistTaxonId { get; set; }
    public string? AnhUrl { get; set; }
    public bool LaDoNguoiDungThem { get; set; }
    public bool DaXoa { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public NhomMau? NhomMau { get; set; }
    public ChatCamMau? ChatCamMauMacDinh { get; set; }
    public ICollection<MauThuNghiem> MauThuNghiems { get; set; } = new List<MauThuNghiem>();
}
