using Model;

namespace BLL;

public interface IPdfBusiness
{
    /// <summary>Thư mời nhận việc. Quyền xem như API xem offer. Offer đã thu hồi thì từ chối.</summary>
    Task<TepXuat> ThuMoiAsync(NguoiHienTai nguoi, string maThuMoi);

    /// <summary>Phiếu lịch phỏng vấn. Quyền xem như API xem lịch phỏng vấn. Buổi đã huỷ thì từ chối.</summary>
    Task<TepXuat> PhieuPhongVanAsync(NguoiHienTai nguoi, string maPhongVan);

    /// <summary>Báo cáo tổng hợp. Employer: dữ liệu của mình. Admin: toàn hệ thống.</summary>
    Task<TepXuat> BaoCaoAsync(NguoiHienTai nguoi);
}