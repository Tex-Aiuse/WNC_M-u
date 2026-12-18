namespace SacThaoMoc.Core.Entities;

public class MoHinhMl
{
    public Guid Id { get; set; }
    public string PhienBan { get; set; } = string.Empty;
    public string ThuatToan { get; set; } = string.Empty;
    public int SoMau { get; set; }
    public decimal? MaeMau { get; set; }
    public decimal? DoChinhXac { get; set; }
    public string? MaTranNhamLan { get; set; }
    public string ThamSo { get; set; } = "{}";
    public bool DangDung { get; set; }
    public DateTimeOffset HuanLuyenLuc { get; set; }
}
