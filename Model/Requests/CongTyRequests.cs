using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu sửa công ty.</summary>
public class CongTyRequest
{
    [Required(ErrorMessage = "Tên công ty là bắt buộc.")]
    [StringLength(200, ErrorMessage = "Tên công ty tối đa 200 ký tự.")]
    public string ten_cong_ty { get; set; }

    [StringLength(4000, ErrorMessage = "Mô tả tối đa 4000 ký tự.")]
    public string mo_ta { get; set; }

    [Url(ErrorMessage = "Website phải là địa chỉ hợp lệ, ví dụ https://congty.vn.")]
    [StringLength(200, ErrorMessage = "Website tối đa 200 ký tự.")]
    public string website { get; set; }

    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    public string dia_chi { get; set; }

    [StringLength(300, ErrorMessage = "Đường dẫn logo tối đa 300 ký tự.")]
    public string duong_dan_logo { get; set; }
}

/// <summary>Tạo công ty. TẠM THỜI nhận chủ sở hữu từ body, đến việc 10.2 sẽ lấy từ token JWT.</summary>
public class TaoCongTyRequest : CongTyRequest
{
    [Required(ErrorMessage = "Mã chủ sở hữu là bắt buộc.")]
    [StringLength(50)]
    public string ma_chu_so_huu { get; set; }
}

public class TimKiemCongTyRequest : PagedRequest
{
    [StringLength(100, ErrorMessage = "Từ khoá tối đa 100 ký tự.")]
    public string tu_khoa { get; set; }

    [StringLength(50)]
    public string ma_chu_so_huu { get; set; }
}