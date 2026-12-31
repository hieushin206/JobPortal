using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = VaiTro.AdminHoacEmployer)]
public class ReportController : ControllerBase
{
    private readonly IBaoCaoBusiness _baoCao;

    public ReportController(IBaoCaoBusiness baoCao)
    {
        _baoCao = baoCao;
    }

    /// <summary>[Employer, Admin] Số liệu tổng quan: số tin, số ứng viên, số đơn, phỏng vấn sắp tới, offer chờ phản hồi. Employer: dữ liệu của mình. Admin: toàn hệ thống.</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(BaoCaoTongQuan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Summary()
    {
        return Ok(await _baoCao.TongQuanAsync(User.LayNguoiHienTai()));
    }

    /// <summary>[Employer, Admin] Số tin mới và số đơn nộp theo tháng (giờ UTC), tháng cũ nhất đứng đầu. months từ 1 đến 12, mặc định 6.</summary>
    [HttpGet("monthly")]
    [ProducesResponseType(typeof(List<ThongKeThang>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Monthly([FromQuery] int months = 6)
    {
        return Ok(await _baoCao.TheoThangAsync(User.LayNguoiHienTai(), months));
    }

    /// <summary>[Employer, Admin] Dashboard pipeline: số đơn và tỷ lệ phần trăm ở từng trạng thái (luôn đủ 7 trạng thái).</summary>
    [HttpGet("pipeline")]
    [ProducesResponseType(typeof(ThongKePipeline), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Pipeline()
    {
        return Ok(await _baoCao.PipelineAsync(User.LayNguoiHienTai()));
    }
}