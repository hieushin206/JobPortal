using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Dữ liệu Admin gửi khi từ chối một tin tuyển dụng.</summary>
public class TuChoiTinRequest
{
    [Required(ErrorMessage = "Vui lòng nhập lý do từ chối.")]
    [StringLength(500, ErrorMessage = "Lý do tối đa 500 ký tự.")]
    public string ly_do { get; set; }
}