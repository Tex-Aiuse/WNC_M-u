namespace SacThaoMoc.Core.Entities;

public class ChatNhatKy
{
    public Guid Id { get; set; }
    public Guid? AnonId { get; set; }
    public string? TrangNguon { get; set; }
    public string CauHoi { get; set; } = string.Empty;
    public string? TraLoi { get; set; }
    public int? SoTokenVao { get; set; }
    public int? SoTokenRa { get; set; }
    public bool BiTuChoi { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
