using Model;

namespace DAL;

public interface INhatKyRepository
{
    Task GhiAsync(string maNguoiDung, string hanhDong, string doiTuong, string maDoiTuong, string chiTiet, string diaChiIp);
    Task<(List<NhatKyKiemToan> Items, long Total)> TimKiemAsync(TimKiemNhatKyRequest r);
}