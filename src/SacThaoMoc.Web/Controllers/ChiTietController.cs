using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("chi-tiet")]
public class ChiTietController : Controller
{
    [HttpGet("{slug}")]
    public IActionResult Index(string slug)
    {
        ViewData["Slug"] = slug;
        return View("~/Views/ChiTiet/Index.cshtml");
    }
}
