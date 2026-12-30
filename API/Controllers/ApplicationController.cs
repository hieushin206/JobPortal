using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationController : ControllerBase
{
    private readonly IDonUngTuyenBusiness _don;

    public ApplicationController(IDonUngTuyenBusiness don)
    {
        _don = don;
    }

    /// <summary>Ứng viên nộp đơn ứng tuyển. Mỗi người chỉ nộp một lần cho mỗi tin.</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("apply", "application", MaTuKetQua = "ma_don")]
    [HttpPost("apply")]
    [ProducesResponseType(typeof(DonUngTuyen), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Nop([FromBody] NopDonRequest request)
    {
        var don = await _don.NopAsync(User.LayNguoiHienTai(), request);
        return CreatedAtAction(nameof(LayTheoId), new { id = don.ma_don }, don);
    }

    /// <summary>Chi tiết đơn: ứng viên đã nộp, nhà tuyển dụng sở hữu tin, hoặc Admin.</summary>
    [Authorize]
    [HttpGet("get-by-id/{id}")]
    [ProducesResponseType(typeof(DonUngTuyen), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayTheoId(string id)
    {
        return Ok(await _don.LayTheoIdAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Danh sách đơn tôi đã nộp (lọc theo trạng thái, phân trang).</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [HttpPost("my-search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiemCuaToi([FromBody] TimKiemDonRequest request)
    {
        return Ok(await _don.TimKiemCuaToiAsync(User.LayNguoiHienTai(), request));
    }

    /// <summary>Đơn ứng tuyển vào các tin của tôi (Employer) hoặc tất cả (Admin). Lọc theo tin, trạng thái, từ khoá.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPost("manage-search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiemQuanLy([FromBody] TimKiemDonRequest request)
    {
        return Ok(await _don.TimKiemQuanLyAsync(User.LayNguoiHienTai(), request));
    }

    /// <summary>Chuyển trạng thái đơn theo máy trạng thái. Nhà tuyển dụng sở hữu tin hoặc Admin.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [NhatKy("update-status", "application", TruongYeuCau = "trang_thai")]
    [HttpPut("{id}/status")]
    [ProducesResponseType(typeof(DonUngTuyen), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CapNhatTrangThai(string id, [FromBody] CapNhatTrangThaiDonRequest request)
    {
        return Ok(await _don.CapNhatTrangThaiAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Ứng viên rút đơn của chính mình (chỉ khi đơn chưa kết thúc).</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("withdraw", "application")]
    [HttpPost("{id}/withdraw")]
    [ProducesResponseType(typeof(DonUngTuyen), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Rut(string id)
    {
        return Ok(await _don.RutAsync(User.LayNguoiHienTai(), id));
    }
}