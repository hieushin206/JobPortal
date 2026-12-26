using Model;

namespace BLL;

public interface IDonUngTuyenBusiness
{
    Task<DonUngTuyen> NopAsync(NguoiHienTai nguoi, NopDonRequest r);
    Task<DonUngTuyen> LayTheoIdAsync(NguoiHienTai nguoi, string ma);
    Task<ResponseModel> TimKiemCuaToiAsync(NguoiHienTai nguoi, TimKiemDonRequest r);
    Task<ResponseModel> TimKiemQuanLyAsync(NguoiHienTai nguoi, TimKiemDonRequest r);
    Task<DonUngTuyen> CapNhatTrangThaiAsync(NguoiHienTai nguoi, string ma, CapNhatTrangThaiDonRequest r);
    Task<DonUngTuyen> RutAsync(NguoiHienTai nguoi, string ma);
}