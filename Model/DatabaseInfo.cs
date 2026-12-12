using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

/// <summary>Kết quả procedure usp_he_thong_ping. Tên thuộc tính trùng tên cột để Dapper tự ghép.</summary>
public class DatabaseInfo
{
    public string ten_database { get; set; }
    public DateTime thoi_gian_sql { get; set; }
    public int so_bang { get; set; }
}
