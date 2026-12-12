using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.Common;
using Dapper;

namespace DAL.Helper;

public static class SqlHelper
{
    /// <summary>Gọi procedure, trả danh sách.</summary>
    public static Task<IEnumerable<T>> QuerySpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure, trả một dòng đầu hoặc null.</summary>
    public static Task<T> QueryFirstOrDefaultSpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryFirstOrDefaultAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure không cần dữ liệu trả về, trả số dòng bị ảnh hưởng.</summary>
    public static Task<int> ExecuteSpAsync(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.ExecuteAsync(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure trả một giá trị (ô đầu tiên).</summary>
    public static Task<T> ExecuteScalarSpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.ExecuteScalarAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure trả nhiều bảng kết quả (dùng cho tìm kiếm phân trang ở việc 7.3).</summary>
    public static Task<SqlMapper.GridReader> QueryMultipleSpAsync(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryMultipleAsync(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>
    /// Chạy một khối công việc trong một transaction: thành công thì Commit, có lỗi thì Rollback rồi ném lỗi lên.
    /// </summary>
    public static async Task<T> RunInTransactionAsync<T>(this IDbConnectionFactory factory,
        Func<IDbConnection, IDbTransaction, Task<T>> work)
    {
        using var conn = factory.CreateConnection();
        if (conn is DbConnection db) await db.OpenAsync();
        else conn.Open();

        using var tx = conn.BeginTransaction();
        try
        {
            var result = await work(conn, tx);
            tx.Commit();
            return result;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
