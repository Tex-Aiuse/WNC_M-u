using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/ngoai")]
[Tags("3. API ngoài")]
public partial class NgoaiController(ApiNgoaiService apiNgoaiService) : ControllerBase
{
    [GeneratedRegex("^[0-9A-Fa-f]{6}$")]
    private static partial Regex HexRegex();

    [HttpGet("mau/{hex}")]
    [ProducesResponseType<MauNgoaiDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<MauNgoaiDto>> LayMau(string hex, CancellationToken ct)
    {
        var clean = hex.Trim().TrimStart('#');
        if (!HexRegex().IsMatch(clean))
        {
            return ApiProblemDetails.Validation("hex", "Mã HEX phải gồm đúng 6 ký tự thập lục phân (không có #)");
        }

        return Ok(await apiNgoaiService.LayThongTinMauAsync(clean, ct));
    }

    [HttpGet("thuc-vat/{taxonId:int}")]
    [ProducesResponseType<ThucVatNgoaiDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ThucVatNgoaiDto>> LayThucVat(int taxonId, CancellationToken ct)
    {
        if (taxonId <= 0)
        {
            return ApiProblemDetails.Validation("taxonId", "Mã taxonId phải là số nguyên dương");
        }

        return Ok(await apiNgoaiService.LayThongTinThucVatAsync(taxonId, ct));
    }
}
