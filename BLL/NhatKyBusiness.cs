using System.Text.Json;
using DAL;
using Model;

namespace BLL;

public class NhatKyBusiness : INhatKyBusiness
{
    private readonly INhatKyRepository _nhatKy;

    public NhatKyBusiness(INhatKyRepository nhatKy)
    {
        _nhatKy = nhatKy;
    }

    public Task GhiAsync(string maNguoiDung, string hanhDong, string doiTuong, string maDoiTuong, object chiTiet, string diaChiIp)
    {
        var json = chiTiet == null ? null : JsonSerializer.Serialize(chiTiet);
        return _nhatKy.GhiAsync(maNguoiDung, Cat(hanhDong, 50), Cat(doiTuong, 50), Cat(maDoiTuong, 50), json, Cat(diaChiIp, 50));
    }

    public async Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemNhatKyRequest r)
    {
        if (nguoi == null || !nguoi.LaAdmin)
            throw AppException.Forbidden("Chỉ Admin được xem nhật ký kiểm toán.");

        r ??= new TimKiemNhatKyRequest();
        r.tu_ngay = r.tu_ngay.HasValue ? ChuanHoaUtc(r.tu_ngay.Value) : null;
        r.den_ngay = r.den_ngay.HasValue ? ChuanHoaUtc(r.den_ngay.Value) : null;

        var kq = await _nhatKy.TimKiemAsync(r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    private static DateTime ChuanHoaUtc(DateTime d)
    {
        return d.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(d, DateTimeKind.Utc) : d.ToUniversalTime();
    }

    private static string Cat(string s, int toiDa)
    {
        if (s == null) return null;
        return s.Length <= toiDa ? s : s.Substring(0, toiDa);
    }
}