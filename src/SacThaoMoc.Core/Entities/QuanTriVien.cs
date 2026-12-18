namespace SacThaoMoc.Core.Entities;

public class QuanTriVien
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = "quan_tri";
    public short SoLanSai { get; set; }
    public DateTimeOffset? KhoaDen { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
