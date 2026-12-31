using DAL.Helper;
using Model;

namespace DAL;

public class BaoCaoRepository : IBaoCaoRepository
{
    private readonly IDbConnectionFactory _factory;

    public BaoCaoRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<BaoCaoTongQuan> TongQuanAsync(string maNguoiTao)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<BaoCaoTongQuan>(StoredProcedures.BaoCaoTongQuan,
            new { ma_nguoi_tao = maNguoiTao });
    }

    public async Task<List<DongPipeline>> PipelineAsync(string maNguoiTao)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<DongPipeline>(StoredProcedures.BaoCaoPipeline,
            new { ma_nguoi_tao = maNguoiTao });
        return kq.ToList();
    }

    public async Task<List<ThongKeThang>> TheoThangAsync(string maNguoiTao, int soThang)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<ThongKeThang>(StoredProcedures.BaoCaoTheoThang,
            new { ma_nguoi_tao = maNguoiTao, so_thang = soThang });
        return kq.ToList();
    }
}