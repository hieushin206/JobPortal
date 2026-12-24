using Model;

namespace DAL;

public interface IUngVienRepository
{
    Task<UngVien> LayTheoNguoiDungAsync(string maNguoiDung);

    /// <summary>Tạo mới hoặc cập nhật hồ sơ của người dùng (mỗi người một hồ sơ).</summary>
    Task LuuAsync(UngVien ungVien);
}