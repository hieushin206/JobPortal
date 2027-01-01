namespace BLL;

/// <summary>Cấu hình máy chủ thư, đọc từ mục "Smtp" trong appsettings. Host rỗng nghĩa là tắt gửi email.</summary>
public class CauHinhEmail
{
    public string Host { get; set; }
    public int Port { get; set; } = 25;
    public bool UseSsl { get; set; }
    public string From { get; set; } = "no-reply@jobportal.local";
    public string User { get; set; }
    public string Password { get; set; }

    public bool Bat => !string.IsNullOrWhiteSpace(Host);
}