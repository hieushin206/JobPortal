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

    /// <summary>Tạo công ty mới. Chỉ Employer.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [HttpPost("create-company")]
    [ProducesResponseType(typeof(CongTy), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tao([FromBody] TaoCongTyRequest request)
    {
        var ct = await _congTy.TaoAsync(request);
        return CreatedAtAction(nameof(LayTheoId), new { id = ct.ma_cong_ty }, ct);
    }

    /// <summary>Sửa thông tin công ty. Admin hoặc Employer.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPut("update-company/{id}")]
    [ProducesResponseType(typeof(CongTy), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CapNhat(string id, [FromBody] CongTyRequest request)
    {
        return Ok(await _congTy.CapNhatAsync(id, request));
    }

    /// <summary>Xoá mềm công ty. Admin hoặc Employer.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xoa(string id)
    {
        await _congTy.XoaAsync(id);
        return NoContent();
    }

    /// <summary>Tìm công ty theo từ khoá, có phân trang. Admin hoặc Employer.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TimKiem([FromBody] TimKiemCongTyRequest request)
    {
        return Ok(await _congTy.TimKiemAsync(request));
    }
}