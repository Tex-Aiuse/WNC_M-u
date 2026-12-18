using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/du-doan")]
[Tags("4. Dự đoán")]
public class DuDoanController(PredictionService predictionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<DuDoanResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DuDoanResponseDto>> DuDoan(
        [FromBody] DuDoanRequestDto req,
        CancellationToken ct)
    {
        var anonId = HttpContext.GetAnonId();
        var outcome = await predictionService.DuDoanChiTietAsync(req, anonId, luuLichSu: true, ct);
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return Ok(outcome.Data);
    }
}
