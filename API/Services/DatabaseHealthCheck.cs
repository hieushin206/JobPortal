using BLL;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API.Services;

/// <summary>Kiểm tra kết nối được SQL Server thông qua tầng BLL và DAL.</summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly IPingBusiness _ping;

    public DatabaseHealthCheck(IPingBusiness ping)
    {
        _ping = ping;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await _ping.PingAsync();
            return HealthCheckResult.Healthy("SQL Server hoạt động bình thường.");
        }
        catch (Exception ex)
        {
            // Chi tiết lỗi chỉ vào log, không đưa ra phản hồi
            return HealthCheckResult.Unhealthy("Không kết nối được SQL Server.", ex);
        }
    }
}