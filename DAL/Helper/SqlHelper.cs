using System.Data;
using System.Data.Common;
using System.Text;
using Dapper;

namespace DAL.Helper;

public static class SqlHelper
{
    // ---------- Gọi Stored Procedure ----------

    /// <summary>Gọi procedure, trả danh sách.</summary>
    public static Task<IEnumerable<T>> QuerySpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure, trả một dòng đầu hoặc null.</summary>
    public static Task<T> QueryFirstOrDefaultSpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryFirstOrDefaultAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure không cần dữ liệu trả về.</summary>
    public static Task<int> ExecuteSpAsync(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.ExecuteAsync(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure trả một giá trị (ô đầu tiên), ví dụ so_dong của procedure cập nhật.</summary>
    public static Task<T> ExecuteScalarSpAsync<T>(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.ExecuteScalarAsync<T>(sp, param, tx, commandType: CommandType.StoredProcedure);

    /// <summary>Gọi procedure trả nhiều bảng kết quả.</summary>
    public static Task<SqlMapper.GridReader> QueryMultipleSpAsync(this IDbConnection conn, string sp,
        object param = null, IDbTransaction tx = null)
        => conn.QueryMultipleAsync(sp, param, tx, commandType: CommandType.StoredProcedure);

    // ---------- Tìm kiếm và phân trang ----------

    /// <summary>Chuẩn hoá phân trang: page tối thiểu 1, pageSize trong khoảng 1 đến 200.</summary>
    public static void Page(int page, int pageSize, out int offset, out int size)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 200) pageSize = 200;
        size = pageSize;
        offset = (page - 1) * pageSize;
    }

    /// <summary>
    /// Tạo tham số LIKE an toàn: escape các ký tự đặc biệt (% _ [ \) rồi bọc dấu %.
    /// Dùng kèm "LIKE @tu_khoa ESCAPE '\'". Trả về null nếu chuỗi rỗng.
    /// </summary>
    public static string Like(string tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa)) return null;
        var sb = new StringBuilder();
        foreach (var ch in tuKhoa.Trim())
        {
            if (ch == '\\' || ch == '%' || ch == '_' || ch == '[') sb.Append('\\');
            sb.Append(ch);
        }
        return "%" + sb + "%";
    }

    /// <summary>Chuỗi rỗng hoặc toàn khoảng trắng thành null, để procedure bỏ qua bộ lọc đó.</summary>
    public static string NullIfBlank(string value)
        => string.IsNullOrWhiteSpace(value) ? null : value;

    /// <summary>
    /// Gọi procedure tìm kiếm phân trang. Procedure phải nhận @offset, @size và trả 2 result set:
    /// (1) tổng số bản ghi, (2) dữ liệu của trang.
    /// </summary>
    public static async Task<(List<T> Items, long Total)> QueryPagedSpAsync<T>(this IDbConnection conn,
        string sp, object param, int page, int pageSize)
    {
        Page(page, pageSize, out var offset, out var size);

        var p = new DynamicParameters(param);
        p.Add("offset", offset);
        p.Add("size", size);

        using var multi = await conn.QueryMultipleAsync(sp, p, commandType: CommandType.StoredProcedure);
        var total = await multi.ReadFirstAsync<long>();
        var items = (await multi.ReadAsync<T>()).ToList();
        return (items, total);
    }

    // ---------- Transaction ----------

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