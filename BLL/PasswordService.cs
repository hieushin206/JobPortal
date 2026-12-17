namespace BLL;

/// <summary>
/// Băm mật khẩu bằng BCrypt: mỗi lần băm có "muối" ngẫu nhiên riêng, rất chậm với kẻ dò mật khẩu,
/// và không thể giải ngược ra mật khẩu gốc.
/// </summary>
public class PasswordService : IPasswordService
{
    private const int HeSoLamViec = 11;   // cost: tăng 1 thì chậm gấp đôi

    // Chuỗi băm giả, dùng để việc "tài khoản không tồn tại" cũng tốn thời gian như "sai mật khẩu"
    private static readonly string ChuoiBamGia = BCrypt.Net.BCrypt.HashPassword("mat-khau-gia", HeSoLamViec);

    public string Hash(string matKhau)
    {
        return BCrypt.Net.BCrypt.HashPassword(matKhau, HeSoLamViec);
    }

    public bool Verify(string matKhau, string chuoiBam)
    {
        if (matKhau == null)
            return false;

        if (string.IsNullOrEmpty(chuoiBam))
        {
            BCrypt.Net.BCrypt.Verify(matKhau, ChuoiBamGia);
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(matKhau, chuoiBam);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;   // giá trị trong cột không phải chuỗi BCrypt hợp lệ (ví dụ dữ liệu cũ)
        }
    }
}