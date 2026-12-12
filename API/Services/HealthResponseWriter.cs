using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API.Services;

/// <summary>Trả kết quả health check dạng JSON gọn, không lộ chi tiết lỗi.</summary>
public static class HealthResponseWriter
{
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description
            })
        };
        return context.Response.WriteAsJsonAsync(result);
    }
}