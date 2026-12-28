using Model;

namespace DAL;

public interface IGoiYViecLamRepository
{
    Task<List<GoiYViecLam>> LayUngCuVienAsync(string maUngVien, int gioiHan);
}