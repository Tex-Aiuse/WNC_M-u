using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Chat;

public sealed record RetrievalResult(
    IReadOnlyList<NguyenLieu> NguyenLieus,
    IReadOnlyList<LoaiSoi> LoaiSois,
    IReadOnlyList<ChatCamMau> ChatCamMaus);

public sealed class Retriever(
    INguyenLieuRepository nguyenLieuRepo,
    ILookupRepository lookupRepo)
{
    public async Task<IReadOnlyList<NguyenLieu>> TimNguyenLieuAsync(string tuKhoa, CancellationToken ct = default)
    {
        var norm = TextNormalizer.BoDau(tuKhoa);
        if (string.IsNullOrWhiteSpace(norm)) return [];

        var (items, _) = await nguyenLieuRepo.TimKiemAsync(new NguyenLieuQueryDto { KichThuoc = 50 }, ct);
        var all = items.Select(x => x.Entity).ToList();
        if (all.Count == 0) return [];

        var stopWords = new HashSet<string>(StringComparer.Ordinal)
        {
            "la", "cu", "vo", "hoa", "qua", "cay", "re", "hat", "nhuom", "mau", "tren",
            "voi", "gi", "the", "nao", "ra", "cho", "hoi", "ve", "co", "khong", "vai",
            "soi", "cam", "ben", "bao", "nhieu", "cach", "dung", "lam", "sao", "duoc",
        };
        var tokens = TextNormalizer.TachTuKhoa(norm)
            .Where(t => !stopWords.Contains(t))
            .ToHashSet(StringComparer.Ordinal);
        if (tokens.Count == 0) tokens = TextNormalizer.TachTuKhoa(norm);

        return all
            .Select(nl =>
            {
                var hay = TextNormalizer.BoDau($"{nl.Ten} {nl.Slug} {nl.TenKhoaHoc} {nl.TomTat}");
                int score = 0;
                if (hay.Contains(norm, StringComparison.Ordinal)) score += 6;
                score += tokens.Count(t => hay.Contains(t, StringComparison.Ordinal)) * 2;
                return (Nl: nl, Score: score);
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(4)
            .Select(x => x.Nl)
            .ToList();
    }

    public async Task<RetrievalResult> TruyXuatTheoCauHoiAsync(string cauHoi, CancellationToken ct = default)
    {
        var nls = await TimNguyenLieuAsync(cauHoi, ct);
        var allSois = await lookupRepo.LayDanhSachLoaiSoiAsync(ct);
        var allCams = await lookupRepo.LayDanhSachChatCamMauAsync(ct);

        var tokens = TextNormalizer.TachTuKhoa(cauHoi);
        var matchedSois = allSois
            .Where(s => tokens.Any(t => TextNormalizer.BoDau($"{s.Ten} {s.Ma}").Contains(t, StringComparison.Ordinal)))
            .ToList();
        var matchedCams = allCams
            .Where(c => tokens.Any(t => TextNormalizer.BoDau($"{c.Ten} {c.Ma}").Contains(t, StringComparison.Ordinal)))
            .ToList();

        return new RetrievalResult(nls, matchedSois, matchedCams);
    }
}
