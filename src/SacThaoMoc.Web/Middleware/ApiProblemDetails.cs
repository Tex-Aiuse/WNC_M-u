using Microsoft.AspNetCore.Mvc;

namespace SacThaoMoc.Web.Middleware;

public static class ApiProblemDetails
{
    public static ObjectResult Validation(string field, string message)
        => Validation(new Dictionary<string, string[]> { [field] = [message] });

    public static ObjectResult Validation(IDictionary<string, string[]> errors)
    {
        var problem = new
        {
            type = "validation",
            title = "Dữ liệu không hợp lệ",
            status = StatusCodes.Status422UnprocessableEntity,
            errors,
        };

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity,
            ContentTypes = { "application/problem+json" },
        };
    }

    public static ObjectResult NotFound(string detail)
    {
        var problem = new ProblemDetails
        {
            Type = "not_found",
            Title = "Không tìm thấy tài nguyên",
            Status = StatusCodes.Status404NotFound,
            Detail = detail,
        };

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status404NotFound,
            ContentTypes = { "application/problem+json" },
        };
    }

    public static ObjectResult Unauthorized(string detail)
    {
        var problem = new ProblemDetails
        {
            Type = "unauthorized",
            Title = "Chưa xác thực",
            Status = StatusCodes.Status401Unauthorized,
            Detail = detail,
        };

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status401Unauthorized,
            ContentTypes = { "application/problem+json" },
        };
    }
}
