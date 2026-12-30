using Model;

namespace BLL;

public interface INhatKyBusiness
{
    Task GhiAsync(string maNguoiDung, string hanhDong, string doiTuong, string maDoiTuong, object chiTiet, string diaChiIp);
    Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemNhatKyRequest r);
}