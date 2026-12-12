using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers;

/// <summary>Controller mẫu để thử validation và Swagger. Sẽ xoá khi có API thật.</summary>
[ApiController]
[Route("api/[controller]")]
public class DemoController : ControllerBase
{
    /// <summary>Đăng ký thử (chưa lưu dữ liệu).</summary>
    /// <remarks>Vai trò chỉ được là Applicant hoặc Employer. Mật khẩu tối thiểu 8 ký tự, gồm cả chữ và số.</remarks>
    /// <response code="201">Dữ liệu hợp lệ.</response>
    /// <response code="400">Dữ liệu sai, danh sách lỗi nằm trong khoá errors.</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Đăng ký hợp lệ",
            request.ho_ten,
            request.email,
            request.vai_tro
        });
    }

    /// <summary>Danh sách phân trang mẫu.</summary>
    /// <response code="200">Trả về totalItems, page, pageSize và data.</response>
    [HttpPost("search")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Search([FromBody] PagedRequest request)
    {
        const long total = 95;
        var items = Enumerable.Range(1, request.pageSize)
            .Select(i => new { id = (request.page - 1) * request.pageSize + i })
            .ToList();
        return Ok(ResponseModel.Paged(items, total, request.page, request.pageSize));
    }

    /// <summary>Thử các mã trạng thái: id nhỏ hơn hoặc bằng 0 trả 400, id bằng 999 trả 404.</summary>
    /// <param name="id">Mã tin tuyển dụng.</param>
    [HttpGet("job/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetJob(int id)
    {
        if (id <= 0) throw AppException.BadRequest("Mã tin phải lớn hơn 0.");
        if (id == 999) throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
        return Ok(new { id, tieu_de = "Tin mẫu" });
    }
}