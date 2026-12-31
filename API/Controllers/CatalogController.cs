using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class CatalogController : ControllerBase
{
    private readonly IDanhMucBusiness _danhMuc;

    public CatalogController(IDanhMucBusiness danhMuc)
    {
        _danhMuc = danhMuc;
    }

    /// <summary>
    /// [Công khai] Danh mục kỹ năng của các tin đang đăng, nhiều tin nhất đứng đầu. Có cache 5 phút (header X-Cache: HIT hoặc MISS).
    /// refresh=true chỉ có tác dụng với Admin; người khác gửi refresh vẫn nhận kết quả từ cache (tránh bị lợi dụng làm quá tải).
    /// </summary>
    [HttpGet("skills")]
    [ProducesResponseType(typeof(List<MucDanhMuc>), StatusCodes.Status200OK)]
    public async Task<IActionResult> KyNang([FromQuery] bool refresh = false)
    {
        return TraVe(await _danhMuc.KyNangAsync(refresh && User.LayNguoiHienTai().LaAdmin));
    }

    /// <summary>[Công khai] Danh mục địa điểm của các tin đang đăng. Có cache 5 phút. refresh=true chỉ có tác dụng với Admin.</summary>
    [HttpGet("locations")]
    [ProducesResponseType(typeof(List<MucDanhMuc>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DiaDiem([FromQuery] bool refresh = false)
    {
        return TraVe(await _danhMuc.DiaDiemAsync(refresh && User.LayNguoiHienTai().LaAdmin));
    }

    private IActionResult TraVe<T>(KetQuaCache<T> kq)
    {
        Response.Headers["X-Cache"] = kq.TuCache ? "HIT" : "MISS";
        return Ok(kq.GiaTri);
    }
}