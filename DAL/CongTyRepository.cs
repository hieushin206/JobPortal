using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL.Helper;
using Model;

namespace DAL;

public class CongTyRepository : ICongTyRepository
{
    private readonly IDbConnectionFactory _factory;

    public CongTyRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task TaoAsync(CongTy ct)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.CongTyTao, new
        {
            ct.ma_cong_ty,
            ct.ma_chu_so_huu,
            ct.ten_cong_ty,
            ct.mo_ta,
            ct.website,
            ct.dia_chi,
            ct.duong_dan_logo
        });
    }

    public async Task<int> CapNhatAsync(CongTy ct)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.CongTyCapNhat, new
        {
            ct.ma_cong_ty,
            ct.ten_cong_ty,
            ct.mo_ta,
            ct.website,
            ct.dia_chi,
            ct.duong_dan_logo
        });
    }

    public async Task<CongTy> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<CongTy>(
            StoredProcedures.CongTyLayTheoId, new { ma_cong_ty = ma });
    }

    public async Task<int> XoaMemAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.CongTyXoaMem,
            new { ma_cong_ty = ma });
    }

    public async Task<(List<CongTy> Items, long Total)> TimKiemAsync(
        int page, int pageSize, string tuKhoa, string maChuSoHuu)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<CongTy>(StoredProcedures.CongTyTimKiem,
            new { tu_khoa = SqlHelper.Like(tuKhoa), ma_chu_so_huu = SqlHelper.NullIfBlank(maChuSoHuu) },
            page, pageSize);
    }
}
