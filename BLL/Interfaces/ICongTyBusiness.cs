using Model;

namespace BLL;

public interface ICongTyBusiness
{
    Task<CongTy> TaoAsync(NguoiHienTai nguoi, CongTyRequest r);
    Task<CongTy> CapNhatAsync(NguoiHienTai nguoi, string ma, CongTyRequest r);
    Task<CongTy> LayTheoIdAsync(string ma);
    Task XoaAsync(NguoiHienTai nguoi, string ma);
    Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemCongTyRequest r);
}