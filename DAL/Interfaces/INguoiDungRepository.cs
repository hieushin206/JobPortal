using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model;

namespace DAL;

public interface INguoiDungRepository
{
    Task TaoAsync(NguoiDung nd);
    Task<NguoiDung> LayTheoDangNhapAsync(string dangNhap);   // theo ten_dang_nhap hoặc email, có mat_khau
    Task<NguoiDung> LayTheoEmailAsync(string email);
    Task<NguoiDung> LayTheoIdAsync(string ma);
    Task<int> CapNhatHoSoAsync(string ma, string hoTen, string soDienThoai, string duongDanAnh);
    Task<int> DoiMatKhauAsync(string ma, string matKhau);
    Task<int> DatHoatDongAsync(string ma, bool dangHoatDong);
    Task<int> XoaMemAsync(string ma);
    Task<(List<NguoiDung> Items, long Total)> TimKiemAsync(int page, int pageSize, string tuKhoa, string vaiTro);
    Task TaoTokenDatLaiAsync(string maTokenBam, string maNguoiDung, int soPhut);
    Task<int> DatLaiMatKhauBangTokenAsync(string maTokenBam, string matKhau);
}
