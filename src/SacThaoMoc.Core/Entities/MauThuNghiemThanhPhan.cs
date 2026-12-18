namespace SacThaoMoc.Core.Entities;

public class MauThuNghiemThanhPhan
{
    public Guid MauThuNghiemId { get; set; }
    public short ThuTu { get; set; }
    public Guid NguyenLieuId { get; set; }
    public short TiLe { get; set; }
    public short? SoLanNhung { get; set; }

    public MauThuNghiem? MauThuNghiem { get; set; }
    public NguyenLieu? NguyenLieu { get; set; }
}
