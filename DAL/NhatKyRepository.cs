using DAL.Helper;
using Model;

namespace DAL;

public class NhatKyRepository : INhatKyRepository
{
    private readonly IDbConnectionFactory _factory;

    public NhatKyRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task GhiAsync(string maNguoiDung, string hanhDong, string doiTuong, string maDoiTuong, string chiTiet, string diaChiIp)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.NhatKyGhi, new
        {
            ma_nguoi_dung = maNguoiDung,
            hanh_dong = hanhDong,
            doi_tuong = doiTuong,
            ma_doi_tuong = maDoiTuong,
            chi_tiet = chiTiet,
            dia_chi_ip = diaChiIp
        });
    }

    public async Task<(List<NhatKyKiemToan> Items, long Total)> TimKiemAsync(TimKiemNhatKyRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<NhatKyKiemToan>(StoredProcedures.NhatKyTimKiem, new
        {
            ma_nguoi_dung = SqlHelper.NullIfBlank(r.ma_nguoi_dung),
            hanh_dong = SqlHelper.NullIfBlank(r.hanh_dong),
            doi_tuong = SqlHelper.NullIfBlank(r.doi_tuong),
            ma_doi_tuong = SqlHelper.NullIfBlank(r.ma_doi_tuong),
            tu_ngay = r.tu_ngay,
            den_ngay = r.den_ngay
        }, r.page, r.pageSize);
    }
}