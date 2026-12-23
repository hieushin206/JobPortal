using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly ITinTuyenDungBusiness _tin;

    public JobController(ITinTuyenDungBusiness tin)
    {
        _tin = tin;
    }

    /// <summary>Tìm tin tuyển dụng công khai (chỉ tin đã đăng và còn hạn). Không cần đăng nhập.</summary>
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemTinRequest request)
    {
        return Ok(await _tin.TimKiemCongKhaiAsync(request));
    }

    /// <summary>Xem chi tiết một tin. Tin đã đăng thì ai cũng xem được; tin chưa đăng chỉ chủ tin và Admin xem được (người khác nhận 404).</summary>
    [HttpGet("get-by-id/{id}")]
    [ProducesResponseType(typeof(TinTuyenDung), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayTheoId(string id)
    {
        return Ok(await _tin.LayTheoIdAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Danh sách tin để quản lý (mọi trạng thái). Employer chỉ thấy tin của mình; Admin lọc theo ma_nguoi_tao hoặc để trống để xem tất cả.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPost("manage-search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiemQuanLy([FromQuery] string ma_nguoi_tao, [FromBody] TimKiemTinRequest request)
    {
        return Ok(await _tin.TimKiemQuanLyAsync(User.LayNguoiHienTai(), ma_nguoi_tao, request));
    }

    /// <summary>Tạo tin tuyển dụng mới ở trạng thái Draft. Chỉ Employer, cho công ty của chính mình.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [HttpPost("create-job")]
    [ProducesResponseType(typeof(TinTuyenDung), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tao([FromBody] TinTuyenDungRequest request)
    {
        var tin = await _tin.TaoAsync(User.LayNguoiHienTai(), request);
        return CreatedAtAction(nameof(LayTheoId), new { id = tin.ma_tin }, tin);
    }

    /// <summary>Sửa tin tuyển dụng. Chủ tin hoặc Admin.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPut("update-job/{id}")]
    [ProducesResponseType(typeof(TinTuyenDung), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CapNhat(string id, [FromBody] TinTuyenDungRequest request)
    {
        return Ok(await _tin.CapNhatAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Xoá mềm tin tuyển dụng. Chủ tin hoặc Admin.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xoa(string id)
    {
        await _tin.XoaAsync(User.LayNguoiHienTai(), id);
        return NoContent();
    }
}