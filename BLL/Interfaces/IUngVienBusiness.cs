using Model;

namespace BLL;

public interface IUngVienBusiness
{
    Task<UngVien> LayCuaToiAsync(NguoiHienTai nguoi);
    Task<UngVien> LuuAsync(NguoiHienTai nguoi, UngVienRequest r);
}