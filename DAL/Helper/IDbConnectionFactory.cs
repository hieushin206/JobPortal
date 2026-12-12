using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace DAL.Helper;

public interface IDbConnectionFactory
{
    /// <summary>Tạo kết nối mới, chưa mở. Người gọi chịu trách nhiệm đóng (dùng using).</summary>
    IDbConnection CreateConnection();
}
