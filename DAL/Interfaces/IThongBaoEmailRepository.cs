using Model;

namespace DAL;

public interface IThongBaoEmailRepository
{
    /// <summary>Các thông báo đang chờ gửi email (cũ nhất trước), tối đa soLuong.</summary>
    Task<List<ThongBaoCanGuiEmail>> LayChuaGuiAsync(int soLuong);

    /// <summary>Ghi kết quả một lần thử gửi. trangThai: Sent, Pending (sẽ thử lại) hoặc Failed (bỏ cuộc).</summary>
    Task DanhDauAsync(string maThongBao, string trangThai, string loi);
}