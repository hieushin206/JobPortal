using Model;

namespace BLL;

public interface IThuMoiBusiness
{
    Task<ThuMoi> TaoAsync(NguoiHienTai nguoi, TaoThuMoiRequest r);
    Task<ThuMoi> CapNhatAsync(NguoiHienTai nguoi, string ma, CapNhatThuMoiRequest r);
    Task<ThuMoi> ThuHoiAsync(NguoiHienTai nguoi, string ma);
    Task<ThuMoi> PhanHoiAsync(NguoiHienTai nguoi, string ma, PhanHoiThuMoiRequest r);
    Task<ThuMoi> LayTheoIdAsync(NguoiHienTai nguoi, string ma);
    Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemThuMoiRequest r);
}