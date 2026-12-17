using Model;

namespace BLL;

public interface INguoiDungBusiness
{
    Task<NguoiDung> DangKyAsync(RegisterRequest r);
    Task<NguoiDung> DangNhapAsync(LoginRequest r);
}