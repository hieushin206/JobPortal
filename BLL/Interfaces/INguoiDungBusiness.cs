using Model;

namespace BLL;

public interface INguoiDungBusiness
{
    Task<NguoiDung> DangKyAsync(RegisterRequest r);
    Task<DangNhapResponse> DangNhapAsync(LoginRequest r);
    Task<NguoiDung> LayHoSoAsync(string ma);

    /// <summary>Tạo token đặt lại. Trả token gốc nếu email hợp lệ, trả null nếu không có tài khoản (để API vẫn phản hồi như nhau).</summary>
    Task<string> QuenMatKhauAsync(string email);
    Task DatLaiMatKhauAsync(string token, string matKhauMoi);
    Task DoiMatKhauAsync(string ma, string matKhauCu, string matKhauMoi);
}