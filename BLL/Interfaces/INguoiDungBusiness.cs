using Model;

namespace BLL;

public interface INguoiDungBusiness
{
    Task<NguoiDung> DangKyAsync(RegisterRequest r);
    Task<DangNhapResponse> DangNhapAsync(LoginRequest r);
    Task<NguoiDung> LayHoSoAsync(string ma);
}