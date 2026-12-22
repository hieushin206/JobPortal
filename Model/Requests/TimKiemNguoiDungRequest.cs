using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Tìm người dùng (chỉ Admin dùng). Kế thừa page và pageSize từ PagedRequest.</summary>
public class TimKiemNguoiDungRequest : PagedRequest
{
    [StringLength(100, ErrorMessage = "Từ khoá tối đa 100 ký tự.")]
    public string tu_khoa { get; set; }

    [RegularExpression("^(Admin|Employer|Applicant)$", ErrorMessage = "Vai trò phải là Admin, Employer hoặc Applicant.")]
    public string vai_tro { get; set; }
}