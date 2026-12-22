using System.Security.Claims;

namespace API;

/// <summary>Đọc thông tin người đang đăng nhập từ token JWT (đã được kiểm tra chữ ký).</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Mã người dùng, lấy từ claim "sub".</summary>
    public static string LayMaNguoiDung(this ClaimsPrincipal user)
    {
        return user.FindFirst("sub")?.Value;
    }

    /// <summary>Vai trò, lấy từ claim "role".</summary>
    public static string LayVaiTro(this ClaimsPrincipal user)
    {
        return user.FindFirst("role")?.Value;
    }
}