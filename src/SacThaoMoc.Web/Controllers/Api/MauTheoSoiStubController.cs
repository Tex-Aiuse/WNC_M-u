using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;

namespace SacThaoMoc.Web.Controllers.Api;

// TODO(M2): Thay stub bằng truy vấn gom nhóm mau_thu_nghiem thật (T-511)
[ApiController]
[Route("api/nguyen-lieu")]
[Tags("2. Nguyên liệu")]
public class MauTheoSoiStubController : ControllerBase
{
    [HttpGet("{slug}/mau-theo-soi")]
    [ProducesResponseType<MauTheoSoiResponseDto>(StatusCodes.Status200OK)]
    public ActionResult<MauTheoSoiResponseDto> LayMauTheoSoi(string slug)
    {
        var maTran = new List<MauTheoSoiItemDto>
        {
            new("lua", "phen-chua", "#2A4F8A", "Xanh chàm sâu", 84, "cao", 9, 2),
            new("lua", "nuoc-tro", "#213E6E", "Xanh đêm trầm", 88, "cao", 7, 1),
            new("lanh", "phen-chua", "#3B6299", "Xanh lam dịu", 78, "cao", 6, 0),
            new("lanh", "bun-sat", "#2C3E52", "Xanh khói sắt", 90, "cao", 5, 1),
            new("cotton", "khong", "#6B86AA", "Xanh da trời nhạt", 58, "vua", 4, 0),
            new("gai", "nuoc-tro", "#22426A", "Xanh chàm mộc", 85, "cao", 5, 1),
        };

        return Ok(new MauTheoSoiResponseDto(slug, maTran));
    }
}
