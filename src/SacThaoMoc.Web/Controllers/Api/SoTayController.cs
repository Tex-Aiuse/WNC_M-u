using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/so-tay")]
[Tags("6. Sổ tay & Mẫu thử nghiệm")]
public class SoTayController(SoTayService soTayService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SoTayItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SoTayItemDto>>> LayDanhSach(
        [FromQuery] string? nhomMau,
        CancellationToken ct)
    {
        var anonId = HttpContext.GetAnonId();
        return Ok(await soTayService.LayDanhSachAsync(anonId, nhomMau, ct));
    }

    [HttpPost]
    [ProducesResponseType<SoTayItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<SoTayItemDto>> LuuCongThuc(
        [FromBody] SoTayCreateDto req,
        CancellationToken ct)
    {
        var anonId = HttpContext.GetAnonId();
        var outcome = await soTayService.ThemAsync(anonId, req, ct);
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return StatusCode(StatusCodes.Status201Created, outcome.Data);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> XoaCongThuc(Guid id, CancellationToken ct)
    {
        var anonId = HttpContext.GetAnonId();
        var deleted = await soTayService.XoaAsync(id, anonId, ct);
        if (!deleted)
            return ApiProblemDetails.NotFound("Không tìm thấy công thức trong sổ tay của bạn.");

        return NoContent();
    }
}
