using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public class LookupService(ILookupRepository repository)
{
    public async Task<IReadOnlyList<NhomMauDto>> LayNhomMauAsync(CancellationToken ct = default)
    {
        var items = await repository.LayDanhSachNhomMauAsync(ct);
        return items.Select(x => new NhomMauDto(x.Ma, x.Ten, x.ThuTu)).ToList();
    }

    public async Task<IReadOnlyList<LoaiSoiDto>> LayLoaiSoiAsync(CancellationToken ct = default)
    {
        var items = await repository.LayDanhSachLoaiSoiAsync(ct);
        return items.Select(x => new LoaiSoiDto(
            x.Ma,
            x.Ten,
            x.MoTa,
            x.HeSoHapThu,
            x.DiemCongBen,
            x.DoBong,
            x.DoCung,
            x.DoTho,
            x.BuocDet)).ToList();
    }

    public async Task<IReadOnlyList<ChatCamMauDto>> LayChatCamMauAsync(CancellationToken ct = default)
    {
        var items = await repository.LayDanhSachChatCamMauAsync(ct);
        return items.Select(x => new ChatCamMauDto(
            x.Ma,
            x.Ten,
            x.MoTa,
            x.LechHue,
            x.LechBaoHoa,
            x.LechSang,
            x.LechBen,
            x.GhiChuHoaHoc)).ToList();
    }
}
