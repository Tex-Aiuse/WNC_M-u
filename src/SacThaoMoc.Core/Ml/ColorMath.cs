using System.Globalization;

namespace SacThaoMoc.Core.Ml;

public static class ColorMath
{
    public static (double H, double S, double L) HexSangHsl(string hex)
    {
        var clean = hex.Trim().TrimStart('#');
        double r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double d = max - min;
        double l = (max + min) / 2.0;
        double h = 0, s = 0;

        if (d > 1e-9)
        {
            s = d / (1.0 - Math.Abs(2.0 * l - 1.0));
            if (Math.Abs(max - r) < 1e-9) h = 60.0 * (((g - b) / d) % 6.0);
            else if (Math.Abs(max - g) < 1e-9) h = 60.0 * ((b - r) / d + 2.0);
            else h = 60.0 * ((r - g) / d + 4.0);
            if (h < 0) h += 360.0;
        }

        return ((h % 360.0 + 360.0) % 360.0, Math.Clamp(s * 100.0, 0, 100), Math.Clamp(l * 100.0, 0, 100));
    }

    public static string HslSangHex(double h, double s, double l)
    {
        h = (h % 360.0 + 360.0) % 360.0;
        s = Math.Clamp(s, 0, 100) / 100.0;
        l = Math.Clamp(l, 0, 100) / 100.0;

        double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
        double x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0));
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

        int rInt = Math.Clamp((int)Math.Round((r + m) * 255.0), 0, 255);
        int gInt = Math.Clamp((int)Math.Round((g + m) * 255.0), 0, 255);
        int bInt = Math.Clamp((int)Math.Round((b + m) * 255.0), 0, 255);
        return $"#{rInt:X2}{gInt:X2}{bInt:X2}";
    }

    public static double TrungBinhVongHue(IEnumerable<(double HueDeg, double Weight)> items)
    {
        double sumSin = 0, sumCos = 0;
        foreach (var (hue, weight) in items)
        {
            double rad = hue * Math.PI / 180.0;
            sumSin += weight * Math.Sin(rad);
            sumCos += weight * Math.Cos(rad);
        }

        if (Math.Abs(sumSin) < 1e-12 && Math.Abs(sumCos) < 1e-12) return 0;
        double deg = Math.Atan2(sumSin, sumCos) * 180.0 / Math.PI;
        return (deg % 360.0 + 360.0) % 360.0;
    }

    public static (double L, double A, double B) HexSangLab(string hex)
    {
        var clean = hex.Trim().TrimStart('#');
        double r = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double g = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double b = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;

        static double Linear(double c) => c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        r = Linear(r);
        g = Linear(g);
        b = Linear(b);

        double x = (r * 0.4124564 + g * 0.3575761 + b * 0.1804375) / 0.95047;
        double y = (r * 0.2126729 + g * 0.7151522 + b * 0.0721750) / 1.00000;
        double z = (r * 0.0193339 + g * 0.1191920 + b * 0.9503041) / 1.08883;

        static double F(double t) => t > 0.008856 ? Math.Cbrt(t) : (7.787 * t) + (16.0 / 116.0);
        double fx = F(x), fy = F(y), fz = F(z);

        return (116.0 * fy - 16.0, 500.0 * (fx - fy), 200.0 * (fy - fz));
    }

    public static double TinhDeltaE76(string hexA, string hexB)
    {
        var (l1, a1, b1) = HexSangLab(hexA);
        var (l2, a2, b2) = HexSangLab(hexB);
        double dl = l1 - l2, da = a1 - a2, db = b1 - b2;
        return Math.Sqrt(dl * dl + da * da + db * db);
    }

    public static string TinhMauPhai(double h, double s, double l, int tiLeGiuMauPhanTram)
    {
        double phai = 1.0 - Math.Clamp(tiLeGiuMauPhanTram, 5, 98) / 100.0;
        double sPhai = Math.Clamp(s * (1.0 - 0.52 * phai), 4, 100);
        double lPhai = Math.Clamp(l + (94.0 - l) * (0.48 * phai), 0, 96);
        return HslSangHex(h, sPhai, lPhai);
    }
}
