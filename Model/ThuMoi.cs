using System.Text.Json.Serialization;

namespace Model;

public class ThuMoi
{
    public string ma_thu_moi { get; set; }
    public string ma_don { get; set; }
    public string trang_thai_don { get; set; }
    public string tieu_de { get; set; }
    public string ten_cong_ty { get; set; }

    [JsonIgnore]
    public string ma_nguoi_tao_tin { get; set; }

    [JsonIgnore]
    public string ma_nguoi_dung_ung_vien { get; set; }

    public string ho_ten_ung_vien { get; set; }
    public decimal muc_luong { get; set; }
    public DateTime? ngay_bat_dau { get; set; }
    public DateTime? han_phan_hoi { get; set; }
    public string trang_thai { get; set; }
    public string ghi_chu { get; set; }
    public DateTime ngay_tao { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}