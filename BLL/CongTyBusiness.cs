using DAL;
using Model;

namespace BLL;

public class CongTyBusiness : ICongTyBusiness
{
    private readonly ICongTyRepository _congTy;
    private readonly INguoiDungRepository _nguoiDung;

    public CongTyBusiness(ICongTyRepository congTy, INguoiDungRepository nguoiDung)
    {
        _congTy = congTy;
        _nguoiDung = nguoiDung;
    }

    public async Task<CongTy> TaoAsync(TaoCongTyRequest r)
    {
        var chu = await _nguoiDung.LayTheoIdAsync(r.ma_chu_so_huu);
        if (chu == null)
            throw AppException.NotFound("Không tìm thấy người dùng chủ sở hữu.");
        if (chu.vai_tro != "Employer")
            throw AppException.BadRequest("Chỉ tài khoản Nhà tuyển dụng (Employer) mới được tạo công ty.");

        var ct = new CongTy
        {
            ma_cong_ty = "c-" + Guid.NewGuid().ToString("N"),
            ma_chu_so_huu = chu.ma_nguoi_dung
        };
        GanDuLieu(ct, r);

        await _congTy.TaoAsync(ct);
        return await _congTy.LayTheoIdAsync(ct.ma_cong_ty);
    }

    public async Task<CongTy> CapNhatAsync(string ma, CongTyRequest r)
    {
        var ct = await _congTy.LayTheoIdAsync(ma);
        if (ct == null)
            throw AppException.NotFound("Không tìm thấy công ty.");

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

    public async Task XoaAsync(string ma)
    {
        if (await _congTy.XoaMemAsync(ma) == 0)
            throw AppException.NotFound("Không tìm thấy công ty.");
    }

    public async Task<ResponseModel> TimKiemAsync(TimKiemCongTyRequest r)
    {
        var kq = await _congTy.TimKiemAsync(r.page, r.pageSize, r.tu_khoa, r.ma_chu_so_huu);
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