using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Điều kiện tìm tin tuyển dụng. Kế thừa page và pageSize từ PagedRequest.</summary>
public class TimKiemTinRequest : PagedRequest
{
    [StringLength(100, ErrorMessage = "Từ khoá tối đa 100 ký tự.")]
    public string tu_khoa { get; set; }

    /// <summary>Một hoặc nhiều kỹ năng, phân tách bằng dấu phẩy. Tin chỉ cần có một trong các kỹ năng đó.</summary>
    [StringLength(200, ErrorMessage = "Kỹ năng tối đa 200 ký tự.")]
    public string ky_nang { get; set; }

    [StringLength(100, ErrorMessage = "Địa điểm tối đa 100 ký tự.")]
    public string dia_diem { get; set; }

    [StringLength(50, ErrorMessage = "Loại hình tối đa 50 ký tự.")]
    public string loai_hinh { get; set; }

    [StringLength(50)]
    public string ma_cong_ty { get; set; }

    [Range(0, 1000000000000, ErrorMessage = "Lương tối thiểu phải từ 0 trở lên.")]
    public decimal? luong_toi_thieu { get; set; }

    /// <summary>Chỉ dùng cho màn hình quản lý (Employer, Admin).</summary>
    [RegularExpression("^(Draft|Pending|Published|Rejected|Closed)$",
        ErrorMessage = "Trạng thái phải là Draft, Pending, Published, Rejected hoặc Closed.")]
    public string trang_thai { get; set; }

    [RegularExpression("^(ngay_tao|ngay_dang|tieu_de|luong_toi_da|han_nop)$",
        ErrorMessage = "Chỉ được sắp xếp theo ngay_tao, ngay_dang, tieu_de, luong_toi_da hoặc han_nop.")]
    public string sap_xep_theo { get; set; }

    [RegularExpression("^(asc|desc)$", ErrorMessage = "Chiều sắp xếp phải là asc hoặc desc.")]
    public string chieu_sap_xep { get; set; }
}
