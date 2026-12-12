using BLL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    private readonly IPingBusiness _ping;

    public PingController(IPingBusiness ping)
    {
        _ping = ping;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var result = _ping.Ping();
        result.Layers.Add("API");
        return Ok(result);
    }

}