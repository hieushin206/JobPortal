using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecommendationController : ControllerBase
{
    private readonly IGoiYViecLamBusiness _goiY;

    public RecommendationController(IGoiYViecLamBusiness goiY)
    {
        _goiY = goiY;
    }

    /// <summary>
    /// Gợi ý việc làm cho ứng viên theo hồ sơ. Mỗi kỹ năng trùng 3 điểm, trùng địa điểm mong muốn 2 điểm,
    /// mức lương đáp ứng mong muốn 1 điểm. Chỉ gợi ý tin đang tuyển mà ứng viên chưa nộp đơn,
    /// và phải trùng ít nhất một kỹ năng hoặc địa điểm. top mặc định 10, tối đa 50.
    /// </summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [HttpGet("jobs")]
    [ProducesResponseType(typeof(List<GoiYViecLam>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GoiY([FromQuery] int top = 10)
    {
        return Ok(await _goiY.GoiYAsync(User.LayNguoiHienTai(), top));
    }
}