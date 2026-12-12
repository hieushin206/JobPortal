using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

/// <summary>Kiểm tra ứng dụng đang chạy qua đủ ba tầng.</summary>
[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    private readonly IPingBusiness _ping;
    private readonly ILogger<PingController> _logger;

    public PingController(IPingBusiness ping, ILogger<PingController> logger)
    {
        _ping = ping;
        _logger = logger;
    }

    /// <summary>Trả về thời gian máy chủ và danh sách các tầng mà yêu cầu đã đi qua.</summary>
    /// <response code="200">Ứng dụng đang chạy bình thường.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PingResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        var result = _ping.Ping();
        result.Layers.Add("API");

        // Structured logging: {TenThamSo} là chỗ trống có tên, KHÔNG dùng $"..."
        _logger.LogInformation("Ping lúc {ServerTimeUtc}, đi qua {LayerCount} tầng",
            result.ServerTimeUtc, result.Layers.Count);
        _logger.LogInformation("Chi tiết kết quả {@Ping}", result);

        return Ok(result);
    }
}