using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json.Serialization;

namespace Model;

/// <summary>Bảng nguoi_dung. Tên thuộc tính trùng tên cột để Dapper tự ghép.</summary>
public class NguoiDung
{
    public string ma_nguoi_dung { get; set; }
    public string ho_ten { get; set; }
    public string email { get; set; }
    public string ten_dang_nhap { get; set; }

    /// <summary>Mật khẩu đã mã hoá. [JsonIgnore] để không bao giờ lộ ra phản hồi của API.</summary>
    [JsonIgnore]
    public string mat_khau { get; set; }

    public string vai_tro { get; set; }
    public string so_dien_thoai { get; set; }
    public string duong_dan_anh { get; set; }
    public bool dang_hoat_dong { get; set; }
    public DateTime ngay_tao { get; set; }
}
