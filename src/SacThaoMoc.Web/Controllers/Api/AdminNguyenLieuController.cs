using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/admin/nguyen-lieu")]
[Authorize(Policy = "QuanTri")]
[Tags("7. Quản trị")]
public class AdminNguyenLieuController(AdminDataService dataService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AdminNguyenLieuRowDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AdminNguyenLieuRowDto>>> DanhSach(CancellationToken ct)
        => Ok(await dataService.LayDanhSachNguyenLieuAsync(ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ProducesResponseType<AdminNguyenLieuRowDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AdminNguyenLieuRowDto>> Them(
        [FromBody] AdminNguyenLieuUpsertDto req,
        CancellationToken ct)
    {
        var outcome = await dataService.ThemNguyenLieuAsync(req, ct);
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return StatusCode(StatusCodes.Status201Created, outcome.Data);
    }

    [HttpPut("{id:guid}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType<AdminNguyenLieuRowDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AdminNguyenLieuRowDto>> Sua(
        Guid id,
        [FromBody] AdminNguyenLieuUpsertDto req,
        CancellationToken ct)
    {
        var (notFound, outcome) = await dataService.SuaNguyenLieuAsync(id, req, ct);
        if (notFound)
            return ApiProblemDetails.NotFound("Không tìm thấy nguyên liệu.");
        if (!outcome.IsValid)
            return ApiProblemDetails.Validation(outcome.Errors);

        return Ok(outcome.Data);
    }

    [HttpDelete("{id:guid}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xoa(Guid id, CancellationToken ct)
    {
        if (!await dataService.XoaMemNguyenLieuAsync(id, ct))
            return ApiProblemDetails.NotFound("Không tìm thấy nguyên liệu.");

        return NoContent();
    }
}
