using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api")]
[Tags("1. Tra cứu")]
public class LookupController(LookupService lookupService) : ControllerBase
{
    [HttpGet("nhom-mau")]
    [ProducesResponseType<IReadOnlyList<NhomMauDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NhomMauDto>>> LayNhomMau(CancellationToken ct)
        => Ok(await lookupService.LayNhomMauAsync(ct));

    [HttpGet("loai-soi")]
    [ProducesResponseType<IReadOnlyList<LoaiSoiDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoaiSoiDto>>> LayLoaiSoi(CancellationToken ct)
        => Ok(await lookupService.LayLoaiSoiAsync(ct));

    [HttpGet("chat-cam-mau")]
    [ProducesResponseType<IReadOnlyList<ChatCamMauDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ChatCamMauDto>>> LayChatCamMau(CancellationToken ct)
        => Ok(await lookupService.LayChatCamMauAsync(ct));
}
