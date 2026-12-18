using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Ml;

public static class FeatureBuilder
{
    public const int SoChieu = 16;

    // Chỉ số nhóm đặc trưng phục vụ giải thích anhHuong (05-ML-SPEC.md §6)
    public static readonly int[] NhomChatCamMau = [9, 10, 11, 12];
    public static readonly int[] NhomLoaiSoi = [5, 6, 7, 8];
    public static readonly int[] NhomSoLanNhung = [14];
    public static readonly int[] NhomGioNgamVaPhoi = [13, 15];

    public static double[] TrichDacTrung(
        NguyenLieu nl,
        LoaiSoi soi,
        ChatCamMau cam,
        int gioNgam,
        int soLanNhung,
        int mucPhoiSang)
    {
        var (h0, s0, l0) = ColorMath.HexSangHsl(nl.MaHexGoc);
        double rad = h0 * Math.PI / 180.0;

        return
        [
            Math.Sin(rad),
            Math.Cos(rad),
            s0,
            l0,
            nl.DiemBenCoSo,
            (double)soi.HeSoHapThu,
            soi.DiemCongBen,
            (double)soi.DoBong,
            (double)soi.DoTho,
            cam.LechHue,
            cam.LechBaoHoa,
            cam.LechSang,
            cam.LechBen,
            gioNgam,
            soLanNhung,
            mucPhoiSang,
        ];
    }
}
