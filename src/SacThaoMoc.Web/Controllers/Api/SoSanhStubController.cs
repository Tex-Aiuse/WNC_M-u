using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

// TODO(M4): Thay stub bằng SoSanhService gọi PredictionService thật (T-531)
[ApiController]
[Route("api/so-sanh")]
[Tags("5. So sánh [Stub]")]
public class SoSanhStubController(IPredictionService predictionService) : ControllerBase
{
    private static readonly HashSet<string> SoiHopLe = ["lua", "lanh", "cotton", "gai"];

    [HttpPost]
    [ProducesResponseType<SoSanhResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SoSanhResponseDto>> SoSanh([FromBody] SoSanhRequestDto req, CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        if (!SoiHopLe.Contains(req.SoiA))
            errors["soiA"] = ["Loại sợi A phải là lua, lanh, cotton hoặc gai"];
        if (!SoiHopLe.Contains(req.SoiB))
            errors["soiB"] = ["Loại sợi B phải là lua, lanh, cotton hoặc gai"];
        if (string.Equals(req.SoiA, req.SoiB, StringComparison.OrdinalIgnoreCase))
            errors["soiB"] = ["Hai loại sợi so sánh phải khác nhau"];
        if (errors.Count > 0) return ApiProblemDetails.Validation(errors);

        var a = await predictionService.DuDoanAsync(new DuDoanRequestDto
        {
            NguyenLieu = req.NguyenLieu,
            LoaiSoi = req.SoiA,
            ChatCamMau = req.ChatCamMau,
            GioNgam = req.GioNgam,
            SoLanNhung = req.SoLanNhung,
            MucPhoiSang = req.MucPhoiSang,
        }, ct);

        var b = await predictionService.DuDoanAsync(new DuDoanRequestDto
        {
            NguyenLieu = req.NguyenLieu,
            LoaiSoi = req.SoiB,
            ChatCamMau = req.ChatCamMau,
            GioNgam = req.GioNgam,
            SoLanNhung = req.SoLanNhung,
            MucPhoiSang = req.MucPhoiSang,
        }, ct);

        var chenhBen = Math.Abs(a.DiemBen - b.DiemBen);
        var chenhPhai = Math.Abs(a.TiLeGiuMauPhanTram - b.TiLeGiuMauPhanTram);

        return Ok(new SoSanhResponseDto(
            A: a,
            B: b,
            ChenhLech: new ChenhLechDto(
                DeltaE: 9.4,
                DiemBen: chenhBen,
                DoPhai: chenhPhai,
                NhanDinh: $"[Stub] {req.SoiA} và {req.SoiB} chênh nhau khoảng {chenhBen} điểm bền màu.")));
    }
}
