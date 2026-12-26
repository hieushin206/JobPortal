using Model;

namespace DAL;

public interface IPhongVanRepository
{
    Task<string> DatLichAsync(PhongVan pv, string maNguoiTao, ThongBaoMoi thongBao);
    Task<string> DoiLichAsync(PhongVan pv, ThongBaoMoi thongBao);
    Task<int> GhiKetQuaAsync(string ma, string ketQua, string nhanXet, ThongBaoMoi thongBao);
    Task<int> HuyAsync(string ma, ThongBaoMoi thongBao);
    Task<PhongVan> LayTheoIdAsync(string ma);
    Task<(List<PhongVan> Items, long Total)> TimKiemAsync(string maNguoiTaoTin, string maNguoiDungUngVien, TimKiemPhongVanRequest r);
}