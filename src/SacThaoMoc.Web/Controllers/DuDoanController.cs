using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("du-doan-len-mau")]
public class DuDoanController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/DuDoan/Index.cshtml");
}
