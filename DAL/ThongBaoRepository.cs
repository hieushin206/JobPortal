using DAL.Helper;
using Model;

namespace DAL;

public class ThongBaoRepository : IThongBaoRepository
{
    private readonly IDbConnectionFactory _factory;

    public ThongBaoRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<(List<ThongBao> Items, long Total)> TimKiemAsync(string maNguoiDung, TimKiemThongBaoRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<ThongBao>(StoredProcedures.ThongBaoTimKiem, new
        {
            ma_nguoi_dung = maNguoiDung,
            chi_chua_doc = r.chi_chua_doc,
            loai = SqlHelper.NullIfBlank(r.loai)
        }, r.page, r.pageSize);
    }

    public async Task<int> DemChuaDocAsync(string maNguoiDung)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThongBaoDemChuaDoc,
            new { ma_nguoi_dung = maNguoiDung });
    }

    public async Task<int> DanhDauDaDocAsync(string maNguoiDung, string maThongBao)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThongBaoDanhDauDaDoc,
            new { ma_thong_bao = maThongBao, ma_nguoi_dung = maNguoiDung });
    }

    public async Task<int> DanhDauTatCaAsync(string maNguoiDung)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThongBaoDanhDauTatCa,
            new { ma_nguoi_dung = maNguoiDung });
    }
}