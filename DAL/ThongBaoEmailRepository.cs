using DAL.Helper;
using Model;

namespace DAL;

public class ThongBaoEmailRepository : IThongBaoEmailRepository
{
    private readonly IDbConnectionFactory _factory;

    public ThongBaoEmailRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<ThongBaoCanGuiEmail>> LayChuaGuiAsync(int soLuong)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<ThongBaoCanGuiEmail>(StoredProcedures.ThongBaoLayChuaGuiEmail,
            new { so_luong = soLuong });
        return kq.ToList();
    }

    public async Task DanhDauAsync(string maThongBao, string trangThai, string loi)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.ThongBaoDanhDauEmail,
            new { ma_thong_bao = maThongBao, trang_thai = trangThai, loi });
    }
}