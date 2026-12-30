using DAL.Helper;
using Model;

namespace DAL;

public class XuatDuLieuRepository : IXuatDuLieuRepository
{
    private readonly IDbConnectionFactory _factory;

    public XuatDuLieuRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<TinTuyenDung>> LietKeTinAsync(string maNguoiTao)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<TinTuyenDung>(StoredProcedures.TinTuyenDungXuat,
            new { ma_nguoi_tao = maNguoiTao });
        return kq.ToList();
    }

    public async Task<List<DongXuatDon>> LietKeDonAsync(string maNguoiTao)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<DongXuatDon>(StoredProcedures.DonUngTuyenXuat,
            new { ma_nguoi_tao = maNguoiTao });
        return kq.ToList();
    }
}