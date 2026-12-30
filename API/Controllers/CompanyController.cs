using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly ICongTyBusiness _congTy;

    public CompanyController(ICongTyBusiness congTy)
    {
        _congTy = congTy;
    }

    /// <summary>Xem chi tiết một công ty. Công khai, không cần đăng nhập.</summary>
    [HttpGet("get-by-id/{id}")]
    [ProducesResponseType(typeof(CongTy), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayTheoId(string id)
    {
        return Ok(await _congTy.LayTheoIdAsync(id));
    }

    /// <summary>Tạo công ty mới. Chỉ Employer. Chủ sở hữu là người đang đăng nhập.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("create", "company", MaTuKetQua = "ma_cong_ty")]
    [HttpPost("create-company")]
    [ProducesResponseType(typeof(CongTy), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tao([FromBody] CongTyRequest request)
    {
        var ct = await _congTy.TaoAsync(User.LayNguoiHienTai(), request);
        return CreatedAtAction(nameof(LayTheoId), new { id = ct.ma_cong_ty }, ct);
    }

    /// <summary>Sửa thông tin công ty. Chủ công ty hoặc Admin.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [NhatKy("update", "company")]
    [HttpPut("update-company/{id}")]
    [ProducesResponseType(typeof(CongTy), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CapNhat(string id, [FromBody] CongTyRequest request)
    {
        return Ok(await _congTy.CapNhatAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Xoá mềm công ty. Chủ công ty hoặc Admin.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [NhatKy("delete", "company")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xoa(string id)
    {
        await _congTy.XoaAsync(User.LayNguoiHienTai(), id);
        return NoContent();
    }

    /// <summary>Tìm công ty có phân trang. Employer chỉ thấy công ty của mình, Admin thấy tất cả.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemCongTyRequest request)
    {
        return Ok(await _congTy.TimKiemAsync(User.LayNguoiHienTai(), request));
    }
}