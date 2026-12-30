using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecordController : ControllerBase
{
    private readonly IPhienBanBusiness _phienBan;

    public RecordController(IPhienBanBusiness phienBan)
    {
        _phienBan = phienBan;
    }

    /// <summary>Lịch sử thay đổi của một tin (cũ nhất trước). Admin xem tất cả, Employer chỉ xem tin của mình.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpGet("job/{id}/versions")]
    [ProducesResponseType(typeof(List<PhienBan>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PhienBanTin(string id)
    {
        return Ok(await _phienBan.LietKeAsync(User.LayNguoiHienTai(), DoiTuongPhienBan.Tin, id));
    }

    /// <summary>Lịch sử thay đổi của một offer. Admin xem tất cả, Employer chỉ xem offer của tin mình.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpGet("offer/{id}/versions")]
    [ProducesResponseType(typeof(List<PhienBan>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PhienBanOffer(string id)
    {
        return Ok(await _phienBan.LietKeAsync(User.LayNguoiHienTai(), DoiTuongPhienBan.Offer, id));
    }

    /// <summary>[Admin] Khôi phục tin tuyển dụng đã xoá mềm.</summary>
    [Authorize(Roles = VaiTro.Admin)]
    [HttpPost("job/{id}/restore")]
    [NhatKy("restore", "job", PhienBan = DoiTuongPhienBan.Tin)]
    [ProducesResponseType(typeof(TinTuyenDung), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> KhoiPhucTin(string id)
    {
        return Ok(await _phienBan.KhoiPhucTinAsync(User.LayNguoiHienTai(), id));
    }
}