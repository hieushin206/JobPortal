using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly INguoiDungBusiness _nguoiDung;
    private readonly IHostEnvironment _moiTruong;

    public UsersController(INguoiDungBusiness nguoiDung, IHostEnvironment moiTruong)
    {
        _nguoiDung = nguoiDung;
        _moiTruong = moiTruong;
    }

    /// <summary>Đăng ký tài khoản Applicant hoặc Employer.</summary>
    [HttpPost("register")]
    [NhatKy("register", "user", MaTuKetQua = "ma_nguoi_dung")]
    [EnableRateLimiting("xac-thuc")]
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
    [NhatKy("login", "user", NguoiTuKetQua = "nguoi_dung.ma_nguoi_dung", TruongYeuCau = "ten_dang_nhap", LaChinhMinh = true, GhiCaKhiLoi = true)]
    [EnableRateLimiting("xac-thuc")]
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
        return Ok(await _nguoiDung.LayHoSoAsync(User.LayMaNguoiDung()));
    }

    /// <summary>
    /// Quên mật khẩu. Luôn trả 200 với cùng một thông báo dù email có tồn tại hay không (chống dò email).
    /// Chỉ khi chạy ở môi trường Development, phản hồi kèm token_thu_nghiem để thử bằng Postman.
    /// Việc 17.3 sẽ thay phần này bằng gửi email thật.
    /// </summary>
    [HttpPost("forgot-password")]
    [EnableRateLimiting("xac-thuc")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> QuenMatKhau([FromBody] QuenMatKhauRequest request)
    {
        var token = await _nguoiDung.QuenMatKhauAsync(request.email);

        var ketQua = new Dictionary<string, object>
        {
            ["thong_bao"] = "Nếu email có trong hệ thống, hướng dẫn đặt lại mật khẩu đã được gửi."
        };
        if (token != null && _moiTruong.IsDevelopment())
            ketQua["token_thu_nghiem"] = token;

        return Ok(ketQua);
    }

    /// <summary>Đặt lại mật khẩu bằng token (hiệu lực 30 phút, dùng được một lần).</summary>
    [HttpPost("reset-password")]
    [EnableRateLimiting("xac-thuc")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DatLaiMatKhau([FromBody] DatLaiMatKhauRequest request)
    {
        await _nguoiDung.DatLaiMatKhauAsync(request.token, request.mat_khau_moi);
        return Ok(new { thong_bao = "Đặt lại mật khẩu thành công. Hãy đăng nhập bằng mật khẩu mới." });
    }

    /// <summary>Đổi mật khẩu của tài khoản đang đăng nhập.</summary>
    [Authorize]
    [HttpPost("change-password")]
    [NhatKy("change-password", "user", LaChinhMinh = true)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest request)
    {
        await _nguoiDung.DoiMatKhauAsync(User.LayMaNguoiDung(), request.mat_khau_cu, request.mat_khau_moi);
        return Ok(new { thong_bao = "Đổi mật khẩu thành công." });
    }

    // ===================== QUẢN TRỊ NGƯỜI DÙNG: CHỈ ADMIN (việc 10.1) =====================

    /// <summary>Tìm người dùng theo từ khoá và vai trò, có phân trang. Chỉ Admin.</summary>
    [Authorize(Roles = VaiTro.Admin)]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemNguoiDungRequest request)
    {
        return Ok(await _nguoiDung.TimKiemAsync(request));
    }

    /// <summary>Khoá (value=false) hoặc mở khoá (value=true) tài khoản. Chỉ Admin, không tự khoá mình.</summary>
    [Authorize(Roles = VaiTro.Admin)]
    [NhatKy("set-active", "user", TruongTruyVan = "value")]
    [HttpPut("{id}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DatHoatDong(string id, [FromQuery] bool value)
    {
        await _nguoiDung.DatHoatDongAsync(User.LayMaNguoiDung(), id, value);
        return NoContent();
    }

    /// <summary>Xoá mềm tài khoản. Chỉ Admin, không tự xoá mình.</summary>
    [Authorize(Roles = VaiTro.Admin)]
    [NhatKy("delete", "user")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xoa(string id)
    {
        await _nguoiDung.XoaAsync(User.LayMaNguoiDung(), id);
        return NoContent();
    }
}