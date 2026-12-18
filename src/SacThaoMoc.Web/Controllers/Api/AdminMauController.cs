using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/admin/mau-thu-nghiem")]
[Authorize(Policy = "QuanTri")]
[Tags("7. Quản trị")]
public class AdminMauController(AdminDataService dataService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MauThuNghiemResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MauThuNghiemResponseDto>>> HangDoiDuyet(
        [FromQuery] string? trangThai = "cho_duyet",
        CancellationToken ct = default)
        => Ok(await dataService.LayMauTheoTrangThaiAsync(trangThai ?? "cho_duyet", ct));

    [HttpPatch("{id:guid}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DuyetMau(
        Guid id,
        [FromBody] AdminMauDuyetDto req,
        CancellationToken ct)
    {
        var (notFound, outcome) = await dataService.DuyetMauAsync(id, req.TrangThai, ct);
        if (notFound)
            return ApiProblemDetails.NotFound("Không tìm thấy mẫu thử nghiệm.");
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return Ok(outcome.Data);
    }
}
