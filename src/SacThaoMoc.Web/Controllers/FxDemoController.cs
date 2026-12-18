using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("fx-demo")]
public class FxDemoController(IWebHostEnvironment env) : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        if (!env.IsDevelopment())
        {
            return NotFound();
        }

        return View("~/Views/FxDemo/Index.cshtml");
    }
}
