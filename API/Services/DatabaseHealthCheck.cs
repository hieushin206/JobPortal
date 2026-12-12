using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API.Services;

/// <summary>Kiểm tra kết nối được tới SQL Server bằng câu lệnh SELECT 1.</summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly string _connectionString;

    public DatabaseHealthCheck(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
            return HealthCheckResult.Unhealthy("Chưa cấu hình chuỗi kết nối.");

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand("SELECT 1", conn);
            await cmd.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy("SQL Server hoạt động bình thường.");
        }
        catch (Exception ex)
        {
            // Chi tiết lỗi chỉ vào log, không đưa ra phản hồi cho người ngoài
            return HealthCheckResult.Unhealthy("Không kết nối được SQL Server.", ex);
        }
    }
}