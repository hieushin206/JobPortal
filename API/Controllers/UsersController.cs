using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly INguoiDungBusiness _nguoiDung;

    public UsersController(INguoiDungBusiness nguoiDung)
    {
        _nguoiDung = nguoiDung;
    }

    /// <summary>Đăng ký tài khoản Applicant hoặc Employer.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(NguoiDung), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DangKy([FromBody] RegisterRequest request)
    {
        var nd = await _nguoiDung.DangKyAsync(request);
        return StatusCode(StatusCodes.Status201Created, nd);
    }

    /// <summary>Đăng nhập bằng tên đăng nhập hoặc email, nhận về token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(DangNhapResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DangNhap([FromBody] LoginRequest request)
    {
        return Ok(await _nguoiDung.DangNhapAsync(request));
    }

    /// <summary>Xem thông tin tài khoản đang đăng nhập (lấy từ token).</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(NguoiDung), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ToiLa()
    {
        var ma = User.FindFirst("sub")?.Value;
        return Ok(await _nguoiDung.LayHoSoAsync(ma));
    }
}