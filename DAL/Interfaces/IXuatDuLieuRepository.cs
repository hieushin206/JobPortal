using Model;

namespace DAL;

public interface IXuatDuLieuRepository
{
    Task<List<TinTuyenDung>> LietKeTinAsync(string maNguoiTao);
    Task<List<DongXuatDon>> LietKeDonAsync(string maNguoiTao);
}