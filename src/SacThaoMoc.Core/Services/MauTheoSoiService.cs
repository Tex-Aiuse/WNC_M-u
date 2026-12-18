using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public class MauTheoSoiService(
    INguyenLieuRepository nguyenLieuRepository,
    IMauTheoSoiRepository mauTheoSoiRepository)
{
    public async Task<MauTheoSoiResponseDto?> LayMaTranAsync(
        string slug,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;

        var nl = await nguyenLieuRepository.LayTheoSlugAsync(slug, ct);
        if (nl is null) return null;

        var rows = await mauTheoSoiRepository.LayMauDaDuyetTheoNguyenLieuAsync(nl.Id, ct);

        var maTran = rows
            .Where(r => r.LoaiSoi is not null && r.ChatCamMau is not null)
            .GroupBy(r => (
                SoiId: r.LoaiSoiId,
                SoiMa: r.LoaiSoi!.Ma,
                CamId: r.ChatCamMauId,
                CamMa: r.ChatCamMau!.Ma))
            .OrderBy(g => g.Key.SoiId)
            .ThenBy(g => g.Key.CamId)
            .Select(g =>
            {
                var h = TrungBinhVongHue(g.Select(x => (double)x.H));
                var s = g.Average(x => (double)x.S);
                var l = g.Average(x => (double)x.L);
                var hex = HslSangHex(h, s, l);
                var diemBen = (short)Math.Clamp(Math.Round(g.Average(x => (double)x.DiemBen)), 0, 100);
                var mucBen = diemBen >= 70 ? "cao" : diemBen >= 40 ? "vua" : "nhay_cam";
                var tenSac = ApiNgoaiService.TaoMauDuPhong(hex).TenSacDo;
                var soMau = g.Count();
                var soMauThat = g.Count(x => x.Nguon == "du_lieu_goc");

                return new MauTheoSoiItemDto(
                    LoaiSoi: g.Key.SoiMa,
                    ChatCamMau: g.Key.CamMa,
                    MaHex: hex,
                    TenSacDo: tenSac,
                    DiemBen: diemBen,
                    MucBen: mucBen,
                    SoMau: soMau,
                    SoMauThat: soMauThat);
            })
            .ToList();

        return new MauTheoSoiResponseDto(nl.Slug, maTran);
    }

    public static double TrungBinhVongHue(IEnumerable<double> huesDeg)
    {
        double sumSin = 0, sumCos = 0;
        foreach (var h in huesDeg)
        {
            var rad = h * Math.PI / 180.0;
            sumSin += Math.Sin(rad);
            sumCos += Math.Cos(rad);
        }

        if (Math.Abs(sumSin) < 1e-12 && Math.Abs(sumCos) < 1e-12) return 0;
        var deg = Math.Atan2(sumSin, sumCos) * 180.0 / Math.PI;
        return (deg % 360.0 + 360.0) % 360.0;
    }

    private static string HslSangHex(double h, double s, double l)
    {
        s = Math.Clamp(s, 0, 100) / 100.0;
        l = Math.Clamp(l, 0, 100) / 100.0;
        h = (h % 360.0 + 360.0) % 360.0;

        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
        double m = l - c / 2.0;

        (double r, double g, double b) = (int)(h / 60.0) switch
        {
            0 => (c, x, 0.0),
            1 => (x, c, 0.0),
            2 => (0.0, c, x),
            3 => (0.0, x, c),
            4 => (x, 0.0, c),
            _ => (c, 0.0, x),
        };

        int R = Math.Clamp((int)Math.Round((r + m) * 255), 0, 255);
        int G = Math.Clamp((int)Math.Round((g + m) * 255), 0, 255);
        int B = Math.Clamp((int)Math.Round((b + m) * 255), 0, 255);
        return $"#{R:X2}{G:X2}{B:X2}";
    }
}
