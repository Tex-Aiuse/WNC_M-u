using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Core.Ml;

public static class FeatureBuilder
{
    public const int SoChieu = 16;
    public const int SoChieuV2 = 20;

    // Chỉ số nhóm đặc trưng phục vụ giải thích anhHuong (05-ML-SPEC.md §6 + 06-V2 §4.4)
    public static readonly int[] NhomChatCamMau = [9, 10, 11, 12];
    public static readonly int[] NhomLoaiSoi = [5, 6, 7, 8];
    public static readonly int[] NhomSoLanNhung = [14];
    public static readonly int[] NhomGioNgamVaPhoi = [13, 15];
    public static readonly int[] NhomPhoiNguyenLieu = [16, 17, 18, 19];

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

    public static double[] TrichDacTrungV2(
        IReadOnlyList<ThanhPhanDaGiai> thanhPhans,
        string cheDo,
        LoaiSoi soi,
        ChatCamMau cam,
        int gioNgam,
        int soLanNhung,
        int mucPhoiSang)
    {
        var gop = NguyenLieuTongHop.Gop(thanhPhans, cheDo);
        double rad = gop.H0 * Math.PI / 180.0;

        return
        [
            Math.Sin(rad),
            Math.Cos(rad),
            gop.S0,
            gop.L0,
            gop.DiemBenCoSo,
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
            gop.SoThanhPhan,
            gop.DoPhanTanHue,
            gop.LaTron,
            gop.LaChongLop,
        ];
    }
}
