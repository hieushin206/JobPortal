using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeController : ControllerBase
{
    private readonly IXuatNhapBusiness _xuatNhap;

    public ExchangeController(IXuatNhapBusiness xuatNhap)
    {
        _xuatNhap = xuatNhap;
    }

    /// <summary>[Employer, Admin] Xuất danh sách tin ra tệp. format = xlsx (mặc định) hoặc csv.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpGet("export/jobs")]
    [NhatKy("export", "job", TruongTruyVan = "format")]
       [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> XuatTin([FromQuery] string format = "xlsx")
    {
        return Tep(await _xuatNhap.XuatTinAsync(User.LayNguoiHienTai(), format));
    }

    /// <summary>[Employer, Admin] Xuất danh sách đơn ứng tuyển ra tệp. format = xlsx (mặc định) hoặc csv.</summary>
    [Authorize(Roles = VaiTro.AdminHoacEmployer)]
    [HttpGet("export/applications")]
    [NhatKy("export", "application", TruongTruyVan = "format")]
       [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> XuatDon([FromQuery] string format = "xlsx")
    {
        return Tep(await _xuatNhap.XuatDonAsync(User.LayNguoiHienTai(), format));
    }

    /// <summary>[Employer] Tải tệp Excel mẫu để nhập tin.</summary>
    [Authorize(Roles = VaiTro.Employer)]
    [HttpGet("template/jobs")]
       [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult MauNhapTin()
    {
        return Tep(_xuatNhap.TaoMauNhapTin(User.LayNguoiHienTai()));
    }

    /// <summary>
    /// [Employer] Nhập tin (trạng thái Draft) từ tệp .xlsx hoặc .csv vào một công ty của mình.
    /// Cột: tieu_de, mo_ta, yeu_cau, ky_nang, dia_diem, loai_hinh, luong_toi_thieu, luong_toi_da, han_nop. Tối đa 1000 dòng, 5 MB.
    /// </summary>
    [Authorize(Roles = VaiTro.Employer)]
    [HttpPost("import/jobs")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [NhatKy("import", "job", TruongTruyVan = "ma_cong_ty")]
    [ProducesResponseType(typeof(KetQuaNhap), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NhapTin([FromQuery] string ma_cong_ty, [FromForm] NhapTinForm form)
    {
        var file = form?.file;
        if (file == null || file.Length == 0)
            throw AppException.BadRequest("Vui lòng chọn tệp .xlsx hoặc .csv.");

        using var luong = file.OpenReadStream();
        return Ok(await _xuatNhap.NhapTinAsync(User.LayNguoiHienTai(), ma_cong_ty, file.FileName, luong));
    }

    /// <summary>Tệp xuất chứa dữ liệu riêng của người dùng nên không cho lưu đệm.</summary>
    private IActionResult Tep(TepXuat tep)
    {
        Response.Headers.CacheControl = "no-store";
        return File(tep.NoiDung, tep.LoaiNoiDung, tep.TenTep);
    }
    /// <summary>Biểu mẫu tải tệp: trường tên "file" (Postman đang gửi đúng tên này).</summary>
    public class NhapTinForm
    {
        public IFormFile file { get; set; }
    }
}