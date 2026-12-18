using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Middleware;

public sealed class WriteRateLimitStore(int maxRequests = 10, TimeSpan? window = null)
{
    private readonly TimeSpan _window = window ?? TimeSpan.FromMinutes(1);
    private readonly ConcurrentDictionary<Guid, Queue<DateTimeOffset>> _buckets = new();

    public bool TryAcquire(Guid anonId, DateTimeOffset now, out int retryAfterSeconds)
    {
        var queue = _buckets.GetOrAdd(anonId, _ => new Queue<DateTimeOffset>());
        lock (queue)
        {
            while (queue.Count > 0 && now - queue.Peek() >= _window)
            {
                queue.Dequeue();
            }

            if (queue.Count >= maxRequests)
            {
                var remaining = _window - (now - queue.Peek());
                retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(remaining.TotalSeconds));
                return false;
            }

            queue.Enqueue(now);
            retryAfterSeconds = 0;
            return true;
        }
    }
}

public class WriteRateLimitMiddleware(RequestDelegate next, WriteRateLimitStore store)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var isWriteMethod =
            HttpMethods.IsPost(context.Request.Method) ||
            HttpMethods.IsPut(context.Request.Method) ||
            HttpMethods.IsPatch(context.Request.Method) ||
            HttpMethods.IsDelete(context.Request.Method);

        var isProtectedPath =
            context.Request.Path.StartsWithSegments("/api/so-tay") ||
            context.Request.Path.StartsWithSegments("/api/mau-thu-nghiem");

        if (isWriteMethod && isProtectedPath)
        {
            var anonId = context.GetAnonId();
            if (anonId != Guid.Empty && !store.TryAcquire(anonId, DateTimeOffset.UtcNow, out var retryAfter))
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers.RetryAfter = retryAfter.ToString();
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Type = "rate_limited",
                    Title = "Quá nhiều yêu cầu",
                    Status = StatusCodes.Status429TooManyRequests,
                    Detail = $"Bạn đã vượt giới hạn 10 thao tác ghi mỗi phút. Vui lòng thử lại sau {retryAfter} giây.",
                });
                return;
            }
        }

        await next(context);
    }
}
