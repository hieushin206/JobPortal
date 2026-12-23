namespace Model;

/// <summary>
/// Người đang gọi API, lấy từ token JWT. Controller tạo ra đối tượng này rồi truyền xuống BLL,
/// để BLL biết "ai đang hỏi" khi kiểm tra quyền trên từng tài nguyên.
/// Khách chưa đăng nhập có ma_nguoi_dung và vai_tro bằng null.
/// </summary>
public class NguoiHienTai
{
    public string ma_nguoi_dung { get; set; }
    public string vai_tro { get; set; }

    public bool DaDangNhap => !string.IsNullOrEmpty(ma_nguoi_dung);
    public bool LaAdmin => vai_tro == VaiTro.Admin;
}