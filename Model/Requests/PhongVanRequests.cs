using System.ComponentModel.DataAnnotations;

namespace Model;

public class DoiLichPhongVanRequest
{
    [Required(ErrorMessage = "Thời gian hẹn là bắt buộc.")]
    public DateTime? thoi_gian_hen { get; set; }

    [Range(15, 480, ErrorMessage = "Thời lượng phải từ 15 đến 480 phút.")]
    public int thoi_luong_phut { get; set; } = 60;

    [Required(ErrorMessage = "Hình thức phỏng vấn là bắt buộc.")]
    [RegularExpression("^(Online|Onsite)$", ErrorMessage = "Hình thức phải là Online hoặc Onsite.")]
    public string hinh_thuc { get; set; }

    [StringLength(250, ErrorMessage = "Địa điểm tối đa 250 ký tự.")]
    public string dia_diem { get; set; }

    [StringLength(150, ErrorMessage = "Tên người phỏng vấn tối đa 150 ký tự.")]
    public string nguoi_phong_van { get; set; }
}

public class DatLichPhongVanRequest : DoiLichPhongVanRequest
{
    [Required(ErrorMessage = "Mã đơn ứng tuyển là bắt buộc.")]
    [StringLength(50, ErrorMessage = "Mã đơn tối đa 50 ký tự.")]
    public string ma_don { get; set; }
}

public class KetQuaPhongVanRequest
{
    [Required(ErrorMessage = "Kết quả là bắt buộc.")]
    [RegularExpression("^(Passed|Failed)$", ErrorMessage = "Kết quả phải là Passed hoặc Failed.")]
    public string ket_qua { get; set; }

    [StringLength(1000, ErrorMessage = "Nhận xét tối đa 1000 ký tự.")]
    public string nhan_xet { get; set; }
}

public class TimKiemPhongVanRequest : PagedRequest
{
    [StringLength(50)]
    public string ma_don { get; set; }

    [RegularExpression("^(Scheduled|Completed|Cancelled)$", ErrorMessage = "Trạng thái phải là Scheduled, Completed hoặc Cancelled.")]
    public string trang_thai { get; set; }

    public DateTime? tu_ngay { get; set; }
    public DateTime? den_ngay { get; set; }
}