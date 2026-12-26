using System.ComponentModel.DataAnnotations;

namespace Model;

public class CapNhatThuMoiRequest
{
    [Range(typeof(decimal), "1", "1000000000000", ErrorMessage = "Mức lương phải lớn hơn 0.")]
    public decimal muc_luong { get; set; }

    public DateTime? ngay_bat_dau { get; set; }
    public DateTime? han_phan_hoi { get; set; }

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
    public string ghi_chu { get; set; }
}

public class TaoThuMoiRequest : CapNhatThuMoiRequest
{
    [Required(ErrorMessage = "Mã đơn ứng tuyển là bắt buộc.")]
    [StringLength(50, ErrorMessage = "Mã đơn tối đa 50 ký tự.")]
    public string ma_don { get; set; }
}

public class PhanHoiThuMoiRequest
{
    [Required(ErrorMessage = "Phải cho biết chấp nhận hay từ chối.")]
    public bool? chap_nhan { get; set; }
}

public class TimKiemThuMoiRequest : PagedRequest
{
    [StringLength(50)]
    public string ma_don { get; set; }

    [RegularExpression("^(Sent|Accepted|Rejected|Withdrawn)$", ErrorMessage = "Trạng thái phải là Sent, Accepted, Rejected hoặc Withdrawn.")]
    public string trang_thai { get; set; }
}