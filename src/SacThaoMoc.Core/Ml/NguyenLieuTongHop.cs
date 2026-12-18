using System.Globalization;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Core.Ml;

public sealed record NguyenLieuTongHopInfo(
    double H0,
    double S0,
    double L0,
    double DiemBenCoSo,
    int SoThanhPhan,
    double DoPhanTanHue,
    double LaTron,
    double LaChongLop);

public static class NguyenLieuTongHop
{
    public static NguyenLieuTongHopInfo Gop(
        IReadOnlyList<ThanhPhanDaGiai> thanhPhans,
        string cheDo)
    {
        if (thanhPhans.Count == 0)
            throw new ArgumentException("Cần ít nhất 1 thành phần nguyên liệu.");

        if (cheDo == "don" || thanhPhans.Count == 1)
        {
            var nl = thanhPhans[0].NguyenLieu;
            var (h0, s0, l0) = ColorMath.HexSangHsl(nl.MaHexGoc);
            return new NguyenLieuTongHopInfo(
                H0: h0,
                S0: s0,
                L0: l0,
                DiemBenCoSo: nl.DiemBenCoSo,
                SoThanhPhan: 1,
                DoPhanTanHue: 0.0,
                LaTron: 0.0,
                LaChongLop: 0.0);
        }

        var hslList = thanhPhans.Select(tp =>
        {
            var (h, s, l) = ColorMath.HexSangHsl(tp.NguyenLieu.MaHexGoc);
            double w = tp.TiLe * (0.5 + s / 200.0);
            if (cheDo == "chong_lop")
            {
                w *= 0.6 + 0.25 * tp.SoLanNhung;
            }
            return (Tp: tp, H: h, S: s, L: l, W: w);
        }).ToList();

        double sumW = hslList.Sum(x => x.W);
        double sumSin = 0, sumCos = 0, sumS = 0, sumL = 0, sumBen = 0;

        foreach (var item in hslList)
        {
            double wn = item.W / sumW;
            double rad = item.H * Math.PI / 180.0;
            sumSin += wn * Math.Sin(rad);
            sumCos += wn * Math.Cos(rad);
            sumS += wn * item.S;
            sumL += wn * item.L;
            sumBen += wn * item.Tp.NguyenLieu.DiemBenCoSo;
        }

        double resultant = Math.Sqrt(sumSin * sumSin + sumCos * sumCos);
        double doPhanTanHue = Math.Clamp(1.0 - resultant, 0.0, 1.0);
        double hueTron = ColorMath.TrungBinhVongHue(hslList.Select(x => (x.H, x.W)));

        if (cheDo == "tron")
        {
            double benTron = doPhanTanHue > 0.45 ? sumBen - 6.0 : sumBen; // lệch hue > ~120° màu đục hơn
            return new NguyenLieuTongHopInfo(
                H0: hueTron,
                S0: Math.Clamp(sumS, 0, 100),
                L0: Math.Clamp(sumL, 0, 100),
                DiemBenCoSo: Math.Clamp(benTron, 0, 100),
                SoThanhPhan: thanhPhans.Count,
                DoPhanTanHue: doPhanTanHue,
                LaTron: 1.0,
                LaChongLop: 0.0);
        }

        // chong_lop: trừ màu (subtractive) trong RGB tuyến tính, thứ tự lớp ảnh hưởng trực tiếp
        var (rAcc, gAcc, bAcc) = HexSangLinearRgb(thanhPhans[0].NguyenLieu.MaHexGoc);
        double p0 = 0.55 + 0.12 * thanhPhans[0].SoLanNhung;
        rAcc = Math.Pow(Math.Clamp(rAcc, 0.02, 1.0), p0);
        gAcc = Math.Pow(Math.Clamp(gAcc, 0.02, 1.0), p0);
        bAcc = Math.Pow(Math.Clamp(bAcc, 0.02, 1.0), p0);

        for (int i = 1; i < thanhPhans.Count; i++)
        {
            var (ri, gi, bi) = HexSangLinearRgb(thanhPhans[i].NguyenLieu.MaHexGoc);
            double k = 0.45 + 0.18 * thanhPhans[i].SoLanNhung;
            rAcc *= Math.Pow(Math.Clamp(ri, 0.02, 1.0), k);
            gAcc *= Math.Pow(Math.Clamp(gi, 0.02, 1.0), k);
            bAcc *= Math.Pow(Math.Clamp(bi, 0.02, 1.0), k);
        }

        string hexChong = LinearRgbSangHex(rAcc, gAcc, bAcc);
        var (hChong, sChong, lChong) = ColorMath.HexSangHsl(hexChong);
        double minBen = thanhPhans.Min(x => x.NguyenLieu.DiemBenCoSo);

        return new NguyenLieuTongHopInfo(
            H0: hChong,
            S0: sChong,
            L0: lChong,
            DiemBenCoSo: minBen,
            SoThanhPhan: thanhPhans.Count,
            DoPhanTanHue: doPhanTanHue,
            LaTron: 0.0,
            LaChongLop: 1.0);
    }

    private static (double R, double G, double B) HexSangLinearRgb(string hex)
    {
        var clean = hex.Trim().TrimStart('#');
        double sr = int.Parse(clean[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double sg = int.Parse(clean[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        double sb = int.Parse(clean[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        static double Lin(double c) => c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        return (Lin(sr), Lin(sg), Lin(sb));
    }

    private static string LinearRgbSangHex(double r, double g, double b)
    {
        static int Srgb(double c)
        {
            c = Math.Clamp(c, 0, 1);
            double v = c <= 0.0031308 ? c * 12.92 : 1.055 * Math.Pow(c, 1.0 / 2.4) - 0.055;
            return Math.Clamp((int)Math.Round(v * 255.0), 0, 255);
        }

        return $"#{Srgb(r):X2}{Srgb(g):X2}{Srgb(b):X2}";
    }
}
