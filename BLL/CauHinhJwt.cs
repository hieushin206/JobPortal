namespace BLL;

/// <summary>Cấu hình JWT, được Program.cs đọc từ appsettings và user-secrets rồi đăng ký vào DI.</summary>
public class CauHinhJwt
{
    /// <summary>Khoá ký token, tối thiểu 32 ký tự. Không được đưa vào Git.</summary>
    public string Secret { get; set; }

    /// <summary>Số giờ token còn hiệu lực.</summary>
    public int GioHetHan { get; set; } = 8;
}