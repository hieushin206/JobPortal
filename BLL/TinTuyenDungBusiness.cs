using DAL;
using Model;

namespace BLL;

public class TinTuyenDungBusiness : ITinTuyenDungBusiness
{
    private readonly ITinTuyenDungRepository _tin;
    private readonly ICongTyRepository _congTy;

    public TinTuyenDungBusiness(ITinTuyenDungRepository tin, ICongTyRepository congTy)
    {
        _tin = tin;
        _congTy = congTy;
    }

    public async Task<TinTuyenDung> TaoAsync(NguoiHienTai nguoi, TinTuyenDungRequest r)
    {
        var cty = await _congTy.LayTheoIdAsync(r.ma_cong_ty);
        if (cty == null)
            throw AppException.NotFound("Không tìm thấy công ty.");
        if (cty.ma_chu_so_huu != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được đăng tin cho công ty của mình.");

        KiemTra(r);

        var tin = new TinTuyenDung
        {
            ma_tin = "j-" + Guid.NewGuid().ToString("N"),
            ma_nguoi_tao = nguoi.ma_nguoi_dung,   // lấy từ token, không nhận từ client
            trang_thai = TrangThaiTin.Draft
        };
        GanDuLieu(tin, r);

        await _tin.TaoAsync(tin);
        return await _tin.LayTheoIdAsync(tin.ma_tin);
    }

    public async Task<TinTuyenDung> CapNhatAsync(NguoiHienTai nguoi, string ma, TinTuyenDungRequest r)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        // Kiểm tra quyền sở hữu trước mọi kiểm tra khác để người lạ không dò được trạng thái tin.
        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, tin.ma_nguoi_tao, "Bạn chỉ được sửa tin của mình.");

        if (tin.trang_thai == TrangThaiTin.Closed)
            throw AppException.Conflict("Tin đã đóng, không thể chỉnh sửa.");

        if (r.ma_cong_ty != tin.ma_cong_ty)
        {
            var cty = await _congTy.LayTheoIdAsync(r.ma_cong_ty);
            if (cty == null)
                throw AppException.NotFound("Không tìm thấy công ty.");
            if (cty.ma_chu_so_huu != tin.ma_nguoi_tao)
                throw AppException.Forbidden("Công ty không thuộc chủ tin tuyển dụng.");
        }

        KiemTra(r);
        GanDuLieu(tin, r);


