using Model;

namespace DAL;

public interface IDonUngTuyenRepository
{
    /// <summary>
    /// Nộp đơn và ghi thông báo cho nhà tuyển dụng trong một giao dịch.
    /// Trả về OK, TIN_KHONG_NHAN, CV_KHONG_HOP_LE hoặc DA_NOP.
    /// </summary>
    Task<string> NopAsync(DonUngTuyen don, ThongBaoMoi thongBao);

    Task<DonUngTuyen> LayTheoIdAsync(string ma);

    Task<(List<DonUngTuyen> Items, long Total)> TimKiemCuaToiAsync(string maUngVien, TimKiemDonRequest r);

    /// <summary>maNguoiTao = null nghĩa là Admin, xem đơn vào mọi tin.</summary>
    Task<(List<DonUngTuyen> Items, long Total)> TimKiemQuanLyAsync(string maNguoiTao, TimKiemDonRequest r);

    /// <summary>Chỉ đổi khi trạng thái hiện tại đúng bằng tuTrangThai. Trả 0 nếu đơn vừa bị người khác đổi.</summary>
    Task<int> ChuyenTrangThaiAsync(string ma, string tuTrangThai, string denTrangThai, string ghiChu, ThongBaoMoi thongBao);
}