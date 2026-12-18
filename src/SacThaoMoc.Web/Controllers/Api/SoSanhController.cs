using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/so-sanh")]
[Tags("5. So sánh")]
public class SoSanhController(SoSanhService soSanhService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<SoSanhResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SoSanhResponseDto>> SoSanh(
        [FromBody] SoSanhRequestDto req,
        CancellationToken ct)
    {
        var result = await soSanhService.SoSanhAsync(req, ct);
        if (!result.IsValid)
            return ApiProblemDetails.Validation(result.Errors);

        return Ok(result.Response);
    }
}
