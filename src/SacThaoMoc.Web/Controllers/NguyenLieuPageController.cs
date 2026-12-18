using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("nguyen-lieu-nhuom")]
public class NguyenLieuPageController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/NguyenLieu/Index.cshtml");
}
