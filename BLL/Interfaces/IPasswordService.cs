namespace BLL;

public interface IPasswordService
{
    /// <summary>Băm mật khẩu bằng BCrypt để lưu vào cột mat_khau.</summary>
    string Hash(string matKhau);

    /// <summary>So mật khẩu người dùng nhập với chuỗi băm đã lưu.</summary>
    bool Verify(string matKhau, string chuoiBam);
}