        if (await _tin.CapNhatAsync(tin) == 0)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        return await _tin.LayTheoIdAsync(ma);
    }

    public async Task<TinTuyenDung> LayTheoIdAsync(NguoiHienTai nguoi, string ma)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        // Tin chưa đăng (Draft, Pending, Rejected, Closed) chỉ chủ tin và Admin được xem.
        // Người khác nhận 404 như thể tin không tồn tại, để không lộ sự tồn tại của tin.
        if (tin.trang_thai != TrangThaiTin.Published
            && !PhanQuyen.LaChuSoHuuHoacAdmin(nguoi, tin.ma_nguoi_tao))
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        return tin;
    }

    public async Task XoaAsync(NguoiHienTai nguoi, string ma)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, tin.ma_nguoi_tao, "Bạn chỉ được xoá tin của mình.");

        if (await _tin.XoaMemAsync(ma) == 0)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
    }

    public async Task<ResponseModel> TimKiemCongKhaiAsync(TimKiemTinRequest r)
    {
        var kq = await _tin.TimKiemCongKhaiAsync(r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public async Task<ResponseModel> TimKiemQuanLyAsync(NguoiHienTai nguoi, string maNguoiTaoLoc, TimKiemTinRequest r)
    {
        string maNguoiTao;
        if (nguoi.LaAdmin)
        {
            maNguoiTao = maNguoiTaoLoc;   // Admin: lọc theo người tạo tuỳ ý, để trống là xem tất cả
        }
        else
        {
            // Employer: chỉ được xem tin của chính mình. Cố xem tin của người khác thì bị từ chối.
            if (!string.IsNullOrWhiteSpace(maNguoiTaoLoc) && maNguoiTaoLoc != nguoi.ma_nguoi_dung)
                throw AppException.Forbidden("Bạn chỉ được xem tin của mình.");
            maNguoiTao = nguoi.ma_nguoi_dung;
        }

        var kq = await _tin.TimKiemQuanLyAsync(maNguoiTao, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }
    /// <summary>Gửi duyệt: Draft hoặc Rejected sang Pending. Chủ tin hoặc Admin.</summary>
    public async Task<TinTuyenDung> GuiDuyetAsync(NguoiHienTai nguoi, string ma)
    {
        var tin = await LayTinAsync(ma);

        // Kiểm tra quyền sở hữu trước trạng thái để người lạ không dò được trạng thái tin
        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, tin.ma_nguoi_tao, "Bạn chỉ được gửi duyệt tin của mình.");

        if (tin.trang_thai != TrangThaiTin.Draft && tin.trang_thai != TrangThaiTin.Rejected)
            throw AppException.Conflict("Chỉ tin ở trạng thái Nháp hoặc Bị từ chối mới được gửi duyệt.");
        if (DaQuaHan(tin))
            throw AppException.BadRequest("Hạn nộp hồ sơ đã qua. Hãy cập nhật hạn nộp trước khi gửi duyệt.");
        if (await _congTy.LayTheoIdAsync(tin.ma_cong_ty) == null)
            throw AppException.BadRequest("Công ty của tin này không còn tồn tại.");

        return await ChuyenAsync(ma, tin.trang_thai, TrangThaiTin.Pending, null);
    }

    /// <summary>Duyệt: Pending sang Published. Chỉ Admin.</summary>
    public async Task<TinTuyenDung> DuyetAsync(NguoiHienTai nguoi, string ma)
    {
        YeuCauAdmin(nguoi);
        var tin = await LayTinAsync(ma);

        if (tin.trang_thai != TrangThaiTin.Pending)
            throw AppException.Conflict("Chỉ duyệt được tin đang chờ duyệt.");
        if (DaQuaHan(tin))
            throw AppException.Conflict("Tin đã quá hạn nộp hồ sơ nên không thể duyệt.");

        return await ChuyenAsync(ma, TrangThaiTin.Pending, TrangThaiTin.Published, null);
    }

    /// <summary>Từ chối: Pending sang Rejected, bắt buộc có lý do. Chỉ Admin.</summary>
    public async Task<TinTuyenDung> TuChoiAsync(NguoiHienTai nguoi, string ma, string lyDo)
    {
        YeuCauAdmin(nguoi);

        var lyDoSach = InputSanitizer.LamSach(lyDo);
        if (lyDoSach.Length == 0)
            throw AppException.BadRequest("Vui lòng nhập lý do từ chối.");

        var tin = await LayTinAsync(ma);
        if (tin.trang_thai != TrangThaiTin.Pending)
            throw AppException.Conflict("Chỉ từ chối được tin đang chờ duyệt.");

        return await ChuyenAsync(ma, TrangThaiTin.Pending, TrangThaiTin.Rejected, lyDoSach);
    }

    /// <summary>Đóng tin: Published sang Closed. Chủ tin hoặc Admin.</summary>
    public async Task<TinTuyenDung> DongAsync(NguoiHienTai nguoi, string ma)
    {
        var tin = await LayTinAsync(ma);
        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, tin.ma_nguoi_tao, "Bạn chỉ được đóng tin của mình.");

        if (tin.trang_thai != TrangThaiTin.Published)
            throw AppException.Conflict("Chỉ đóng được tin đang đăng công khai.");

        return await ChuyenAsync(ma, TrangThaiTin.Published, TrangThaiTin.Closed, null);
    }

    private async Task<TinTuyenDung> LayTinAsync(string ma)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
        return tin;
    }

    /// <summary>Chuyển trạng thái nguyên tử: nếu tin đã bị người khác đổi trong lúc này thì báo 409.</summary>
    private async Task<TinTuyenDung> ChuyenAsync(string ma, string tu, string den, string lyDo)
    {
        if (await _tin.ChuyenTrangThaiAsync(ma, tu, den, lyDo) == 0)
            throw AppException.Conflict("Trạng thái tin vừa được thay đổi bởi người khác. Hãy tải lại rồi thử lại.");
        return await _tin.LayTheoIdAsync(ma);
    }

    private static void YeuCauAdmin(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.LaAdmin)
            throw AppException.Forbidden("Chỉ Admin mới được thực hiện thao tác này.");
    }

    // han_nop được lưu theo giờ UTC nhưng đọc từ CSDL ra có Kind là Unspecified,
    // nên phải gán Kind = Utc, không dùng ToUniversalTime() (sẽ hiểu nhầm là giờ máy).
    private static bool DaQuaHan(TinTuyenDung tin)
    {
        return tin.han_nop.HasValue
            && DateTime.SpecifyKind(tin.han_nop.Value, DateTimeKind.Utc) <= DateTime.UtcNow;
    }
    private static void KiemTra(TinTuyenDungRequest r)
    {
        if (r.luong_toi_thieu.HasValue && r.luong_toi_da.HasValue && r.luong_toi_thieu > r.luong_toi_da)
            throw AppException.BadRequest("Mức lương tối thiểu không được lớn hơn mức lương tối đa.");
        if (r.han_nop.HasValue && r.han_nop.Value.ToUniversalTime() <= DateTime.UtcNow)
            throw AppException.BadRequest("Hạn nộp hồ sơ phải ở trong tương lai.");
    }

    private static void GanDuLieu(TinTuyenDung tin, TinTuyenDungRequest r)
    {
        tin.ma_cong_ty = r.ma_cong_ty;
        tin.tieu_de = InputSanitizer.LamSach(r.tieu_de);
        tin.mo_ta = InputSanitizer.LamSach(r.mo_ta);
        if (tin.tieu_de.Length == 0 || tin.mo_ta.Length == 0)
            throw AppException.BadRequest("Tiêu đề và mô tả công việc không được để trống.");

        tin.yeu_cau = Chuan(r.yeu_cau);
        tin.ky_nang = Chuan(r.ky_nang);
        tin.dia_diem = Chuan(r.dia_diem);
        tin.loai_hinh = Chuan(r.loai_hinh);
        tin.luong_toi_thieu = r.luong_toi_thieu;
        tin.luong_toi_da = r.luong_toi_da;
        tin.han_nop = r.han_nop.HasValue ? r.han_nop.Value.ToUniversalTime() : null;
    }

    private static string Chuan(string s)
    {
        return InputSanitizer.LamSachHoacNull(s);
    }
}