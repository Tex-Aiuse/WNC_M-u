using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("so-sanh")]
public class SoSanhController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/SoSanh/Index.cshtml");
}
