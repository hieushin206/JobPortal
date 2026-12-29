using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly IThongBaoBusiness _thongBao;

    public NotificationController(IThongBaoBusiness thongBao)
    {
        _thongBao = thongBao;
    }

    /// <summary>
    /// Thông báo của tôi, mới nhất trước. Mỗi người chỉ thấy thông báo của chính mình.
    /// Lọc được theo chưa đọc (chi_chua_doc) và theo loại (account, job, application, interview, offer).
    /// </summary>
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemThongBaoRequest request)
    {
        return Ok(await _thongBao.TimKiemAsync(User.LayNguoiHienTai(), request));
    }

    /// <summary>Số thông báo chưa đọc của tôi, dùng cho chuông thông báo.</summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DemChuaDoc()
    {
        var so = await _thongBao.DemChuaDocAsync(User.LayNguoiHienTai());
        return Ok(new { so_chua_doc = so });
    }

    /// <summary>Đánh dấu một thông báo là đã đọc. Gọi lại lần nữa vẫn trả 204. Thông báo của người khác trả 404.</summary>
    [HttpPost("{id}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DanhDauDaDoc(string id)
    {
        await _thongBao.DanhDauDaDocAsync(User.LayNguoiHienTai(), id);
        return NoContent();
    }

    /// <summary>Đánh dấu tất cả thông báo chưa đọc của tôi là đã đọc, trả về số thông báo vừa được đánh dấu.</summary>
    [HttpPost("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DanhDauTatCa()
    {
        var so = await _thongBao.DanhDauTatCaAsync(User.LayNguoiHienTai());
        return Ok(new { so_cap_nhat = so });
    }
}