using System.Text.Json;
using DAL;
using Model;

namespace BLL;

public static class DoiTuongPhienBan
{
    public const string Tin = "job";
    public const string Offer = "offer";
}

public class PhienBanBusiness : IPhienBanBusiness
{
    private readonly IBanGhiRepository _banGhi;
    private readonly ITinTuyenDungRepository _tin;
    private readonly IThuMoiRepository _thuMoi;

    public PhienBanBusiness(IBanGhiRepository banGhi, ITinTuyenDungRepository tin, IThuMoiRepository thuMoi)
    {
        _banGhi = banGhi;
        _tin = tin;
        _thuMoi = thuMoi;
    }

    public async Task<string> ChupAsync(string doiTuong, string maDoiTuong)
    {
        object ban;
        if (doiTuong == DoiTuongPhienBan.Tin)
            ban = await _tin.LayTheoIdAsync(maDoiTuong);
        else if (doiTuong == DoiTuongPhienBan.Offer)
            ban = await _thuMoi.LayTheoIdAsync(maDoiTuong);
        else
            throw new ArgumentException("Đối tượng phiên bản không hợp lệ: " + doiTuong);

        return ban == null ? null : JsonSerializer.Serialize(ban, ban.GetType());
    }

    public Task GhiAsync(string doiTuong, string maDoiTuong, string duLieuCu, string duLieuMoi, string nguoiSua)
    {
        if (duLieuCu == duLieuMoi)
            return Task.CompletedTask;
        return _banGhi.GhiPhienBanAsync(doiTuong, maDoiTuong, duLieuCu, duLieuMoi, nguoiSua);
    }

    public async Task<List<PhienBan>> LietKeAsync(NguoiHienTai nguoi, string doiTuong, string maDoiTuong)
    {
        if (nguoi.LaAdmin)
            return await _banGhi.LietKePhienBanAsync(doiTuong, maDoiTuong);

        if (nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Bạn không có quyền xem lịch sử thay đổi.");

        string chuSoHuu;
        if (doiTuong == DoiTuongPhienBan.Tin)
            chuSoHuu = (await _tin.LayTheoIdAsync(maDoiTuong))?.ma_nguoi_tao;
        else
            chuSoHuu = (await _thuMoi.LayTheoIdAsync(maDoiTuong))?.ma_nguoi_tao_tin;

        if (chuSoHuu == null || chuSoHuu != nguoi.ma_nguoi_dung)
            throw AppException.NotFound("Không tìm thấy bản ghi.");

        return await _banGhi.LietKePhienBanAsync(doiTuong, maDoiTuong);
    }

    public async Task<TinTuyenDung> KhoiPhucTinAsync(NguoiHienTai nguoi, string maTin)
    {
        if (nguoi == null || !nguoi.LaAdmin)
            throw AppException.Forbidden("Chỉ Admin được khôi phục tin đã xoá.");

        var ketQua = await _banGhi.KhoiPhucTinAsync(maTin);
        switch (ketQua)
        {
            case "OK":
                return await _tin.LayTheoIdAsync(maTin);
            case "KHONG_THAY":
                throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
            case "CHUA_XOA":
                throw AppException.Conflict("Tin này chưa bị xoá nên không cần khôi phục.");
            case "CONG_TY_DA_XOA":
                throw AppException.Conflict("Công ty của tin này đã bị xoá nên chưa thể khôi phục tin.");
            default:
                throw new InvalidOperationException("Kết quả khôi phục không hợp lệ: " + ketQua);
        }
    }
}