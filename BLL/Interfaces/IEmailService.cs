namespace BLL;

public interface IEmailService
{
    /// <summary>false khi chưa cấu hình Smtp:Host (tắt gửi email).</summary>
    bool Bat { get; }

    /// <summary>Gửi một email văn bản thuần. Ném ngoại lệ nếu gửi thất bại.</summary>
    Task GuiAsync(string den, string tenNguoiNhan, string tieuDe, string noiDung, CancellationToken ct = default);
}