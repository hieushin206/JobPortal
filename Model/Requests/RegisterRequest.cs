using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu đăng ký tài khoản. Tên thuộc tính khớp cột bảng nguoi_dung.</summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự.")]
    public string ho_ten { get; set; }

    [Required(ErrorMessage = "Email là bắt buộc.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string email { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự.")]
    [RegularExpression(@"^[A-Za-z0-9_.\-]+$", ErrorMessage = "Tên đăng nhập chỉ gồm chữ, số và các ký tự _ . -")]
    public string ten_dang_nhap { get; set; }

    /// <summary>Tối đa 50 ký tự ASCII: BCrypt chỉ đọc 72 byte đầu của mật khẩu.</summary>
    [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[\x21-\x7E]{8,50}$",
        ErrorMessage = "Mật khẩu từ 8 đến 50 ký tự, gồm cả chữ và số, không dấu và không có khoảng trắng.")]
    public string mat_khau { get; set; }

    /// <summary>Applicant hoặc Employer. Không cho tự đăng ký Admin.</summary>
    [Required(ErrorMessage = "Vai trò là bắt buộc.")]
    [RegularExpression("^(Applicant|Employer)$", ErrorMessage = "Vai trò phải là Applicant hoặc Employer.")]
    public string vai_tro { get; set; }

    [RegularExpression(@"^\+?[0-9\s\-]{8,20}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string so_dien_thoai { get; set; }
}