using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("so-tay-nhuom")]
public class SoTayController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/SoTay/Index.cshtml");
}
