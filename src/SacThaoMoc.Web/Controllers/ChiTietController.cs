using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("chi-tiet")]
public class ChiTietController(INguyenLieuRepository nguyenLieuRepository) : Controller
{
    [HttpGet("{slug}")]
    public async Task<IActionResult> Index(string slug, CancellationToken ct)
    {
        ViewData["Slug"] = slug;
        if (string.IsNullOrWhiteSpace(slug) ||
            await nguyenLieuRepository.LayTheoSlugAsync(slug, ct) is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return View("~/Views/ChiTiet/Index.cshtml");
    }
}
