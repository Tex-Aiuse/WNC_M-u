using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface ILookupRepository
{
    Task<IReadOnlyList<NhomMau>> LayDanhSachNhomMauAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LoaiSoi>> LayDanhSachLoaiSoiAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ChatCamMau>> LayDanhSachChatCamMauAsync(CancellationToken ct = default);
}
