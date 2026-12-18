using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface IChatNhatKyRepository
{
    Task<int> DemHomNayAsync(Guid anonId, DateTimeOffset tuUtc, CancellationToken ct = default);
    Task LuuAsync(ChatNhatKy item, CancellationToken ct = default);
    Task<KetQuaDuDoan?> LayKetQuaDuDoanTheoIdAsync(Guid id, CancellationToken ct = default);
}
