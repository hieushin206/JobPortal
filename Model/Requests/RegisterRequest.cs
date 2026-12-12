using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Model;

public class RegisterRequest
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự.")]
    public string ho_ten { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự.")]
    [RegularExpression(@"^[A-Za-z0-9_.\-]+$", ErrorMessage = "Tên đăng nhập chỉ gồm chữ, số và các ký tự _ . -")]
    public string ten_dang_nhap { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$", ErrorMessage = "Mật khẩu tối thiểu 8 ký tự, gồm cả chữ và số.")]
    public string mat_khau { get; set; }

    /// <summary>Applicant hoặc Employer. Không cho tự đăng ký Admin.</summary>
    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    [RegularExpression("^(Applicant|Employer)$", ErrorMessage = "Vai trò chỉ được là Applicant hoặc Employer.")]
    public string vai_tro { get; set; }

    [StringLength(30, ErrorMessage = "Số điện thoại tối đa 30 ký tự.")]
    public string so_dien_thoai { get; set; }
}
