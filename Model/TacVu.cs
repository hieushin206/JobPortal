using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Thông tin một tác vụ xuất tệp chạy nền (không chứa mã người tạo).</summary>
public class TacVuXuat
{
    public string ma_tac_vu { get; set; }

    /// <summary>jobs-xlsx, jobs-csv, applications-xlsx, applications-csv hoặc report-pdf.</summary>
    public string loai { get; set; }

    /// <summary>Queued (đang chờ), Running (đang chạy), Done (xong, tải được) hoặc Failed (thất bại).</summary>
    public string trang_thai { get; set; }

    public DateTime ngay_tao { get; set; }
    public DateTime? ngay_hoan_thanh { get; set; }
    public string ten_tep { get; set; }
    public long? dung_luong { get; set; }
    public string loi { get; set; }
}

public class TaoTacVuRequest
{
    [Required(ErrorMessage = "Vui lòng chọn loại tệp cần xuất.")]
    [RegularExpression("^(jobs-xlsx|jobs-csv|applications-xlsx|applications-csv|report-pdf)$",
        ErrorMessage = "Loại tệp phải là jobs-xlsx, jobs-csv, applications-xlsx, applications-csv hoặc report-pdf.")]
    public string loai { get; set; }
}