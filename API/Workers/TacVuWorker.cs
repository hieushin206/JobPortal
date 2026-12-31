using BLL;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace API;

/// <summary>Dịch vụ nền: lấy lần lượt từng tác vụ trong hàng đợi và tạo tệp. Mỗi tác vụ chạy trong một scope DI riêng.</summary>
public class TacVuWorker : BackgroundService
{
    private readonly ITacVuBusiness _tacVu;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TacVuWorker> _log;

    public TacVuWorker(ITacVuBusiness tacVu, IServiceScopeFactory scopeFactory, ILogger<TacVuWorker> log)
    {
        _tacVu = tacVu;
        _scopeFactory = scopeFactory;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _log.LogInformation("Dịch vụ xử lý tác vụ nền đã khởi động.");
        try
        {
            await foreach (var ma in _tacVu.Doc.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    await _tacVu.XuLyAsync(
                        ma,
                        scope.ServiceProvider.GetRequiredService<IXuatNhapBusiness>(),
                        scope.ServiceProvider.GetRequiredService<IPdfBusiness>());
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _log.LogError(ex, "Lỗi không mong đợi khi xử lý tác vụ {Ma}.", ma);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // API đang tắt: thoát êm
        }
    }
}