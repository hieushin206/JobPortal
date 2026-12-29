using System.ComponentModel.DataAnnotations;

namespace Model;

/// <summary>Điều kiện tìm thông báo của tôi. Kế thừa page và pageSize từ PagedRequest.</summary>
public class TimKiemThongBaoRequest : PagedRequest
{
    /// <summary>true: chỉ lấy thông báo chưa đọc.</summary>
    public bool chi_chua_doc { get; set; }

    [RegularExpression("^(account|job|application|interview|offer)$",
        ErrorMessage = "Loại phải là account, job, application, interview hoặc offer.")]
    public string loai { get; set; }
}