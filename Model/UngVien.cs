namespace Model;

/// <summary>Bảng ung_vien: hồ sơ ứng viên, mỗi người dùng vai trò Applicant có tối đa một hồ sơ.</summary>
public class UngVien
{
    public string ma_ung_vien { get; set; }
    public string ma_nguoi_dung { get; set; }
    public string ho_ten { get; set; }
    public string so_dien_thoai { get; set; }
    public string dia_chi { get; set; }
    public string tieu_de_ho_so { get; set; }

    /// <summary>Danh sách kỹ năng, phân tách bằng dấu phẩy.</summary>
    public string ky_nang { get; set; }

    public int so_nam_kinh_nghiem { get; set; }
    public string dia_diem_mong_muon { get; set; }
    public decimal? luong_mong_muon { get; set; }
    public string gioi_thieu { get; set; }
    public DateTime ngay_tao { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}