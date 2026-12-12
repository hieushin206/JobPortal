using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

/// <summary>Bảng tin_tuyen_dung kèm ten_cong_ty lấy từ cong_ty (do procedure JOIN trả về).</summary>
public class TinTuyenDung
{
    public string ma_tin { get; set; }
    public string ma_cong_ty { get; set; }
    public string ten_cong_ty { get; set; }
    public string ma_nguoi_tao { get; set; }
    public string tieu_de { get; set; }
    public string mo_ta { get; set; }
    public string yeu_cau { get; set; }

    /// <summary>Danh sách kỹ năng, phân tách bằng dấu phẩy.</summary>
    public string ky_nang { get; set; }

    public string dia_diem { get; set; }
    public string loai_hinh { get; set; }
    public decimal? luong_toi_thieu { get; set; }
    public decimal? luong_toi_da { get; set; }

    /// <summary>Draft, Pending, Published, Rejected hoặc Closed.</summary>
    public string trang_thai { get; set; }

    public string ly_do_tu_choi { get; set; }
    public DateTime? han_nop { get; set; }
    public DateTime ngay_tao { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
    public DateTime? ngay_dang { get; set; }
}
