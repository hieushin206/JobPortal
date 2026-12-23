namespace API.Middleware;   

/// <summary>Gắn các header bảo mật cho mọi phản hồi.</summary>
public class SecurityHeadersMiddleware
{
    // API chỉ trả JSON nên không cho tải bất kỳ tài nguyên nào
    private const string CspApi = "default-src 'none'; frame-ancestors 'none'";

    // Giao diện web (làm ở Sprint 7): chỉ cho tải tài nguyên cùng địa chỉ
    private const string CspGiaoDien =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; " +
        "img-src 'self' data:; font-src 'self' data:; connect-src 'self'; " +
        "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        // OnStarting chạy ngay trước khi gửi phản hồi, nên header có mặt cả khi
        // phản hồi do middleware khác tạo (lỗi 401, 403, 429...)
        context.Response.OnStarting(() =>
        {
            var h = context.Response.Headers;
            var path = context.Request.Path;

            h["X-Content-Type-Options"] = "nosniff";
            h["X-Frame-Options"] = "DENY";
            h["Referrer-Policy"] = "no-referrer";
            h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";

            if (path.StartsWithSegments("/swagger"))
            {
                // Swagger UI cần chạy script nội bộ nên không áp CSP chặt
            }
            else if (path.StartsWithSegments("/api"))
            {
                h["Content-Security-Policy"] = CspApi;
                h["Cache-Control"] = "no-store";
            }
            else if (path.StartsWithSegments("/health"))
            {
                h["Content-Security-Policy"] = CspApi;
            }
            else
            {
                h["Content-Security-Policy"] = CspGiaoDien;
            }

            return Task.CompletedTask;
        });

        return _next(context);
    }
}