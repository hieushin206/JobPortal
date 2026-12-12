using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL.Helper;
using Model;

namespace DAL;

public class PingRepository : IPingRepository
{
    private readonly IDbConnectionFactory _factory;

    public PingRepository(IDbConnectionFactory factory)
    {
        _factory = factory;   // DI truyền vào
    }

    public string Hello() => "DAL";

    public async Task<DatabaseInfo> LayThongTinDatabaseAsync()
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<DatabaseInfo>(StoredProcedures.HeThongPing);
    }
}
