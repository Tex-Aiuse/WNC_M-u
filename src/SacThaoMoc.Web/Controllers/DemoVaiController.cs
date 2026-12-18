using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("demo-vai")]
public class DemoVaiController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/DemoVai/Index.cshtml");
}
