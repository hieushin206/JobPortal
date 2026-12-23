using Model;

namespace BLL;

public interface ITinTuyenDungBusiness
{
    Task<TinTuyenDung> TaoAsync(NguoiHienTai nguoi, TinTuyenDungRequest r);
    Task<TinTuyenDung> CapNhatAsync(NguoiHienTai nguoi, string ma, TinTuyenDungRequest r);
    Task<TinTuyenDung> LayTheoIdAsync(NguoiHienTai nguoi, string ma);
    Task XoaAsync(NguoiHienTai nguoi, string ma);
    Task<ResponseModel> TimKiemCongKhaiAsync(TimKiemTinRequest r);
    Task<ResponseModel> TimKiemQuanLyAsync(NguoiHienTai nguoi, string maNguoiTaoLoc, TimKiemTinRequest r);
}