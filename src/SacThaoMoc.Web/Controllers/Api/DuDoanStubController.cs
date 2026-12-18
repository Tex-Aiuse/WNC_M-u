using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

// TODO(M3): Thay StubPredictionService bằng PredictionService ML thật (T-524)
public class StubPredictionService : IPredictionService
{
    public Task<DuDoanResponseDto> DuDoanAsync(DuDoanRequestDto request, CancellationToken ct = default)
        => Task.FromResult(DuDoanStubController.TaoKetQuaGia(request.LoaiSoi, request.MucPhoiSang));
}

// TODO(M3): Thay stub bằng PredictionService + K-NN + Logistic Softmax thật (T-524)
[ApiController]
[Route("api/du-doan")]
[Tags("4. Dự đoán [Stub]")]
public class DuDoanStubController : ControllerBase
{
    private static readonly HashSet<string> SoiHopLe = ["lua", "lanh", "cotton", "gai"];
    private static readonly HashSet<string> CamMauHopLe = ["phen-chua", "nuoc-tro", "bun-sat", "khong"];

    [HttpPost]
    [ProducesResponseType<DuDoanResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<DuDoanResponseDto> DuDoan([FromBody] DuDoanRequestDto req)
    {
        var errors = new Dictionary<string, string[]>();
        if (!SoiHopLe.Contains(req.LoaiSoi))
            errors["loaiSoi"] = ["Loại sợi phải là lua, lanh, cotton hoặc gai"];
        if (!CamMauHopLe.Contains(req.ChatCamMau))
            errors["chatCamMau"] = ["Chất cầm màu phải là phen-chua, nuoc-tro, bun-sat hoặc khong"];
        if (errors.Count > 0) return ApiProblemDetails.Validation(errors);

        return Ok(TaoKetQuaGia(req.LoaiSoi, req.MucPhoiSang));
    }

    internal static DuDoanResponseDto TaoKetQuaGia(string loaiSoi, int mucPhoiSang)
    {
        var (hex, hexPhai, tenSac, diem, doRu, doBong) = loaiSoi switch
        {
            "lua" => ("#2A4F8A", "#5B7BA8", "Xanh chàm sâu", 82, "Rủ mềm", "Óng nhẹ"),
            "lanh" => ("#3E6294", "#708EB4", "Xanh lam mộc", 75, "Đứng dáng dịu", "Lì nhẹ"),
            "gai" => ("#2F4C7A", "#60789E", "Xanh chàm trầm", 79, "Đanh chắc", "Mộc lì"),
            _ => ("#486E9E", "#7B98BD", "Xanh lam dịu", 72, "Cân bằng", "Lì mịn"),
        };

        var tiLeGiu = Math.Clamp((int)Math.Round(diem * (1 - 0.08 * (mucPhoiSang - 1))), 5, 98);
        var mucBen = diem >= 70 ? "cao" : diem >= 40 ? "vua" : "nhay_cam";

        var xacSuat = new Dictionary<string, double>
        {
            ["cao"] = 0.78,
            ["vua"] = 0.19,
            ["nhay_cam"] = 0.03,
        };

        var anhHuong = new List<AnhHuongItemDto>
        {
            new("Chất cầm màu", 34, "Chất cầm màu tạo cầu nối giúp sắc tố bám bền hơn vào sợi."),
            new("Loại sợi", 27, "Cấu trúc sợi ảnh hưởng trực tiếp tới độ sâu màu và độ bóng."),
            new("Số lần nhúng", 22, "Tăng số lần nhúng làm màu trầm hơn và đều hơn."),
            new("Giờ ngâm & ánh nắng", 17, "Thời gian ngâm giúp thấm lõi sợi; phơi nắng gắt làm giảm độ giữ màu."),
        };

        return new DuDoanResponseDto(
            Id: Guid.NewGuid(),
            MoHinh: "stub-v0",
            MaHex: hex,
            MaHexPhaiMau: hexPhai,
            TenSacDo: tenSac,
            MoTaThiGiac: "Kết quả mô phỏng cố định (stub GĐ2) chờ mô hình ML ở GĐ5.",
            DiemBen: diem,
            MucBen: mucBen,
            XacSuatBen: xacSuat,
            TiLeGiuMauPhanTram: tiLeGiu,
            LoiKhuyenChamSoc: "Giặt tay nước mát bằng xà phòng trung tính, phơi nơi thoáng râm.",
            AnhHuong: anhHuong,
            VatLySoi: new VatLySoiDto(doRu, doBong));
    }
}
