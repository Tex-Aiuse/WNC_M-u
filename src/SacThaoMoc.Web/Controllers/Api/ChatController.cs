using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SacThaoMoc.Core.Chat;
using SacThaoMoc.Core.Entities;
using SacThaoMoc.Core.Interfaces;

namespace SacThaoMoc.Web.Controllers.Api;

public sealed class ChatMinuteLimiter
{
    private readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> _buckets = new();

    public bool Allow(string key, int maxPerMinute = 10)
    {
        var now = DateTimeOffset.UtcNow;
        var q = _buckets.GetOrAdd(key, _ => new Queue<DateTimeOffset>());
        lock (q)
        {
            while (q.Count > 0 && now - q.Peek() > TimeSpan.FromMinutes(1))
                q.Dequeue();
            if (q.Count >= maxPerMinute) return false;
            q.Enqueue(now);
            return true;
        }
    }
}

[ApiController]
[Route("api/chat")]
[Tags("8. Trợ lý AI")]
public class ChatController(
    ChatOrchestrator orchestrator,
    IChatNhatKyRepository chatRepo,
    ChatMinuteLimiter minuteLimiter) : ControllerBase
{
    private const int MaxDailyPerAnon = 200;

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequestDto req, CancellationToken ct)
    {
        var anonId = LayHoacTaoAnonId();
        var wantsSse = Request.Headers.Accept.ToString().Contains("text/event-stream", StringComparison.OrdinalIgnoreCase);

        if (!minuteLimiter.Allow(anonId.ToString()))
        {
            return await TraLoiLoiAsync(wantsSse, StatusCodes.Status429TooManyRequests, "het_han_muc",
                "Bạn đang hỏi hơi nhanh (tối đa 10 tin/phút). Vui lòng đợi một chút rồi thử lại.", ct);
        }

        try
        {
            var todayCount = await chatRepo.DemHomNayAsync(anonId, DateTimeOffset.UtcNow.Date, ct);
            if (todayCount >= MaxDailyPerAnon)
            {
                return await TraLoiLoiAsync(wantsSse, StatusCodes.Status429TooManyRequests, "het_han_muc",
                    "Bạn đã đạt giới hạn 200 lượt hỏi trong ngày hôm nay. Hẹn gặp lại bạn vào ngày mai nhé!", ct);
            }
        }
        catch
        {
            // Bỏ qua nếu DB tạm không khả dụng để không chặn fallback
        }

        if (wantsSse)
        {
            Response.StatusCode = StatusCodes.Status200OK;
            Response.ContentType = "text/event-stream; charset=utf-8";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers["X-Accel-Buffering"] = "no";

            var result = await orchestrator.XuLyAsync(req, async (ev, data) =>
            {
                await Response.WriteAsync($"event: {ev}\ndata: {data}\n\n", ct);
                await Response.Body.FlushAsync(ct);
            }, ct);

            if (!result.Success)
            {
                var errData = JsonSerializer.Serialize(new { ma = result.ErrorCode ?? "loi", thongBao = result.Answer });
                await Response.WriteAsync($"event: loi\ndata: {errData}\n\n", ct);
                await Response.Body.FlushAsync(ct);
            }
            else
            {
                var doneData = JsonSerializer.Serialize(new { tokenVao = result.TokenVao, tokenRa = result.TokenRa });
                await Response.WriteAsync($"event: xong\ndata: {doneData}\n\n", ct);
                await Response.Body.FlushAsync(ct);
            }

            await LuuNhatKyAnToanAsync(anonId, req, result);
            return new EmptyResult();
        }

        var jsonResult = await orchestrator.XuLyAsync(req, null, ct);
        await LuuNhatKyAnToanAsync(anonId, req, jsonResult);
        if (!jsonResult.Success)
            return UnprocessableEntity(new { ma = jsonResult.ErrorCode, thongBao = jsonResult.Answer });

        return Ok(new
        {
            traLoi = jsonResult.Answer,
            tokenVao = jsonResult.TokenVao,
            tokenRa = jsonResult.TokenRa,
            biTuChoi = jsonResult.BiTuChoi,
        });
    }

    private async Task<IActionResult> TraLoiLoiAsync(bool wantsSse, int status, string code, string message, CancellationToken ct)
    {
        if (wantsSse)
        {
            Response.StatusCode = status;
            Response.ContentType = "text/event-stream; charset=utf-8";
            var errData = JsonSerializer.Serialize(new { ma = code, thongBao = message });
            await Response.WriteAsync($"event: loi\ndata: {errData}\n\n", ct);
            await Response.Body.FlushAsync(ct);
            return new EmptyResult();
        }
        return StatusCode(status, new { ma = code, thongBao = message });
    }

    private async Task LuuNhatKyAnToanAsync(Guid anonId, ChatRequestDto req, ChatTurnResult res)
    {
        try
        {
            await chatRepo.LuuAsync(new ChatNhatKy
            {
                AnonId = anonId,
                TrangNguon = req.NguCanh?.Trang,
                CauHoi = req.TinNhan.Length > 500 ? req.TinNhan[..500] : req.TinNhan,
                TraLoi = res.Answer,
                SoTokenVao = res.TokenVao,
                SoTokenRa = res.TokenRa,
                BiTuChoi = res.BiTuChoi,
            }, CancellationToken.None);
        }
        catch
        {
            // Không để lỗi log làm ảnh hưởng trải nghiệm người dùng
        }
    }

    private Guid LayHoacTaoAnonId()
    {
        if (Request.Cookies.TryGetValue("stm_anon", out var raw) && Guid.TryParse(raw, out var g))
            return g;
        var created = Guid.NewGuid();
        Response.Cookies.Append("stm_anon", created.ToString(), new CookieOptions
        {
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromDays(180),
        });
        return created;
    }
}
