namespace SacThaoMoc.Core.Dtos;

public record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int Trang,
    int KichThuoc,
    int TongSo);
