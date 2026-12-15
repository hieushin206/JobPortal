using Model;

namespace BLL;

public interface ITinTuyenDungBusiness
{
    Task<TinTuyenDung> TaoAsync(TaoTinRequest r);
    Task<TinTuyenDung> CapNhatAsync(string ma, TinTuyenDungRequest r);
    Task<TinTuyenDung> LayTheoIdAsync(string ma);
    Task XoaAsync(string ma);
    Task<ResponseModel> TimKiemCongKhaiAsync(TimKiemTinRequest r);
    Task<ResponseModel> TimKiemQuanLyAsync(string maNguoiTao, TimKiemTinRequest r);
}