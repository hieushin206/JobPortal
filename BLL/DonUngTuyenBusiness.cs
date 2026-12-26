using DAL;
using Model;

namespace BLL;

public class DonUngTuyenBusiness : IDonUngTuyenBusiness
{
    private readonly IDonUngTuyenRepository _don;
    private readonly ITinTuyenDungRepository _tin;
    private readonly IUngVienRepository _ungVien;
    private readonly IHoSoCvRepository _cv;

    public DonUngTuyenBusiness(IDonUngTuyenRepository don, ITinTuyenDungRepository tin,
        IUngVienRepository ungVien, IHoSoCvRepository cv)
    {
        _don = don;
        _tin = tin;
        _ungVien = ungVien;
        _cv = cv;
    }

    public async Task<DonUngTuyen> NopAsync(NguoiHienTai nguoi, NopDonRequest r)
    {
        YeuCauVaiTro(nguoi, VaiTro.Applicant, "Chỉ tài khoản Ứng viên (Applicant) mới nộp được đơn ứng tuyển.");

        var uv = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (uv == null)
            throw AppException.BadRequest("Hãy hoàn thiện hồ sơ ứng viên trước khi ứng tuyển.");

        // Các kiểm tra dưới đây chỉ để báo lỗi rõ ràng và sớm. Bản kiểm tra có giá trị cuối cùng nằm trong thủ tục SQL.
        var tin = await _tin.LayTheoIdAsync(r.ma_tin);
        if (tin == null || tin.trang_thai == TrangThaiTin.Draft || tin.trang_thai == TrangThaiTin.Pending
            || tin.trang_thai == TrangThaiTin.Rejected)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");   // tin chưa đăng thì coi như không tồn tại
        if (tin.trang_thai != TrangThaiTin.Published || DaQuaHan(tin))
            throw AppException.BadRequest("Tin tuyển dụng này không còn nhận hồ sơ.");

        var cv = await _cv.LayTheoIdAsync(r.ma_cv);
        if (cv == null || cv.da_xoa)
            throw AppException.NotFound("Không tìm thấy CV.");
        if (cv.ma_ung_vien != uv.ma_ung_vien)
            throw AppException.Forbidden("CV không thuộc về bạn.");

        var don = new DonUngTuyen
        {
            ma_don = "don-" + Guid.NewGuid().ToString("N"),
            ma_tin = tin.ma_tin,
            ma_ung_vien = uv.ma_ung_vien,
            ma_cv = cv.ma_cv,
            thu_xin_viec = InputSanitizer.LamSachHoacNull(r.thu_xin_viec)
        };
        var thongBao = ThongBaoMoi.Tao(tin.ma_nguoi_tao, "Có hồ sơ ứng tuyển mới",
            uv.ho_ten + " vừa ứng tuyển vị trí " + tin.tieu_de);

        var ketQua = await _don.NopAsync(don, thongBao);
        switch (ketQua)
        {
            case "OK":
                return await LayVaAnGhiChuAsync(nguoi, don.ma_don);
            case "DA_NOP":
                throw AppException.Conflict("Bạn đã ứng tuyển vị trí này rồi.");
            case "CV_KHONG_HOP_LE":
                throw AppException.BadRequest("CV không hợp lệ hoặc đã bị xoá.");
            default:   // TIN_KHONG_NHAN: tin vừa bị đóng hoặc hết hạn giữa lúc nộp
                throw AppException.BadRequest("Tin tuyển dụng này không còn nhận hồ sơ.");
        }
    }

    public async Task<DonUngTuyen> LayTheoIdAsync(NguoiHienTai nguoi, string ma)
    {
        var don = await LayDonAsync(ma);
        var duocXem = nguoi.LaAdmin
                      || (nguoi.vai_tro == VaiTro.Applicant && don.ma_nguoi_dung_ung_vien == nguoi.ma_nguoi_dung)
                      || (nguoi.vai_tro == VaiTro.Employer && don.ma_nguoi_tao_tin == nguoi.ma_nguoi_dung);
        if (!duocXem)
            throw AppException.Forbidden("Bạn không có quyền xem đơn ứng tuyển này.");
        return AnGhiChuNeuLaUngVien(nguoi, don);
    }

