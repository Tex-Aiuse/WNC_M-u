using SacThaoMoc.Core.Dtos;

namespace SacThaoMoc.Core.Interfaces;

public interface IPredictionService
{
    Task<DuDoanResponseDto> DuDoanAsync(DuDoanRequestDto request, CancellationToken ct = default);
}
