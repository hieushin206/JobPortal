using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly IPdfBusiness _pdf;

    public PdfController(IPdfBusiness pdf)
    {
        _pdf = pdf;
    }

    /// <summary>[Đăng nhập] Tải thư mời nhận việc (PDF). Admin, Employer chủ tin hoặc ứng viên nhận thư mới xem được. Thư đã thu hồi trả 409.</summary>
    [Authorize]
    [HttpGet("offer/{id}")]
    [NhatKy("export-pdf", "offer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ThuMoi(string id)
    {
        return Tep(await _pdf.ThuMoiAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>[Đăng nhập] Tải phiếu lịch phỏng vấn (PDF). Buổi đã huỷ trả 409.</summary>
    [Authorize]
    [HttpGet("interview/{id}")]
    [NhatKy("export-pdf", "interview")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PhieuPhongVan(string id)
    {
        return Tep(await _pdf.PhieuPhongVanAsync(User.LayNguoiHienTai(), id));
    }

    /// <summary>[Employer, Admin] Tải báo cáo tổng hợp (PDF). Employer: dữ liệu của mình. Admin: toàn hệ thống.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpGet("report")]
    [NhatKy("export-pdf", "report")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> BaoCao()
    {
        return Tep(await _pdf.BaoCaoAsync(User.LayNguoiHienTai()));
    }

    private IActionResult Tep(TepXuat tep)
    {
        Response.Headers.CacheControl = "no-store";
        return File(tep.NoiDung, tep.LoaiNoiDung, tep.TenTep);
    }
}