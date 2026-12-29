using Model;

namespace DAL;

public interface IThongBaoRepository
{
    Task<(List<ThongBao> Items, long Total)> TimKiemAsync(string maNguoiDung, TimKiemThongBaoRequest r);

    Task<int> DemChuaDocAsync(string maNguoiDung);

    /// <summary>Số dòng bị tác động: 1 nếu thông báo có và thuộc người này, 0 nếu không.</summary>
    Task<int> DanhDauDaDocAsync(string maNguoiDung, string maThongBao);

    /// <summary>Số thông báo vừa được đánh dấu đã đọc.</summary>
    Task<int> DanhDauTatCaAsync(string maNguoiDung);
}