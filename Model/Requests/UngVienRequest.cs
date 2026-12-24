using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu tạo hoặc cập nhật hồ sơ ứng viên.</summary>
public class UngVienRequest
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [StringLength(150, ErrorMessage = "Họ tên tối đa 150 ký tự.")]
    public string ho_ten { get; set; }

    [RegularExpression(@"^[0-9+\-\s().]{8,20}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string so_dien_thoai { get; set; }

    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    public string dia_chi { get; set; }

    [StringLength(200, ErrorMessage = "Tiêu đề hồ sơ tối đa 200 ký tự.")]
    public string tieu_de_ho_so { get; set; }

    [StringLength(500, ErrorMessage = "Kỹ năng tối đa 500 ký tự.")]
    public string ky_nang { get; set; }

    [Range(0, 60, ErrorMessage = "Số năm kinh nghiệm phải từ 0 đến 60.")]
    public int so_nam_kinh_nghiem { get; set; }

    [StringLength(150, ErrorMessage = "Địa điểm mong muốn tối đa 150 ký tự.")]
    public string dia_diem_mong_muon { get; set; }

    [Range(0, 1000000000000, ErrorMessage = "Mức lương mong muốn phải từ 0 trở lên.")]
    public decimal? luong_mong_muon { get; set; }

    [StringLength(4000, ErrorMessage = "Giới thiệu tối đa 4000 ký tự.")]
    public string gioi_thieu { get; set; }
}