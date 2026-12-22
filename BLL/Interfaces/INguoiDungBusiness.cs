using Model;

namespace BLL;

public interface INguoiDungBusiness
{
    Task<NguoiDung> DangKyAsync(RegisterRequest r);
    Task<DangNhapResponse> DangNhapAsync(LoginRequest r);
    Task<NguoiDung> LayHoSoAsync(string ma);

    Task<string> QuenMatKhauAsync(string email);
    Task DatLaiMatKhauAsync(string token, string matKhauMoi);
    Task DoiMatKhauAsync(string ma, string matKhauCu, string matKhauMoi);

    // ----- Quản trị người dùng (việc 10.1, chỉ Admin) -----
    Task<ResponseModel> TimKiemAsync(TimKiemNguoiDungRequest r);
    Task DatHoatDongAsync(string maAdmin, string ma, bool dangHoatDong);
    Task XoaAsync(string maAdmin, string ma);
}