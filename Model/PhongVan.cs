using System.Text.Json.Serialization;

namespace Model;

public class PhongVan
{
    public string ma_phong_van { get; set; }
    public string ma_don { get; set; }
    public string trang_thai_don { get; set; }
    public string tieu_de { get; set; }
    public string ten_cong_ty { get; set; }

    [JsonIgnore]
    public string ma_nguoi_tao_tin { get; set; }

    [JsonIgnore]
    public string ma_nguoi_dung_ung_vien { get; set; }

    public string ho_ten_ung_vien { get; set; }
    public DateTime thoi_gian_hen { get; set; }
    public int thoi_luong_phut { get; set; }
    public string hinh_thuc { get; set; }
    public string dia_diem { get; set; }
    public string nguoi_phong_van { get; set; }
    public string trang_thai { get; set; }
    public string ket_qua { get; set; }
    public string nhan_xet { get; set; }
    public DateTime ngay_tao { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}