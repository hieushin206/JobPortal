namespace Model;

/// <summary>Kết quả đăng nhập thành công.</summary>
public class DangNhapResponse
{
    /// <summary>Chuỗi JWT. Client gửi lại trong header: Authorization: Bearer {token}.</summary>
    public string token { get; set; }

    public string loai_token { get; set; } = "Bearer";

    /// <summary>Thời điểm token hết hạn (giờ UTC).</summary>
    public DateTime het_han_luc { get; set; }

    public NguoiDung nguoi_dung { get; set; }
}