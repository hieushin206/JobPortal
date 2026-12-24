using DAL;
using Model;

namespace BLL;

public class UngVienBusiness : IUngVienBusiness
{
    private readonly IUngVienRepository _ungVien;

    public UngVienBusiness(IUngVienRepository ungVien)
    {
        _ungVien = ungVien;
    }

    public async Task<UngVien> LayCuaToiAsync(NguoiHienTai nguoi)
    {
        YeuCauUngVien(nguoi);
        var uv = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (uv == null)
            throw AppException.NotFound("Bạn chưa có hồ sơ ứng viên.");
        return uv;
    }

    public async Task<UngVien> LuuAsync(NguoiHienTai nguoi, UngVienRequest r)
    {
        YeuCauUngVien(nguoi);

        var hoTen = InputSanitizer.LamSach(r.ho_ten);
        if (hoTen.Length == 0)
            throw AppException.BadRequest("Họ tên không hợp lệ.");

        var hienCo = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        var uv = new UngVien
        {
            // Hồ sơ luôn gắn với người đang đăng nhập, không nhận mã người dùng từ client
            ma_ung_vien = hienCo != null ? hienCo.ma_ung_vien : "uv-" + Guid.NewGuid().ToString("N"),
            ma_nguoi_dung = nguoi.ma_nguoi_dung,
            ho_ten = hoTen,
            so_dien_thoai = InputSanitizer.LamSachHoacNull(r.so_dien_thoai),
            dia_chi = InputSanitizer.LamSachHoacNull(r.dia_chi),
            tieu_de_ho_so = InputSanitizer.LamSachHoacNull(r.tieu_de_ho_so),
            ky_nang = ChuanHoaKyNang(r.ky_nang),
            so_nam_kinh_nghiem = r.so_nam_kinh_nghiem,
            dia_diem_mong_muon = InputSanitizer.LamSachHoacNull(r.dia_diem_mong_muon),
            luong_mong_muon = r.luong_mong_muon,
            gioi_thieu = InputSanitizer.LamSachHoacNull(r.gioi_thieu)
        };

        await _ungVien.LuuAsync(uv);
        return await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
    }

    /// <summary>Tách theo dấu phẩy, cắt khoảng trắng, bỏ mục rỗng và trùng (không phân biệt hoa thường).</summary>
    private static string ChuanHoaKyNang(string kyNang)
    {
        var sach = InputSanitizer.LamSach(kyNang);
        if (sach.Length == 0) return null;

        var ds = sach.Split(',')
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        var ketQua = string.Join(",", ds);
        return ketQua.Length == 0 ? null : ketQua;
    }

    private static void YeuCauUngVien(NguoiHienTai nguoi)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Applicant)
            throw AppException.Forbidden("Chỉ tài khoản Ứng viên (Applicant) mới có hồ sơ ứng viên.");
    }
}