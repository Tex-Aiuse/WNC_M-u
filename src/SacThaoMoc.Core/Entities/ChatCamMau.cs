namespace SacThaoMoc.Core.Entities;

public class ChatCamMau
{
    public short Id { get; set; }
    public string Ma { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public short LechHue { get; set; }
    public short LechBaoHoa { get; set; }
    public short LechSang { get; set; }
    public short LechBen { get; set; }
    public string? GhiChuHoaHoc { get; set; }
}
