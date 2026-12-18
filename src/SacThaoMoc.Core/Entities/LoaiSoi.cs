namespace SacThaoMoc.Core.Entities;

public class LoaiSoi
{
    public short Id { get; set; }
    public string Ma { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public decimal HeSoHapThu { get; set; }
    public short DiemCongBen { get; set; }
    public decimal DoBong { get; set; }
    public decimal DoCung { get; set; }
    public decimal DoTho { get; set; }
    public decimal BuocDet { get; set; }
}
