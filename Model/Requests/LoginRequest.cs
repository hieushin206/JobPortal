using System.ComponentModel.DataAnnotations;

namespace Model;

public class LoginRequest
{
    /// <summary>Tên đăng nhập hoặc email.</summary>
    [Required(ErrorMessage = "Tên đăng nhập hoặc email là bắt buộc.")]
    [StringLength(150, ErrorMessage = "Tên đăng nhập hoặc email tối đa 150 ký tự.")]
    public string ten_dang_nhap { get; set; }

    [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Mật khẩu tối đa 100 ký tự.")]
    public string mat_khau { get; set; }
}