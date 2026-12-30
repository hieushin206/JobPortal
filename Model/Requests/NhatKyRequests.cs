using System.ComponentModel.DataAnnotations;

namespace Model;

public class TimKiemNhatKyRequest : PagedRequest
{
    [StringLength(50, ErrorMessage = "Mã người dùng tối đa 50 ký tự.")]
    public string ma_nguoi_dung { get; set; }

    [RegularExpression("^[a-z0-9_-]{1,50}$", ErrorMessage = "Hành động chỉ gồm chữ thường, số, gạch ngang hoặc gạch dưới.")]
    public string hanh_dong { get; set; }

    [RegularExpression("^[a-z0-9_-]{1,50}$", ErrorMessage = "Đối tượng chỉ gồm chữ thường, số, gạch ngang hoặc gạch dưới.")]
    public string doi_tuong { get; set; }

    [StringLength(50, ErrorMessage = "Mã đối tượng tối đa 50 ký tự.")]
    public string ma_doi_tuong { get; set; }

    public DateTime? tu_ngay { get; set; }
    public DateTime? den_ngay { get; set; }
}