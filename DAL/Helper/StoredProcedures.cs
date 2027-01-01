namespace DAL.Helper;

/// <summary>Tên Stored Procedure gom một chỗ, tránh gõ sai chuỗi rải rác.</summary>
public static class StoredProcedures
{
    // Hệ thống
    public const string HeThongPing = "usp_he_thong_ping";

    // nguoi_dung
    public const string NguoiDungTao = "usp_nguoi_dung_tao";
    public const string NguoiDungLayTheoDangNhap = "usp_nguoi_dung_lay_theo_dang_nhap";
    public const string NguoiDungLayTheoEmail = "usp_nguoi_dung_lay_theo_email";
    public const string NguoiDungLayTheoId = "usp_nguoi_dung_lay_theo_id";
    public const string NguoiDungCapNhatHoSo = "usp_nguoi_dung_cap_nhat_ho_so";
    public const string NguoiDungDoiMatKhau = "usp_nguoi_dung_doi_mat_khau";
    public const string NguoiDungDatHoatDong = "usp_nguoi_dung_dat_hoat_dong";
    public const string NguoiDungXoaMem = "usp_nguoi_dung_xoa_mem";
    public const string NguoiDungTimKiem = "usp_nguoi_dung_tim_kiem";

    // cong_ty
    public const string CongTyTao = "usp_cong_ty_tao";
    public const string CongTyCapNhat = "usp_cong_ty_cap_nhat";
    public const string CongTyLayTheoId = "usp_cong_ty_lay_theo_id";
    public const string CongTyXoaMem = "usp_cong_ty_xoa_mem";
    public const string CongTyTimKiem = "usp_cong_ty_tim_kiem";

    // tin_tuyen_dung
    public const string TinTuyenDungTao = "usp_tin_tuyen_dung_tao";
    public const string TinTuyenDungCapNhat = "usp_tin_tuyen_dung_cap_nhat";
    public const string TinTuyenDungLayTheoId = "usp_tin_tuyen_dung_lay_theo_id";
    public const string TinTuyenDungDatTrangThai = "usp_tin_tuyen_dung_dat_trang_thai";
    public const string TinTuyenDungChuyenTrangThai = "usp_tin_tuyen_dung_chuyen_trang_thai";
    public const string TinTuyenDungXoaMem = "usp_tin_tuyen_dung_xoa_mem";
    public const string TinTuyenDungTimKiem = "usp_tin_tuyen_dung_tim_kiem";

    // ----- Dat lai mat khau (viec 9.3) -----
    public const string DatLaiMatKhauTao = "usp_dat_lai_mat_khau_tao";
    public const string DatLaiMatKhauHoanTat = "usp_dat_lai_mat_khau_hoan_tat";

    // ung_vien
    public const string UngVienLayTheoNguoiDung = "usp_ung_vien_lay_theo_nguoi_dung";
    public const string UngVienLuu = "usp_ung_vien_luu";

    // ho_so_cv
    public const string HoSoCvTao = "usp_ho_so_cv_tao";
    public const string HoSoCvDem = "usp_ho_so_cv_dem";
    public const string HoSoCvLietKe = "usp_ho_so_cv_liet_ke";
    public const string HoSoCvLayTheoId = "usp_ho_so_cv_lay_theo_id";
    public const string HoSoCvXoaMem = "usp_ho_so_cv_xoa_mem";
    public const string HoSoCvNhaTuyenDungXemDuoc = "usp_ho_so_cv_nha_tuyen_dung_xem_duoc";

    // don_ung_tuyen
    public const string DonUngTuyenNop = "usp_don_ung_tuyen_nop";
    public const string DonUngTuyenLayTheoId = "usp_don_ung_tuyen_lay_theo_id";
    public const string DonUngTuyenTimKiemCuaToi = "usp_don_ung_tuyen_tim_kiem_cua_toi";
    public const string DonUngTuyenTimKiemQuanLy = "usp_don_ung_tuyen_tim_kiem_quan_ly";
    public const string DonUngTuyenChuyenTrangThai = "usp_don_ung_tuyen_chuyen_trang_thai";

    // phong_van
    public const string PhongVanDatLich = "usp_phong_van_dat_lich";
    public const string PhongVanDoiLich = "usp_phong_van_doi_lich";
    public const string PhongVanGhiKetQua = "usp_phong_van_ghi_ket_qua";
    public const string PhongVanHuy = "usp_phong_van_huy";
    public const string PhongVanLayTheoId = "usp_phong_van_lay_theo_id";
    public const string PhongVanTimKiem = "usp_phong_van_tim_kiem";

    // thu_moi_lam_viec
    public const string ThuMoiTao = "usp_thu_moi_tao";
    public const string ThuMoiCapNhat = "usp_thu_moi_cap_nhat";
    public const string ThuMoiThuHoi = "usp_thu_moi_thu_hoi";
    public const string ThuMoiPhanHoi = "usp_thu_moi_phan_hoi";
    public const string ThuMoiLayTheoId = "usp_thu_moi_lay_theo_id";
    public const string ThuMoiTimKiem = "usp_thu_moi_tim_kiem";

    // gợi ý việc làm
    public const string TinTuyenDungGoiY = "usp_tin_tuyen_dung_goi_y";

    // thong_bao
    public const string ThongBaoTimKiem = "usp_thong_bao_tim_kiem";
    public const string ThongBaoDemChuaDoc = "usp_thong_bao_dem_chua_doc";
    public const string ThongBaoDanhDauDaDoc = "usp_thong_bao_danh_dau_da_doc";
    public const string ThongBaoDanhDauTatCa = "usp_thong_bao_danh_dau_tat_ca";

    public const string NhatKyGhi = "usp_nhat_ky_ghi";
    public const string NhatKyTimKiem = "usp_nhat_ky_tim_kiem";
    public const string PhienBanGhi = "usp_phien_ban_ghi";
    public const string PhienBanLietKe = "usp_phien_ban_liet_ke";
    public const string TinTuyenDungKhoiPhuc = "usp_tin_tuyen_dung_khoi_phuc";

    public const string TinTuyenDungXuat = "usp_tin_tuyen_dung_xuat";
    public const string DonUngTuyenXuat = "usp_don_ung_tuyen_xuat";

    // báo cáo
    public const string BaoCaoTongQuan = "usp_bao_cao_tong_quan";
    public const string BaoCaoPipeline = "usp_bao_cao_pipeline";

    public const string BaoCaoTheoThang = "usp_bao_cao_theo_thang";

    // danh mục
    public const string DanhMucKyNang = "usp_danh_muc_ky_nang";
    public const string DanhMucDiaDiem = "usp_danh_muc_dia_diem";

    // gửi email thông báo
    public const string ThongBaoLayChuaGuiEmail = "usp_thong_bao_lay_chua_gui_email";
    public const string ThongBaoDanhDauEmail = "usp_thong_bao_danh_dau_email";
}