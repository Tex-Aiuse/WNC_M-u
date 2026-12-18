namespace SacThaoMoc.Core.Entities;

public class NhomMau
{
    public short Id { get; set; }
    public string Ma { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public short ThuTu { get; set; }

    public ICollection<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();
}
