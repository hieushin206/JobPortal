using Model;

namespace BLL;

public interface IPhienBanBusiness
{
    Task<string> ChupAsync(string doiTuong, string maDoiTuong);
    Task GhiAsync(string doiTuong, string maDoiTuong, string duLieuCu, string duLieuMoi, string nguoiSua);
    Task<List<PhienBan>> LietKeAsync(NguoiHienTai nguoi, string doiTuong, string maDoiTuong);
    Task<TinTuyenDung> KhoiPhucTinAsync(NguoiHienTai nguoi, string maTin);
}