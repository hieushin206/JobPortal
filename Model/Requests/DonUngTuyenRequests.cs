using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu nộp đơn ứng tuyển. Mã ứng viên lấy từ token, không nhận từ client.</summary>
public class NopDonRequest
{
    [Required(ErrorMessage = "Mã tin tuyển dụng là bắt buộc.")]
    [StringLength(50, ErrorMessage = "Mã tin tối đa 50 ký tự.")]
    public string ma_tin { get; set; }

    [Required(ErrorMessage = "Hãy chọn CV để nộp.")]
    [StringLength(50, ErrorMessage = "Mã CV tối đa 50 ký tự.")]
    public string ma_cv { get; set; }

    [StringLength(4000, ErrorMessage = "Thư xin việc tối đa 4000 ký tự.")]
    public string thu_xin_viec { get; set; }
}

/// <summary>Nhà tuyển dụng đổi trạng thái đơn. Ứng viên rút đơn bằng API riêng, nên Withdrawn và Applied không được chọn ở đây.</summary>
public class CapNhatTrangThaiDonRequest
{
    [Required(ErrorMessage = "Trạng thái là bắt buộc.")]
    [RegularExpression("^(Screening|Interview|Offer|Hired|Rejected)$",
        ErrorMessage = "Trạng thái phải là Screening, Interview, Offer, Hired hoặc Rejected.")]
    public string trang_thai { get; set; }

    [StringLength(1000, ErrorMessage = "Ghi chú tối đa 1000 ký tự.")]
    public string ghi_chu { get; set; }
}

/// <summary>Điều kiện tìm đơn ứng tuyển. Kế thừa page và pageSize từ PagedRequest.</summary>
public class TimKiemDonRequest : PagedRequest
{
    [StringLength(50)]
    public string ma_tin { get; set; }

    [RegularExpression("^(Applied|Screening|Interview|Offer|Hired|Rejected|Withdrawn)$",
        ErrorMessage = "Trạng thái không hợp lệ.")]
    public string trang_thai { get; set; }

    [StringLength(100, ErrorMessage = "Từ khoá tối đa 100 ký tự.")]
    public string tu_khoa { get; set; }
}