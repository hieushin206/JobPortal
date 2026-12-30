using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfferController : ControllerBase
{
    private readonly IThuMoiBusiness _thuMoi;

    public OfferController(IThuMoiBusiness thuMoi)
    {
        _thuMoi = thuMoi;
    }

    /// <summary>Nhà tuyển dụng gửi offer. Đơn phải đang ở bước Phỏng vấn và sẽ chuyển sang Offer.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("create", "offer", MaTuKetQua = "ma_thu_moi")]
    [HttpPost("create")]
    [ProducesResponseType(typeof(ThuMoi), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Tao([FromBody] TaoThuMoiRequest request)
    {
        var tm = await _thuMoi.TaoAsync(User.LayNguoiHienTai(), request);
        return CreatedAtAction(nameof(LayTheoId), new { id = tm.ma_thu_moi }, tm);
    }

    /// <summary>Sửa offer đang chờ phản hồi.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("update", "offer", PhienBan = "offer")]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ThuMoi), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CapNhat(string id, [FromBody] CapNhatThuMoiRequest request)
    {
        return Ok(await _thuMoi.CapNhatAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Thu hồi offer đang chờ phản hồi. Đơn chuyển sang Rejected.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [NhatKy("withdraw", "offer", PhienBan = "offer")]
    [HttpPost("{id}/withdraw")]
    [ProducesResponseType(typeof(ThuMoi), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ThuHoi(string id)
    {
        return Ok(await _thuMoi.ThuHoiAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Ứng viên chấp nhận (đơn thành Hired) hoặc từ chối (đơn thành Rejected) offer.</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("respond", "offer", PhienBan = "offer", TruongYeuCau = "chap_nhan")]
    [HttpPost("{id}/respond")]
    [ProducesResponseType(typeof(ThuMoi), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PhanHoi(string id, [FromBody] PhanHoiThuMoiRequest request)
    {
        return Ok(await _thuMoi.PhanHoiAsync(User.LayNguoiHienTai(), id, request));
    }

    /// <summary>Chi tiết offer: nhà tuyển dụng sở hữu tin, ứng viên nhận offer, hoặc Admin.</summary>
    [Authorize]
    [HttpGet("get-by-id/{id}")]
    [ProducesResponseType(typeof(ThuMoi), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayTheoId(string id)
    {
        return Ok(await _thuMoi.LayTheoIdAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>Danh sách offer của tôi theo vai trò, lọc theo đơn và trạng thái.</summary>
    [Authorize]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemThuMoiRequest request)
    {
        return Ok(await _thuMoi.TimKiemAsync(User.LayNguoiHienTai(), request));
    }
}