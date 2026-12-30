using Model;

namespace DAL;

public interface IBanGhiRepository
{
    Task GhiPhienBanAsync(string doiTuong, string maDoiTuong, string duLieuCu, string duLieuMoi, string nguoiSua);
    Task<List<PhienBan>> LietKePhienBanAsync(string doiTuong, string maDoiTuong);
    Task<string> KhoiPhucTinAsync(string maTin);
}