    public async Task<ResponseModel> TimKiemCuaToiAsync(NguoiHienTai nguoi, TimKiemDonRequest r)
    {
        YeuCauVaiTro(nguoi, VaiTro.Applicant, "Chỉ tài khoản Ứng viên (Applicant) mới xem được đơn đã nộp của mình.");
        r ??= new TimKiemDonRequest();

        var uv = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (uv == null)
            return PhanTrang.Tao(new List<DonUngTuyen>(), 0, r.page, r.pageSize);

        var kq = await _don.TimKiemCuaToiAsync(uv.ma_ung_vien, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public async Task<ResponseModel> TimKiemQuanLyAsync(NguoiHienTai nguoi, TimKiemDonRequest r)
    {
        if (nguoi == null || (!nguoi.LaAdmin && nguoi.vai_tro != VaiTro.Employer))
            throw AppException.Forbidden("Chỉ Nhà tuyển dụng hoặc Admin mới xem được danh sách đơn ứng tuyển.");
        r ??= new TimKiemDonRequest();
        r.tu_khoa = InputSanitizer.LamSachHoacNull(r.tu_khoa);

        // Employer chỉ thấy đơn vào tin của mình; Admin (null) thấy tất cả
        var chuTin = nguoi.LaAdmin ? null : nguoi.ma_nguoi_dung;
        var kq = await _don.TimKiemQuanLyAsync(chuTin, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public async Task<DonUngTuyen> CapNhatTrangThaiAsync(NguoiHienTai nguoi, string ma, CapNhatTrangThaiDonRequest r)
    {
        var don = await LayDonAsync(ma);

        // Kiểm tra quyền sở hữu trước để người lạ không dò được trạng thái đơn
        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, don.ma_nguoi_tao_tin, "Bạn chỉ được xử lý đơn ứng tuyển vào tin của mình.");

        var den = r.trang_thai.Trim();
        if (!TrangThaiDon.ChoPhepChuyen(don.trang_thai, den))
            throw AppException.Conflict("Không thể chuyển đơn từ " + don.trang_thai + " sang " + den + ".");

        var thongBao = ThongBaoMoi.Tao(don.ma_nguoi_dung_ung_vien, "Cập nhật hồ sơ ứng tuyển",
            "Hồ sơ ứng tuyển vị trí " + don.tieu_de + " đã chuyển sang trạng thái: " + TrangThaiDon.Nhan(den) + ".");

        var soDong = await _don.ChuyenTrangThaiAsync(ma, don.trang_thai, den,
            InputSanitizer.LamSachHoacNull(r.ghi_chu), thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Đơn vừa được người khác thay đổi. Hãy tải lại và thử lại.");

        return await LayVaAnGhiChuAsync(nguoi, ma);
    }

    public async Task<DonUngTuyen> RutAsync(NguoiHienTai nguoi, string ma)
    {
        YeuCauVaiTro(nguoi, VaiTro.Applicant, "Chỉ tài khoản Ứng viên (Applicant) mới rút được đơn.");
        var don = await LayDonAsync(ma);
        if (don.ma_nguoi_dung_ung_vien != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được rút đơn của chính mình.");
        if (!TrangThaiDon.ChoPhepChuyen(don.trang_thai, TrangThaiDon.Withdrawn))
            throw AppException.Conflict("Đơn đã kết thúc (" + don.trang_thai + "), không thể rút.");

        var thongBao = ThongBaoMoi.Tao(don.ma_nguoi_tao_tin, "Ứng viên rút hồ sơ",
            don.ho_ten_ung_vien + " đã rút hồ sơ ứng tuyển vị trí " + don.tieu_de + ".");

        var soDong = await _don.ChuyenTrangThaiAsync(ma, don.trang_thai, TrangThaiDon.Withdrawn, null, thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Đơn vừa được người khác thay đổi. Hãy tải lại và thử lại.");

        return await LayVaAnGhiChuAsync(nguoi, ma);
    }

    // ---------- Hàm dùng chung ----------

    private async Task<DonUngTuyen> LayDonAsync(string ma)
    {
        var don = await _don.LayTheoIdAsync(ma);
        if (don == null)
            throw AppException.NotFound("Không tìm thấy đơn ứng tuyển.");
        return don;
    }

    private async Task<DonUngTuyen> LayVaAnGhiChuAsync(NguoiHienTai nguoi, string ma)
    {
        return AnGhiChuNeuLaUngVien(nguoi, await LayDonAsync(ma));
    }

    /// <summary>Ghi chú nội bộ của nhà tuyển dụng không được lộ cho ứng viên.</summary>
    private static DonUngTuyen AnGhiChuNeuLaUngVien(NguoiHienTai nguoi, DonUngTuyen don)
    {
        if (nguoi.vai_tro == VaiTro.Applicant)
            don.ghi_chu_nha_tuyen_dung = null;
        return don;
    }

    private static bool DaQuaHan(TinTuyenDung tin)
    {
        return tin.han_nop.HasValue
               && DateTime.SpecifyKind(tin.han_nop.Value, DateTimeKind.Utc) < DateTime.UtcNow;
    }

    private static void YeuCauVaiTro(NguoiHienTai nguoi, string vaiTro, string thongBao)
    {
        if (nguoi == null || nguoi.vai_tro != vaiTro)
            throw AppException.Forbidden(thongBao);
    }
}