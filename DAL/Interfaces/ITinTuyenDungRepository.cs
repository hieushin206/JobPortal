using Model;

namespace DAL;

public interface ITinTuyenDungRepository
{
    Task TaoAsync(TinTuyenDung tin);
    Task<int> CapNhatAsync(TinTuyenDung tin);
    Task<TinTuyenDung> LayTheoIdAsync(string ma);
    Task<int> DatTrangThaiAsync(string ma, string trangThai, string lyDoTuChoi);
    Task<int> XoaMemAsync(string ma);

    /// <summary>Màn hình công khai: chỉ tin Published, còn hạn.</summary>
    Task<(List<TinTuyenDung> Items, long Total)> TimKiemCongKhaiAsync(TimKiemTinRequest r);

    /// <summary>Màn hình quản lý: lọc theo chủ tin và trạng thái.</summary>
    Task<(List<TinTuyenDung> Items, long Total)> TimKiemQuanLyAsync(string maNguoiTao, TimKiemTinRequest r);
    /// <summary>
    /// Chuyển trạng thái có điều kiện: chỉ chuyển khi tin đang đúng trạng thái "từ".
    /// Trả về số dòng đổi (0 nghĩa là tin không còn ở trạng thái đó, ví dụ vừa bị người khác đổi).
    /// </summary>
    Task<int> ChuyenTrangThaiAsync(string ma, string tuTrangThai, string denTrangThai, string lyDoTuChoi);
}