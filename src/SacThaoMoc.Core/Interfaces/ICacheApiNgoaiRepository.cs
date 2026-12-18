using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Interfaces;

public interface ICacheApiNgoaiRepository
{
    Task<CacheApiNgoai?> LayTheoKhoaAsync(string khoa, CancellationToken ct = default);
    Task LuuAsync(CacheApiNgoai entry, CancellationToken ct = default);
}
