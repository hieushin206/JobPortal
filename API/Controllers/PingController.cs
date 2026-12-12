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

    public PingController(IPingBusiness ping)
    {
        _ping = ping;
    }

    /// <summary>Trả về thời gian máy chủ và danh sách các tầng mà yêu cầu đã đi qua.</summary>
    /// <response code="200">Ứng dụng đang chạy bình thường.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PingResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        var result = _ping.Ping();
        result.Layers.Add("API");
        return Ok(result);
    }
}