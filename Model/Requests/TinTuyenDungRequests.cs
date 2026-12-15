using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu tạo hoặc sửa tin tuyển dụng.</summary>
public class TinTuyenDungRequest
{
    [Required(ErrorMessage = "Mã công ty là bắt buộc.")]
    [StringLength(50)]
    public string ma_cong_ty { get; set; }

    [Required(ErrorMessage = "Tiêu đề là bắt buộc.")]
    [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
    public string tieu_de { get; set; }

    [Required(ErrorMessage = "Mô tả công việc là bắt buộc.")]
    [StringLength(8000, ErrorMessage = "Mô tả tối đa 8000 ký tự.")]
    public string mo_ta { get; set; }

    [StringLength(4000, ErrorMessage = "Yêu cầu tối đa 4000 ký tự.")]
    public string yeu_cau { get; set; }

    [StringLength(500, ErrorMessage = "Kỹ năng tối đa 500 ký tự.")]
    public string ky_nang { get; set; }

    [StringLength(150, ErrorMessage = "Địa điểm tối đa 150 ký tự.")]
    public string dia_diem { get; set; }

    [StringLength(50, ErrorMessage = "Loại hình tối đa 50 ký tự.")]
    public string loai_hinh { get; set; }

    [Range(0, 1000000000000, ErrorMessage = "Lương tối thiểu phải từ 0 trở lên.")]
    public decimal? luong_toi_thieu { get; set; }

    [Range(0, 1000000000000, ErrorMessage = "Lương tối đa phải từ 0 trở lên.")]
    public decimal? luong_toi_da { get; set; }

    public DateTime? han_nop { get; set; }
}

/// <summary>Tạo tin. TẠM THỜI nhận người tạo từ body, đến việc 10.2 sẽ lấy từ token JWT.</summary>
public class TaoTinRequest : TinTuyenDungRequest
{
    [Required(ErrorMessage = "Mã người tạo là bắt buộc.")]
    [StringLength(50)]
    public string ma_nguoi_tao { get; set; }
}