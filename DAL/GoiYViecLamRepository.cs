using DAL.Helper;
using Model;

namespace DAL;

public class GoiYViecLamRepository : IGoiYViecLamRepository
{
    private readonly IDbConnectionFactory _factory;

    public GoiYViecLamRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<GoiYViecLam>> LayUngCuVienAsync(string maUngVien, int gioiHan)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<GoiYViecLam>(StoredProcedures.TinTuyenDungGoiY,
            new { ma_ung_vien = maUngVien, gioi_han = gioiHan });
        return kq.ToList();
    }
}