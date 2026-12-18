using System.Globalization;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Core.Services;

public record SoSanhResult(
    SoSanhResponseDto? Response,
    IDictionary<string, string[]> Errors)
{
    public bool IsValid => Errors.Count == 0 && Response is not null;
}

public class SoSanhService(
    IPredictionService predictionService,
    ILookupRepository lookupRepository)
{
    public async Task<SoSanhResult> SoSanhAsync(SoSanhRequestDto req, CancellationToken ct = default)
    {
        var soiAKey = (req.SoiA ?? string.Empty).Trim().ToLowerInvariant();
        var soiBKey = (req.SoiB ?? string.Empty).Trim().ToLowerInvariant();
        var errors = new Dictionary<string, string[]>();

        var danhSachSoi = await lookupRepository.LayDanhSachLoaiSoiAsync(ct);
        var mapSoi = danhSachSoi.ToDictionary(x => x.Ma, StringComparer.OrdinalIgnoreCase);

        if (!mapSoi.TryGetValue(soiAKey, out var soiA))
            errors["soiA"] = ["Loại sợi A không hợp lệ"];

        if (!mapSoi.TryGetValue(soiBKey, out var soiB))
            errors["soiB"] = ["Loại sợi B không hợp lệ"];

        if (soiA is not null && soiB is not null &&
            string.Equals(soiA.Ma, soiB.Ma, StringComparison.OrdinalIgnoreCase))
        {
            errors["soiB"] = ["Hai loại sợi so sánh phải khác nhau"];
        }

        if (errors.Count > 0)
            return new SoSanhResult(null, errors);

        var reqA = new DuDoanRequestDto
        {
            NguyenLieu = req.NguyenLieu,
            CheDo = req.CheDo,
            ThanhPhan = req.ThanhPhan,
            LoaiSoi = soiA!.Ma,
            ChatCamMau = req.ChatCamMau,
            GioNgam = req.GioNgam,
            SoLanNhung = req.SoLanNhung,
            MucPhoiSang = req.MucPhoiSang,
        };

        var reqB = new DuDoanRequestDto
        {
            NguyenLieu = req.NguyenLieu,
            CheDo = req.CheDo,
            ThanhPhan = req.ThanhPhan,
            LoaiSoi = soiB!.Ma,
            ChatCamMau = req.ChatCamMau,
            GioNgam = req.GioNgam,
            SoLanNhung = req.SoLanNhung,
            MucPhoiSang = req.MucPhoiSang,
        };

        var a = await predictionService.DuDoanAsync(reqA, ct);
        var b = await predictionService.DuDoanAsync(reqB, ct);

        var deltaE = Math.Round(TinhDeltaE76(a.MaHex, b.MaHex), 1);
        var chenhBen = Math.Abs(a.DiemBen - b.DiemBen);
        var chenhPhai = Math.Abs(a.TiLeGiuMauPhanTram - b.TiLeGiuMauPhanTram);
        var nhanDinh = TaoNhanDinh(soiA, soiB, a, b, deltaE, chenhBen, chenhPhai);

        var response = new SoSanhResponseDto(
            A: a,
            B: b,
            ChenhLech: new ChenhLechDto(
                DeltaE: deltaE,
                DiemBen: chenhBen,
                DoPhai: chenhPhai,
                NhanDinh: nhanDinh));

        return new SoSanhResult(response, errors);
    }

    public static string TaoNhanDinh(
        LoaiSoi soiA,
        LoaiSoi soiB,
        DuDoanResponseDto a,
        DuDoanResponseDto b,
        double deltaE,
        int chenhBen,
        int chenhPhai)
    {
        var benHon = a.DiemBen >= b.DiemBen ? (Soi: soiA, Kq: a) : (Soi: soiB, Kq: b);
        var kemHon = a.DiemBen >= b.DiemBen ? (Soi: soiB, Kq: b) : (Soi: soiA, Kq: a);

        var inv = CultureInfo.InvariantCulture;
        var mauKhac = deltaE switch
        {
            < 2.0 => "Hai nền vải lên màu gần như tương đồng",
            < 6.0 => $"Hai nền vải chênh nhẹ về sắc độ (ΔE {deltaE.ToString("0.0", inv)})",
            _ => $"Hai nền vải khác biệt rõ về sắc độ (ΔE {deltaE.ToString("0.0", inv)})"
        };

        var doHapThu = benHon.Soi.HeSoHapThu > kemHon.Soi.HeSoHapThu
            ? $"do hệ số hấp thụ màu cao hơn ({benHon.Soi.HeSoHapThu.ToString("0.00", inv)} so với {kemHon.Soi.HeSoHapThu.ToString("0.00", inv)})"
            : benHon.Soi.HeSoHapThu < kemHon.Soi.HeSoHapThu
                ? $"dù hệ số hấp thụ màu thấp hơn ({benHon.Soi.HeSoHapThu.ToString("0.00", inv)} so với {kemHon.Soi.HeSoHapThu.ToString("0.00", inv)})"
                : $"cùng hệ số hấp thụ ({benHon.Soi.HeSoHapThu.ToString("0.00", inv)})";

        var bong = Math.Abs(benHon.Soi.DoBong - kemHon.Soi.DoBong) >= 0.25m
            ? benHon.Soi.DoBong > kemHon.Soi.DoBong
                ? $" Bề mặt {benHon.Soi.Ten} có độ bóng cao hơn ({benHon.Soi.DoBong.ToString("0.00", inv)} vs {kemHon.Soi.DoBong.ToString("0.00", inv)}), giúp màu có chiều sâu thị giác hơn."
                : $" Bề mặt {kemHon.Soi.Ten} có độ bóng cao hơn ({kemHon.Soi.DoBong.ToString("0.00", inv)} vs {benHon.Soi.DoBong.ToString("0.00", inv)}), tạo hiệu ứng bắt sáng nổi bật hơn."
            : string.Empty;

        var doBenCau = chenhBen == 0
            ? $"{benHon.Soi.Ten} và {kemHon.Soi.Ten} đạt cùng mức bền màu ({benHon.Kq.DiemBen} điểm)."
            : $"{benHon.Soi.Ten} bền hơn {kemHon.Soi.Ten} khoảng {chenhBen} điểm ({benHon.Kq.DiemBen} so với {kemHon.Kq.DiemBen}) và giữ màu tốt hơn {chenhPhai}% {doHapThu} (điểm cộng bền +{benHon.Soi.DiemCongBen} vs +{kemHon.Soi.DiemCongBen}).";

        return $"{mauKhac}. {doBenCau}{bong}";
    }

    public static double TinhDeltaE76(string hexA, string hexB)
    {
        var (l1, a1, b1) = HexSangLab(hexA);
        var (l2, a2, b2) = HexSangLab(hexB);
        var dl = l1 - l2;
        var da = a1 - a2;
        var db = b1 - b2;
        return Math.Sqrt(dl * dl + da * da + db * db);
    }

    private static (double L, double A, double B) HexSangLab(string hex)
    {
        var clean = hex.Trim().TrimStart('#');
        double r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;

        static double Linear(double c) => c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        r = Linear(r);
        g = Linear(g);
        b = Linear(b);

        // sRGB → XYZ (D65)
        double x = (r * 0.4124564 + g * 0.3575761 + b * 0.1804375) / 0.95047;
        double y = (r * 0.2126729 + g * 0.7151522 + b * 0.0721750) / 1.00000;
        double z = (r * 0.0193339 + g * 0.1191920 + b * 0.9503041) / 1.08883;

        static double F(double t) => t > 0.008856 ? Math.Cbrt(t) : (7.787 * t) + (16.0 / 116.0);
        double fx = F(x), fy = F(y), fz = F(z);

        return (116.0 * fy - 16.0, 500.0 * (fx - fy), 200.0 * (fy - fz));
    }
}
