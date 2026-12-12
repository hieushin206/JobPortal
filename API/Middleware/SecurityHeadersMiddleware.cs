namespace API.Middleware;

/// <summary>Thêm các header bảo mật cơ bản cho mọi phản hồi.</summary>
public class SecurityHeadersMiddleware
{
    // CSP cho giao diện web: chỉ nạp tài nguyên từ chính máy chủ, không cho script nội tuyến.
    public const string FrontendCsp =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; " +
        "font-src 'self' data:; connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        var path = context.Request.Path;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "no-referrer";

        if (path.StartsWithSegments("/swagger"))
        {
            // Swagger UI cần script nội tuyến nên không áp CSP (sẽ làm ở việc 4.2)
        }
        else if (path.StartsWithSegments("/api") || path.StartsWithSegments("/health"))
        {
            headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
            if (path.StartsWithSegments("/api")) headers["Cache-Control"] = "no-store";
        }
        else
        {
            headers["Content-Security-Policy"] = FrontendCsp;
        }

        return _next(context);
    }
}