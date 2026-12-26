using DAL;
using Model;

namespace BLL;

public class ThuMoiBusiness : IThuMoiBusiness
{
    private readonly IThuMoiRepository _thuMoi;
    private readonly IDonUngTuyenRepository _don;

    public ThuMoiBusiness(IThuMoiRepository thuMoi, IDonUngTuyenRepository don)
    {
        _thuMoi = thuMoi;
        _don = don;
    }

    public async Task<ThuMoi> TaoAsync(NguoiHienTai nguoi, TaoThuMoiRequest r)
    {
        YeuCauEmployer(nguoi);

        var don = await _don.LayTheoIdAsync(r.ma_don);
        if (don == null)
            throw AppException.NotFound("Không tìm thấy đơn ứng tuyển.");
        if (don.ma_nguoi_tao_tin != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được gửi offer cho đơn ứng tuyển vào tin của mình.");

        var tm = TaoTuYeuCau("tm-" + Guid.NewGuid().ToString("N"), r);
        if (don.trang_thai != TrangThaiDon.Interview)
            throw AppException.Conflict("Chỉ gửi offer khi đơn đang ở bước Phỏng vấn.");
        tm.ma_don = don.ma_don;

        var thongBao = ThongBaoMoi.Tao(don.ma_nguoi_dung_ung_vien, "Bạn nhận được offer",
            don.ten_cong_ty + " đã gửi offer cho vị trí " + don.tieu_de + ". Hãy vào xem và phản hồi.");

        var ketQua = await _thuMoi.TaoAsync(tm, nguoi.ma_nguoi_dung, thongBao);
        switch (ketQua)
        {
            case "OK":
                return await LayAsync(tm.ma_thu_moi);
            case "DA_CO_OFFER":
                throw AppException.Conflict("Đơn này đã có một offer đang chờ phản hồi.");
            default:   // DON_KHONG_HOP_LE: đơn vừa bị đổi trạng thái giữa lúc gửi offer
                throw AppException.Conflict("Đơn ứng tuyển không còn ở bước Phỏng vấn.");
        }
    }

    public async Task<ThuMoi> CapNhatAsync(NguoiHienTai nguoi, string ma, CapNhatThuMoiRequest r)
    {
        YeuCauEmployer(nguoi);
        var cu = await LayCuaToiAsync(nguoi, ma);
        if (cu.trang_thai != TrangThaiThuMoi.Sent)
            throw AppException.Conflict("Chỉ sửa được offer đang chờ phản hồi.");

        var moi = TaoTuYeuCau(ma, r);
        var thongBao = ThongBaoMoi.Tao(cu.ma_nguoi_dung_ung_vien, "Offer được cập nhật",
            "Nội dung offer vị trí " + cu.tieu_de + " vừa được cập nhật.");

        var soDong = await _thuMoi.CapNhatAsync(moi, thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Offer vừa được xử lý. Hãy tải lại và thử lại.");
        return await LayAsync(ma);
    }

    public async Task<ThuMoi> ThuHoiAsync(NguoiHienTai nguoi, string ma)
    {
        YeuCauEmployer(nguoi);
        var tm = await LayCuaToiAsync(nguoi, ma);
        if (tm.trang_thai != TrangThaiThuMoi.Sent)
            throw AppException.Conflict("Chỉ thu hồi được offer đang chờ phản hồi.");

        var thongBao = ThongBaoMoi.Tao(tm.ma_nguoi_dung_ung_vien, "Offer bị thu hồi",
            "Offer vị trí " + tm.tieu_de + " đã bị nhà tuyển dụng thu hồi.");

        var soDong = await _thuMoi.ThuHoiAsync(ma, thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Offer vừa được xử lý. Hãy tải lại và thử lại.");
        return await LayAsync(ma);
    }

    public async Task<ThuMoi> PhanHoiAsync(NguoiHienTai nguoi, string ma, PhanHoiThuMoiRequest r)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Applicant)
            throw AppException.Forbidden("Chỉ tài khoản Ứng viên (Applicant) mới phản hồi offer.");

        var tm = await LayAsync(ma);
        if (tm.ma_nguoi_dung_ung_vien != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được phản hồi offer gửi cho mình.");
        if (tm.trang_thai != TrangThaiThuMoi.Sent)
            throw AppException.Conflict("Offer này đã được xử lý.");
        if (tm.han_phan_hoi.HasValue && DaQuaHan(tm.han_phan_hoi.Value))
            throw AppException.BadRequest("Offer đã hết hạn phản hồi.");

        var chapNhan = r.chap_nhan.Value;
        var trangThaiThuMoi = chapNhan ? TrangThaiThuMoi.Accepted : TrangThaiThuMoi.Rejected;
        var trangThaiDon = chapNhan ? TrangThaiDon.Hired : TrangThaiDon.Rejected;

        var thongBao = ThongBaoMoi.Tao(tm.ma_nguoi_tao_tin,
            chapNhan ? "Ứng viên chấp nhận offer" : "Ứng viên từ chối offer",
            tm.ho_ten_ung_vien + (chapNhan ? " đã chấp nhận" : " đã từ chối") + " offer vị trí " + tm.tieu_de + ".");

        var soDong = await _thuMoi.PhanHoiAsync(ma, trangThaiThuMoi, trangThaiDon, thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Offer không còn ở trạng thái chờ phản hồi (đã xử lý, quá hạn hoặc đơn đã thay đổi).");
        return await LayAsync(ma);
    }

    public async Task<ThuMoi> LayTheoIdAsync(NguoiHienTai nguoi, string ma)
    {
        var tm = await LayAsync(ma);
        var duocXem = nguoi.LaAdmin
                      || (nguoi.vai_tro == VaiTro.Employer && tm.ma_nguoi_tao_tin == nguoi.ma_nguoi_dung)
                      || (nguoi.vai_tro == VaiTro.Applicant && tm.ma_nguoi_dung_ung_vien == nguoi.ma_nguoi_dung);
        if (!duocXem)
            throw AppException.Forbidden("Bạn không có quyền xem offer này.");
        return tm;
    }

    public async Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemThuMoiRequest r)
    {
        r ??= new TimKiemThuMoiRequest();

        // Mỗi vai trò chỉ thấy offer của mình
        string chuTin = null, ungVien = null;
        if (nguoi.vai_tro == VaiTro.Employer) chuTin = nguoi.ma_nguoi_dung;
        else if (nguoi.vai_tro == VaiTro.Applicant) ungVien = nguoi.ma_nguoi_dung;
        else if (!nguoi.LaAdmin) throw AppException.Forbidden("Bạn không có quyền xem offer.");

        var kq = await _thuMoi.TimKiemAsync(chuTin, ungVien, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    // ---------- Hàm dùng chung ----------

    private async Task<ThuMoi> LayAsync(string ma)
    {
        var tm = await _thuMoi.LayTheoIdAsync(ma);
        if (tm == null)
            throw AppException.NotFound("Không tìm thấy offer.");
        return tm;
    }

    private async Task<ThuMoi> LayCuaToiAsync(NguoiHienTai nguoi, string ma)
    {
        var tm = await LayAsync(ma);
        if (tm.ma_nguoi_tao_tin != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được xử lý offer của tin do mình tạo.");
        return tm;
    }

    /// <summary>Kiểm tra nội dung offer rồi tạo đối tượng ThuMoi với thời gian đã chuẩn hoá về UTC.</summary>
    private static ThuMoi TaoTuYeuCau(string ma, CapNhatThuMoiRequest r)
    {
        DateTime? han = null, batDau = null;
        if (r.han_phan_hoi.HasValue)
        {
            han = ChuanHoaUtc(r.han_phan_hoi.Value);
            if (han.Value <= DateTime.UtcNow)
                throw AppException.BadRequest("Hạn phản hồi offer phải ở trong tương lai.");
        }
        if (r.ngay_bat_dau.HasValue)
        {
            batDau = ChuanHoaUtc(r.ngay_bat_dau.Value);
            if (batDau.Value.Date < DateTime.UtcNow.Date)
                throw AppException.BadRequest("Ngày bắt đầu làm việc không được ở trong quá khứ.");
        }

        return new ThuMoi
        {
            ma_thu_moi = ma,
            muc_luong = r.muc_luong,
            ngay_bat_dau = batDau,
            han_phan_hoi = han,
            ghi_chu = InputSanitizer.LamSachHoacNull(r.ghi_chu)
        };
    }

    private static bool DaQuaHan(DateTime han)
    {
        return DateTime.SpecifyKind(han, DateTimeKind.Utc) < DateTime.UtcNow;
    }

    private static DateTime ChuanHoaUtc(DateTime d)
    {
        return d.Kind switch
        {
            DateTimeKind.Utc => d,
            DateTimeKind.Local => d.ToUniversalTime(),
            _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
        };
    }

    private static void YeuCauEmployer(NguoiHienTai nguoi)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ tài khoản Nhà tuyển dụng (Employer) mới quản lý offer.");
    }
}