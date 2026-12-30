using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicantController : ControllerBase
{
    private readonly IUngVienBusiness _ungVien;
    private readonly IHoSoCvBusiness _cv;

    public ApplicantController(IUngVienBusiness ungVien, IHoSoCvBusiness cv)
    {
        _ungVien = ungVien;
        _cv = cv;
    }

    /// <summary>Xem hồ sơ ứng viên của chính mình (lấy từ token).</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UngVien), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LayCuaToi()
    {
        return Ok(await _ungVien.LayCuaToiAsync(User.LayNguoiHienTai()));
    }

    /// <summary>Tạo hoặc cập nhật hồ sơ ứng viên của chính mình.</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("update-profile", "applicant", LaChinhMinh = true)]
    [HttpPut("me")]
    [ProducesResponseType(typeof(UngVien), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Luu([FromBody] UngVienRequest request)
    {
        return Ok(await _ungVien.LuuAsync(User.LayNguoiHienTai(), request));
    }

    /// <summary>Tải CV lên (.pdf, .doc, .docx). Gửi dạng multipart/form-data với trường file và tieu_de (không bắt buộc).</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("upload", "resume", MaTuKetQua = "ma_cv")]
    [HttpPost("resumes")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(HoSoCv), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> TaiLenCv([FromForm] string tieu_de, IFormFile file)
    {
        if (file == null)
            throw AppException.BadRequest("Vui lòng chọn tệp CV.");

        using var noiDung = file.OpenReadStream();
        var cv = await _cv.TaiLenAsync(User.LayNguoiHienTai(), tieu_de, file.FileName, noiDung);
        return StatusCode(StatusCodes.Status201Created, cv);
    }

    /// <summary>Danh sách CV của chính mình.</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [HttpGet("resumes")]
    [ProducesResponseType(typeof(List<HoSoCv>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> LietKeCv()
    {
        return Ok(await _cv.LietKeCuaToiAsync(User.LayNguoiHienTai()));
    }

    /// <summary>Tải tệp CV. Chủ CV, Admin, hoặc nhà tuyển dụng có đơn ứng tuyển dùng CV này vào tin của mình.</summary>
    [Authorize]
    [NhatKy("download", "resume", GhiCaKhiLoi = true)]
    [HttpGet("resumes/{id}/download")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TaiXuongCv(string id)
    {
        var tep = await _cv.TaiXuongAsync(User.LayNguoiHienTai(), id);
        // File(...) tự đóng luồng và gửi header Content-Disposition: attachment
        return File(tep.NoiDung, tep.LoaiNoiDung, tep.TenFile);
    }

    /// <summary>Xoá CV của chính mình (xoá mềm).</summary>
    [Authorize(Roles = VaiTro.Applicant)]
    [NhatKy("delete", "resume")]
    [HttpDelete("resumes/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> XoaCv(string id)
    {
        await _cv.XoaAsync(User.LayNguoiHienTai(), id);
        return NoContent();
    }
}