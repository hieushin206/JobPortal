using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InterviewController : ControllerBase
{
    private readonly IPhongVanBusiness _phongVan;

    public InterviewController(IPhongVanBusiness phongVan)
    {
        _phongVan = phongVan;
    }

    /// <summary>Nhà tuyển dụng đặt lịch phỏng vấn cho một đơn (chống trùng lịch). Đơn ở bước Sàng lọc sẽ tự chuyển sang Phỏng vấn.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("schedule", "interview", MaTuKetQua = "ma_phong_van")]
    [HttpPost("schedule")]
    [ProducesResponseType(typeof(PhongVan), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DatLich([FromBody] DatLichPhongVanRequest request)
    {
        var pv = await _phongVan.DatLichAsync(User.LayNguoiHienTai(), request);
        return CreatedAtAction(nameof(LayTheoId), new { id = pv.ma_phong_van }, pv);
    }

    /// <summary>Đổi lịch một buổi đang ở trạng thái Scheduled.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("reschedule", "interview")]
    [HttpPut("{id}/reschedule")]
    [ProducesResponseType(typeof(PhongVan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DoiLich(string id, [FromBody] DoiLichPhongVanRequest request)
    {
        return Ok(await _phongVan.DoiLichAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Ghi kết quả buổi phỏng vấn (Passed hoặc Failed) kèm nhận xét nội bộ.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("result", "interview", TruongYeuCau = "ket_qua")]
    [HttpPut("{id}/result")]
    [ProducesResponseType(typeof(PhongVan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GhiKetQua(string id, [FromBody] KetQuaPhongVanRequest request)
    {
        return Ok(await _phongVan.GhiKetQuaAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Huỷ một buổi đang ở trạng thái Scheduled. Buổi đã huỷ không còn chiếm khung giờ.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("cancel", "interview")]
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(typeof(PhongVan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Huy(string id)
    {
        return Ok(await _phongVan.HuyAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Chi tiết buổi phỏng vấn: nhà tuyển dụng sở hữu tin, ứng viên liên quan, hoặc Admin.</summary>
    [Authorize]
    [HttpGet("get-by-id/{id}")]
    [ProducesResponseType(typeof(PhongVan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayTheoId(string id)
    {
        return Ok(await _phongVan.LayTheoIdAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Danh sách lịch phỏng vấn của tôi theo vai trò, lọc theo đơn, trạng thái, khoảng thời gian.</summary>
    [Authorize]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemPhongVanRequest request)
    {
        return Ok(await _phongVan.TimKiemAsync(User.LayNguoiHienTai(), request));
    }
}