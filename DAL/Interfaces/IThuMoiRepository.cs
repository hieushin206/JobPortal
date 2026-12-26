using Model;

namespace DAL;

public interface IThuMoiRepository
{
    Task<string> TaoAsync(ThuMoi tm, string maNguoiTao, ThongBaoMoi thongBao);
    Task<int> CapNhatAsync(ThuMoi tm, ThongBaoMoi thongBao);
    Task<int> ThuHoiAsync(string ma, ThongBaoMoi thongBao);
    Task<int> PhanHoiAsync(string ma, string trangThaiThuMoi, string trangThaiDon, ThongBaoMoi thongBao);
    Task<ThuMoi> LayTheoIdAsync(string ma);
    Task<(List<ThuMoi> Items, long Total)> TimKiemAsync(string maNguoiTaoTin, string maNguoiDungUngVien, TimKiemThuMoiRequest r);
}