using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/mau-thu-nghiem")]
[Tags("6. Sổ tay & Mẫu thử nghiệm")]
public class MauThuNghiemController(MauThuNghiemService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<MauThuNghiemResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<MauThuNghiemResponseDto>> ThemMau(
        [FromBody] MauThuNghiemCreateDto req,
        CancellationToken ct)
    {
        var anonId = HttpContext.GetAnonId();
        var outcome = await service.ThemAsync(anonId, req, ct);
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return StatusCode(StatusCodes.Status201Created, outcome.Data);
    }
}
