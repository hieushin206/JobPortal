using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Quy tắc mật khẩu dùng chung. Khớp với RegisterRequest: 8–50 ký tự ASCII, có cả chữ và số.</summary>
public static class QuyTacMatKhau
{
    public const string BieuThuc = @"^(?=.*[A-Za-z])(?=.*\d)[\x21-\x7E]{8,50}$";
    public const string ThongBao = "Mật khẩu từ 8 đến 50 ký tự, gồm cả chữ và số, không dấu và không có khoảng trắng.";
}

/// <summary>Yêu cầu quên mật khẩu: chỉ cần email.</summary>
public class QuenMatKhauRequest
{
    [Required(ErrorMessage = "Email là bắt buộc.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string email { get; set; }
}

/// <summary>Đặt lại mật khẩu bằng token nhận được qua email.</summary>
public class DatLaiMatKhauRequest
{
    [Required(ErrorMessage = "Token là bắt buộc.")]
    [StringLength(200, ErrorMessage = "Token không hợp lệ.")]
    public string token { get; set; }

    [Required(ErrorMessage = "Mật khẩu mới là bắt buộc.")]
    [RegularExpression(QuyTacMatKhau.BieuThuc, ErrorMessage = QuyTacMatKhau.ThongBao)]
    public string mat_khau_moi { get; set; }
}

/// <summary>Đổi mật khẩu khi đã đăng nhập.</summary>
public class DoiMatKhauRequest
{
    [Required(ErrorMessage = "Mật khẩu hiện tại là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Mật khẩu hiện tại không hợp lệ.")]
    public string mat_khau_cu { get; set; }

    [Required(ErrorMessage = "Mật khẩu mới là bắt buộc.")]
    [RegularExpression(QuyTacMatKhau.BieuThuc, ErrorMessage = QuyTacMatKhau.ThongBao)]
    public string mat_khau_moi { get; set; }
}