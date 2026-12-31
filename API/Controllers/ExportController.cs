using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = VaiTro.AdminHoacEmployer)]
public class ExportController : ControllerBase
{
    private readonly ITacVuBusiness _tacVu;

    public ExportController(ITacVuBusiness tacVu)
    {
        _tacVu = tacVu;
    }

    /// <summary>
    /// [Employer, Admin] Đưa việc xuất tệp lớn vào hàng đợi chạy nền. Trả về ngay mã 202 kèm mã tác vụ, không chờ tạo tệp.
    /// loai: jobs-xlsx, jobs-csv, applications-xlsx, applications-csv hoặc report-pdf. Mỗi người tối đa 3 tác vụ chưa xong (quá thì 429).
    /// </summary>
    [HttpPost("jobs")]
    [NhatKy("export-async", "export-job", MaTuKetQua = "ma_tac_vu", TruongYeuCau = "loai")]
    [ProducesResponseType(typeof(TacVuXuat), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult TaoTacVu([FromBody] TaoTacVuRequest request)
    {
        var tv = _tacVu.Tao(User.LayNguoiHienTai(), request.loai);
        return Accepted("/api/Export/jobs/" + tv.ma_tac_vu, tv);
    }

    /// <summary>[Chủ tác vụ] Xem trạng thái tác vụ: Queued, Running, Done hoặc Failed. Người khác nhận 404.</summary>
    [HttpGet("jobs/{id}")]
    [ProducesResponseType(typeof(TacVuXuat), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Xem(string id)
    {
        return Ok(_tacVu.Lay(User.LayNguoiHienTai(), id));
    }

    /// <summary>[Chủ tác vụ] Tải tệp khi tác vụ đã Done (giữ 30 phút). Chưa xong hoặc thất bại: 409.</summary>
    [HttpGet("jobs/{id}/download")]
    [NhatKy("download-export", "export-job")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Tai(string id)
    {
        var tep = _tacVu.Tai(User.LayNguoiHienTai(), id);
        Response.Headers.CacheControl = "no-store";
        return File(tep.NoiDung, tep.LoaiNoiDung, tep.TenTep);
    }
}