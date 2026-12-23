using DAL;
using Model;

namespace BLL;

public class CongTyBusiness : ICongTyBusiness
{
    private readonly ICongTyRepository _congTy;

    public CongTyBusiness(ICongTyRepository congTy)
    {
        _congTy = congTy;
    }

    public async Task<CongTy> TaoAsync(NguoiHienTai nguoi, CongTyRequest r)
    {
        // Chủ sở hữu luôn là người đang đăng nhập, không bao giờ nhận từ dữ liệu client gửi lên.
        if (nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ tài khoản Nhà tuyển dụng (Employer) mới được tạo công ty.");

        var ct = new CongTy
        {
            ma_cong_ty = "c-" + Guid.NewGuid().ToString("N"),
            ma_chu_so_huu = nguoi.ma_nguoi_dung
        };
        GanDuLieu(ct, r);

        await _congTy.TaoAsync(ct);
        return await _congTy.LayTheoIdAsync(ct.ma_cong_ty);
    }

    public async Task<CongTy> CapNhatAsync(NguoiHienTai nguoi, string ma, CongTyRequest r)
    {
        var ct = await _congTy.LayTheoIdAsync(ma);
        if (ct == null)
            throw AppException.NotFound("Không tìm thấy công ty.");

        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, ct.ma_chu_so_huu, "Bạn chỉ được sửa công ty của mình.");

        GanDuLieu(ct, r);
        if (await _congTy.CapNhatAsync(ct) == 0)
            throw AppException.NotFound("Không tìm thấy công ty.");

        return await _congTy.LayTheoIdAsync(ma);
    }

    public async Task<CongTy> LayTheoIdAsync(string ma)
    {
        var ct = await _congTy.LayTheoIdAsync(ma);
        if (ct == null)
            throw AppException.NotFound("Không tìm thấy công ty.");
        return ct;
    }

    public async Task XoaAsync(NguoiHienTai nguoi, string ma)
    {
        var ct = await _congTy.LayTheoIdAsync(ma);
        if (ct == null)
            throw AppException.NotFound("Không tìm thấy công ty.");

        PhanQuyen.YeuCauChuSoHuuHoacAdmin(nguoi, ct.ma_chu_so_huu, "Bạn chỉ được xoá công ty của mình.");

        if (await _congTy.XoaMemAsync(ma) == 0)
            throw AppException.NotFound("Không tìm thấy công ty.");
    }

    public async Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemCongTyRequest r)
    {
        // Employer chỉ thấy công ty của mình, dù body gửi lên ma_chu_so_huu nào.
        // Admin được lọc theo chủ sở hữu tuỳ ý, hoặc để trống để xem tất cả.
        var chuSoHuu = nguoi.LaAdmin ? r.ma_chu_so_huu : nguoi.ma_nguoi_dung;

        var kq = await _congTy.TimKiemAsync(r.page, r.pageSize, r.tu_khoa, chuSoHuu);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    private static void GanDuLieu(CongTy ct, CongTyRequest r)
    {
        ct.ten_cong_ty = (r.ten_cong_ty ?? "").Trim();
        if (ct.ten_cong_ty.Length == 0)
            throw AppException.BadRequest("Tên công ty không được để trống.");

        ct.mo_ta = Chuan(r.mo_ta);
        ct.website = Chuan(r.website);
        ct.dia_chi = Chuan(r.dia_chi);
        ct.duong_dan_logo = Chuan(r.duong_dan_logo);
    }

    private static string Chuan(string s)
    {
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}