using BLL;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace API;

/// <summary>Dịch vụ nền: cứ mỗi vài giây gửi email cho các thông báo mới. Tắt hẳn khi Smtp:Host để trống.</summary>
public class EmailWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly CauHinhEmail _cauHinh;
    private readonly ILogger<EmailWorker> _log;

    public EmailWorker(IServiceScopeFactory scopeFactory, IConfiguration config, CauHinhEmail cauHinh, ILogger<EmailWorker> log)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _cauHinh = cauHinh;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_cauHinh.Bat)
        {
            _log.LogInformation("Gửi email thông báo đang tắt (Smtp:Host để trống).");
            return;
        }

        var chuKy = Math.Max(1, _config.GetValue("Email:ChuKyGiay", 5));
        var toiDa = Math.Clamp(_config.GetValue("Email:ToiDaMoiDot", 20), 1, 200);
        _log.LogInformation("Gửi email thông báo qua {Host}:{Port}, mỗi {ChuKy} giây một đợt tối đa {ToiDa} thư.",
            _cauHinh.Host, _cauHinh.Port, chuKy, toiDa);

        using var dongHo = new PeriodicTimer(TimeSpan.FromSeconds(chuKy));
        try
        {
            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var kq = await scope.ServiceProvider.GetRequiredService<IThongBaoEmailBusiness>()
                        .GuiDotAsync(toiDa, stoppingToken);
                    if (kq.da_gui + kq.that_bai > 0)
                        _log.LogInformation("Đợt gửi email: {DaGui} thành công, {ThatBai} thất bại.", kq.da_gui, kq.that_bai);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _log.LogError(ex, "Lỗi không mong đợi khi gửi đợt email.");
                }
            }
            while (await dongHo.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // API đang tắt: thoát êm
        }
    }
}