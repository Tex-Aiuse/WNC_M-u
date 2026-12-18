using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/nguyen-lieu")]
[Tags("2. Nguyên liệu")]
public class NguyenLieuController(
    NguyenLieuService service,
    MauTheoSoiService mauTheoSoiService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResultDto<NguyenLieuItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagedResultDto<NguyenLieuItemDto>>> DanhSach(
        [FromQuery] string? nhomMau,
        [FromQuery] int? mua,
        [FromQuery] string? q,
        [FromQuery] string? sapXep,
        [FromQuery] int trang = 1,
        [FromQuery] int kichThuoc = 12,
        CancellationToken ct = default)
    {
        if (mua is not null && mua is < 1 or > 12)
        {
            return ApiProblemDetails.Validation("mua", "Tháng thu hái phải từ 1 đến 12");
        }

        if (trang < 1)
        {
            return ApiProblemDetails.Validation("trang", "Số trang phải >= 1");
        }

        if (kichThuoc is < 1 or > 50)
        {
            return ApiProblemDetails.Validation("kichThuoc", "Kích thước trang phải từ 1 đến 50");
        }

        var query = new NguyenLieuQueryDto(nhomMau, mua, q, sapXep, trang, kichThuoc);
        return Ok(await service.TimKiemAsync(query, ct));
    }

    [HttpGet("{slug}")]
    [ProducesResponseType<NguyenLieuChiTietDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NguyenLieuChiTietDto>> ChiTiet(string slug, CancellationToken ct)
    {
        var item = await service.LayChiTietTheoSlugAsync(slug, ct);
        if (item is null)
        {
            return ApiProblemDetails.NotFound($"Không tìm thấy nguyên liệu '{slug}'.");
        }

        return Ok(item);
    }

    [HttpGet("{slug}/mau-theo-soi")]
    [ProducesResponseType<MauTheoSoiResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MauTheoSoiResponseDto>> MauTheoSoi(string slug, CancellationToken ct)
    {
        var data = await mauTheoSoiService.LayMaTranAsync(slug, ct);
        if (data is null)
        {
            return ApiProblemDetails.NotFound($"Không tìm thấy nguyên liệu '{slug}'.");
        }

        return Ok(data);
    }
}
