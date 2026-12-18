using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Entities;

namespace SacThaoMoc.Core.Ml;

public static class LoiKhuyen
{
    public static int TinhTiLeGiuMau(int diemBen, int mucPhoiSang)
        => (int)Math.Clamp(
            Math.Round(diemBen * (1.0 - 0.08 * (mucPhoiSang - 1))),
            5, 98);

    public static string LayLoiKhuyenChamSoc(string mucBen, string loaiSoi)
    {
        string soiNote = loaiSoi switch
        {
            "lua" => "Giặt tay nhẹ nhàng bằng nước mát, không vắt xoắn và phơi phẳng trong bóng râm để giữ độ óng tơ tằm.",
            "lanh" => "Giặt riêng lần đầu với nước mát, phơi nơi thoáng gió và là/ủi khi vải còn hơi ẩm.",
            "gai" => "Có thể giặt tay hoặc máy chế độ nhẹ, tránh chất tẩy mạnh làm xơ thớ sợi gai.",
            _ => "Giặt nước lạnh với xà phòng trung tính, phơi râm tránh nắng gắt giữa trưa.",
        };

        return mucBen switch
        {
            "cao" => $"Độ bền màu cao. {soiNote}",
            "vua" => $"Độ bền màu trung bình. Hạn chế ngâm lâu trong xà phòng kiềm. {soiNote}",
            _ => $"Màu nhạy cảm với ánh nắng và giặt tẩy. Chỉ giặt nhanh bằng nước lạnh, phơi hoàn toàn trong bóng râm. {soiNote}",
        };
    }

    public static VatLySoiDto LayVatLySoi(LoaiSoi soi)
    {
        string doRu = soi.DoCung switch
        {
            <= 0.30m => "Rủ mềm",
            <= 0.50m => "Cân bằng",
            <= 0.65m => "Đứng dáng dịu",
            _ => "Đanh chắc",
        };

        string doBong = soi.DoBong switch
        {
            >= 0.50m => "Óng nhẹ",
            >= 0.20m => "Lì nhẹ",
            _ => "Mộc lì",
        };

        return new VatLySoiDto(doRu, doBong);
    }

    public static string TaoMoTaThiGiac(string tenSacDo, LoaiSoi soi, ChatCamMau cam)
        => $"{tenSacDo} trên nền {soi.Ten.ToLowerInvariant()} ({cam.Ten.ToLowerInvariant()}).";
}
