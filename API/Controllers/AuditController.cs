using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly INhatKyBusiness _nhatKy;

    public AuditController(INhatKyBusiness nhatKy)
    {
        _nhatKy = nhatKy;
    }

    /// <summary>[Admin] Tra cứu nhật ký kiểm toán. Dòng mới nhất đứng đầu.</summary>
    [Authorize(Roles = VaiTro.Admin)]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemNhatKyRequest request)
    {
        return Ok(await _nhatKy.TimKiemAsync(User.LayNguoiHienTai(), request));
    }
}