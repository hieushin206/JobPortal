namespace Model;

public class GoiYViecLam
{
    public string ma_tin { get; set; }
    public string ma_cong_ty { get; set; }
    public string ten_cong_ty { get; set; }
    public string tieu_de { get; set; }
    public string ky_nang { get; set; }
    public string dia_diem { get; set; }
    public string loai_hinh { get; set; }
    public decimal? luong_toi_thieu { get; set; }
    public decimal? luong_toi_da { get; set; }
    public DateTime? han_nop { get; set; }
    public DateTime? ngay_dang { get; set; }

    /// <summary>Mỗi kỹ năng trùng 3 điểm, trùng địa điểm 2 điểm, mức lương đáp ứng mong muốn 1 điểm.</summary>
    public int diem_phu_hop { get; set; }

    /// <summary>Các kỹ năng của tin mà hồ sơ có.</summary>
    public List<string> ky_nang_trung { get; set; } = new List<string>();

    public bool trung_dia_diem { get; set; }
    public bool dung_muc_luong { get; set; }
}