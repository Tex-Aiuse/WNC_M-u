using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("quan-tri")]
public class QuanTriController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/QuanTri/Index.cshtml");
}
