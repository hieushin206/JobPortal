using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;


namespace API.Controllers;

/// <summary>Kiểm tra ứng dụng đang chạy qua đủ ba tầng và kết nối được SQL Server.</summary>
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

    /// <summary>Trả về thời gian máy chủ, các tầng đã đi qua và thông tin database.</summary>
    /// <response code="200">Ứng dụng và cơ sở dữ liệu đang hoạt động.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PingResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await _ping.PingAsync();
        result.Layers.Add("API");

        _logger.LogInformation("Ping lúc {ServerTimeUtc}, đi qua {LayerCount} tầng",
            result.ServerTimeUtc, result.Layers.Count);
        _logger.LogInformation("Chi tiết kết quả {@Ping}", result);

        return Ok(result);
    }
}