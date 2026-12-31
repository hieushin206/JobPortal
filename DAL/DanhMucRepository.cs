using DAL.Helper;
using Model;

namespace DAL;

public class DanhMucRepository : IDanhMucRepository
{
    private readonly IDbConnectionFactory _factory;

    public DanhMucRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<MucDanhMuc>> KyNangAsync()
    {
        using var conn = _factory.CreateConnection();
        return (await conn.QuerySpAsync<MucDanhMuc>(StoredProcedures.DanhMucKyNang)).ToList();
    }

    public async Task<List<MucDanhMuc>> DiaDiemAsync()
    {
        using var conn = _factory.CreateConnection();
        return (await conn.QuerySpAsync<MucDanhMuc>(StoredProcedures.DanhMucDiaDiem)).ToList();
    }
}