namespace SacThaoMoc.Web.Middleware;

public class AnonIdMiddleware(RequestDelegate next)
{
    public const string CookieName = "stm_anon";
    public const string ItemKey = "stm_anon";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue(CookieName, out var raw) ||
            !Guid.TryParse(raw, out var anonId))
        {
            anonId = Guid.NewGuid();
            context.Response.Cookies.Append(CookieName, anonId.ToString("D"), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsHttps,
                Expires = DateTimeOffset.UtcNow.AddYears(1),
            });
        }

        context.Items[ItemKey] = anonId;
        await next(context);
    }
}

public static class HttpContextAnonExtensions
{
    public static Guid GetAnonId(this HttpContext context)
    {
        if (context.Items.TryGetValue(AnonIdMiddleware.ItemKey, out var value) && value is Guid id)
        {
            return id;
        }

        return Guid.Empty;
    }
}
