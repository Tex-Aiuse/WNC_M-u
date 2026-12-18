using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SacThaoMoc.Core.Chat;
using SacThaoMoc.Core.Interfaces;
using SacThaoMoc.Core.Services;
using SacThaoMoc.Data;
using SacThaoMoc.Data.Repositories;
using SacThaoMoc.Web.Chat;
using SacThaoMoc.Web.Controllers.Api;
using SacThaoMoc.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = string.IsNullOrWhiteSpace(connectionString)
        ? "Host=localhost;Database=sacthaomoc_unconfigured"
        : connectionString;
    options.UseNpgsql(cs);
});

builder.Services.AddScoped<ILookupRepository, LookupRepository>();
builder.Services.AddScoped<INguyenLieuRepository, NguyenLieuRepository>();
builder.Services.AddScoped<IMauTheoSoiRepository, MauTheoSoiRepository>();
builder.Services.AddScoped<ISoTayRepository, SoTayRepository>();
builder.Services.AddScoped<IMauThuNghiemRepository, MauThuNghiemRepository>();
builder.Services.AddScoped<IMoHinhMlRepository, MoHinhMlRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<ICacheApiNgoaiRepository, CacheApiNgoaiRepository>();
builder.Services.AddScoped<IChatNhatKyRepository, ChatNhatKyRepository>();

builder.Services.AddSingleton<MlModelHolder>();
builder.Services.AddSingleton<AdminRetrainTracker>();
builder.Services.AddSingleton(_ => new WriteRateLimitStore(maxRequests: 10, window: TimeSpan.FromMinutes(1)));
builder.Services.AddSingleton<ChatMinuteLimiter>();
builder.Services.AddSingleton<KnowledgeLoader>();
builder.Services.AddHttpClient<IChatModel, GeminiChatModel>();
builder.Services.AddScoped<Retriever>();
builder.Services.AddScoped<ChatTools>();
builder.Services.AddScoped<ChatOrchestrator>();
builder.Services.AddScoped<LookupService>();
builder.Services.AddScoped<NguyenLieuService>();
builder.Services.AddScoped<MauTheoSoiService>();
builder.Services.AddScoped<SoTayService>();
builder.Services.AddScoped<MauThuNghiemService>();
builder.Services.AddScoped<MlTrainingService>();
builder.Services.AddScoped<PredictionService>();
builder.Services.AddScoped<IPredictionService>(sp => sp.GetRequiredService<PredictionService>());
builder.Services.AddScoped<SoSanhService>();
builder.Services.AddScoped<AdminAuthService>();
builder.Services.AddScoped<AdminDataService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "stm_admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    ctx.Response.ContentType = "application/problem+json";
                    return ctx.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Type = "unauthorized",
                        Title = "Chưa xác thực",
                        Status = StatusCodes.Status401Unauthorized,
                        Detail = "Vui lòng đăng nhập quản trị để truy cập tài nguyên này.",
                    });
                }
                ctx.Response.Redirect("/quan-tri");
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    ctx.Response.ContentType = "application/problem+json";
                    return ctx.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Type = "forbidden",
                        Title = "Không đủ quyền",
                        Status = StatusCodes.Status403Forbidden,
                        Detail = "Tài khoản không có quyền quản trị.",
                    });
                }
                ctx.Response.Redirect("/quan-tri");
                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("QuanTri", policy => policy.RequireRole("quan_tri"));

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "stm_csrf";
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddHttpClient<ApiNgoaiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(3);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("SacThaoMoc/1.0");
});

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kv => kv.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    kv => kv.Key.Length > 0 ? char.ToLowerInvariant(kv.Key[0]) + kv.Key[1..] : "body",
                    kv => kv.Value!.Errors.Select(e =>
                        string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Giá trị không hợp lệ" : e.ErrorMessage).ToArray());

            return ApiProblemDetails.Validation(errors);
        };
    });

builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
                Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
                (uri.Host is "localhost" or "127.0.0.1"))
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Sắc Thảo Mộc API",
        Version = "v1",
        Description = "Hợp đồng API v1 (docs/03-API-CONTRACT.md). Các endpoint đánh dấu [Stub] trả dữ liệu giả cố định chờ nhóm trang GĐ5."
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var isApi = context.Request.Path.StartsWithSegments("/api");
        if (isApi)
        {
            var isMissingDb = string.IsNullOrWhiteSpace(connectionString);
            var detail = isMissingDb
                ? "Chưa cấu hình ConnectionStrings:DefaultConnection (xem .env.example)."
                : app.Environment.IsDevelopment()
                    ? feature?.Error.Message
                    : "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Type = "server_error",
                Title = "Lỗi máy chủ",
                Status = StatusCodes.Status500InternalServerError,
                Detail = detail,
            });
            return;
        }

        context.Response.Redirect("/Home/Error");
    });
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Sắc Thảo Mộc API v1");
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("DevCors");
app.UseMiddleware<AnonIdMiddleware>();
app.UseMiddleware<WriteRateLimitMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
