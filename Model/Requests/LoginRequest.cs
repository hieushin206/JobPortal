using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Model;

public class LoginRequest
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập hoặc email.")]
    public string ten_dang_nhap { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string mat_khau { get; set; }
}
