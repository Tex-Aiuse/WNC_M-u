using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Dtos;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Web.Middleware;

namespace SacThaoMoc.Web.Controllers.Api;

[ApiController]
[Route("api/admin")]
[Tags("7. Quản trị")]
public class AdminAuthController(
    AdminAuthService authService,
    IAntiforgery antiforgery,
    IConfiguration configuration,
    IWebHostEnvironment env) : ControllerBase
{
    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult LayCsrfToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [HttpPost("dang-nhap")]
    [AllowAnonymous]
    [ProducesResponseType<AdminThongTinDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AdminThongTinDto>> DangNhap(
        [FromBody] AdminDangNhapDto req,
        CancellationToken ct)
    {
        // Đảm bảo có tài khoản admin khởi tạo khi bảng quan_tri_vien còn trống
        var seedEmail = configuration["AdminSeed:Email"] ?? (env.IsDevelopment() ? "admin@sacthaomoc.local" : null);
        var seedPass = configuration["AdminSeed:MatKhau"] ?? (env.IsDevelopment() ? "Admin@123456" : null);
        var seedName = configuration["AdminSeed:HoTen"] ?? "Quản trị viên";
        if (!string.IsNullOrWhiteSpace(seedEmail) && !string.IsNullOrWhiteSpace(seedPass))
        {
            await authService.BaoDamAdminMacDinhAsync(seedEmail, seedPass, seedName, ct);
        }

        var outcome = await authService.DangNhapAsync(req.Email, req.MatKhau, DateTimeOffset.UtcNow, ct);
        if (!outcome.Success || outcome.Admin is null)
        {
            return ApiProblemDetails.Unauthorized(outcome.ErrorMessage);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, outcome.Admin.Id.ToString()),
            new(ClaimTypes.Email, outcome.Admin.Email),
            new(ClaimTypes.Name, outcome.Admin.HoTen),
            new(ClaimTypes.Role, outcome.Admin.VaiTro),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8),
            });

        return Ok(outcome.Admin);
    }

    [HttpPost("dang-xuat")]
    [Authorize(Policy = "QuanTri")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("toi")]
    [Authorize(Policy = "QuanTri")]
    [ProducesResponseType<AdminThongTinDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<AdminThongTinDto> Toi()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var hoTen = User.FindFirstValue(ClaimTypes.Name) ?? "Quản trị viên";
        var vaiTro = User.FindFirstValue(ClaimTypes.Role) ?? "quan_tri";
        Guid.TryParse(idStr, out var id);

        return Ok(new AdminThongTinDto(id, email, hoTen, vaiTro));
    }
}
