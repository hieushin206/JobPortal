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

    public async Task<TinTuyenDung> TaoAsync(TaoTinRequest r)
    {
        var cty = await _congTy.LayTheoIdAsync(r.ma_cong_ty);
        if (cty == null)
            throw AppException.NotFound("Không tìm thấy công ty.");
        if (cty.ma_chu_so_huu != r.ma_nguoi_tao)
            throw AppException.Forbidden("Bạn chỉ được đăng tin cho công ty của mình.");

        KiemTra(r);

        var tin = new TinTuyenDung
        {
            ma_tin = "j-" + Guid.NewGuid().ToString("N"),
            ma_nguoi_tao = r.ma_nguoi_tao,
            trang_thai = TrangThaiTin.Draft
        };
        GanDuLieu(tin, r);

        await _tin.TaoAsync(tin);
        return await _tin.LayTheoIdAsync(tin.ma_tin);
    }

    public async Task<TinTuyenDung> CapNhatAsync(string ma, TinTuyenDungRequest r)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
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

        // Sửa tin đã đăng thì phải được duyệt lại
        if (tin.trang_thai == TrangThaiTin.Published)
            tin.trang_thai = TrangThaiTin.Pending;

        if (await _tin.CapNhatAsync(tin) == 0)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");

        return await _tin.LayTheoIdAsync(ma);
    }

    public async Task<TinTuyenDung> LayTheoIdAsync(string ma)
    {
        var tin = await _tin.LayTheoIdAsync(ma);
        if (tin == null)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
        return tin;
    }

    public async Task XoaAsync(string ma)
    {
        if (await _tin.XoaMemAsync(ma) == 0)
            throw AppException.NotFound("Không tìm thấy tin tuyển dụng.");
    }

    public async Task<ResponseModel> TimKiemCongKhaiAsync(TimKiemTinRequest r)
    {
        var kq = await _tin.TimKiemCongKhaiAsync(r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public async Task<ResponseModel> TimKiemQuanLyAsync(string maNguoiTao, TimKiemTinRequest r)
    {
        if (string.IsNullOrWhiteSpace(maNguoiTao))
            throw AppException.BadRequest("Thiếu mã người tạo (ma_nguoi_tao).");

        var kq = await _tin.TimKiemQuanLyAsync(maNguoiTao, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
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
        tin.tieu_de = (r.tieu_de ?? "").Trim();
        tin.mo_ta = (r.mo_ta ?? "").Trim();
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
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}