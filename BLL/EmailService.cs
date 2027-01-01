using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BLL;

/// <summary>Gửi email bằng MailKit. Nội dung luôn là văn bản thuần để không bị chèn HTML hay script.</summary>
public class EmailService : IEmailService
{
    private readonly CauHinhEmail _cfg;

    public EmailService(CauHinhEmail cfg)
    {
        _cfg = cfg;
    }

    public bool Bat => _cfg.Bat;

    public async Task GuiAsync(string den, string tenNguoiNhan, string tieuDe, string noiDung, CancellationToken ct = default)
    {
        if (!_cfg.Bat)
            throw new InvalidOperationException("Gửi email đang tắt (Smtp:Host để trống).");

        var diaChi = MailboxAddress.Parse(den);   // sai định dạng thì ném lỗi, không gửi
        diaChi.Name = LamSach(tenNguoiNhan);

        var thu = new MimeMessage();
        thu.From.Add(MailboxAddress.Parse(_cfg.From));
        thu.To.Add(diaChi);
        thu.Subject = LamSach(tieuDe);
        thu.Body = new TextPart("plain") { Text = noiDung };

        using var client = new SmtpClient { Timeout = 15000 };
        await client.ConnectAsync(_cfg.Host, _cfg.Port,
            _cfg.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, ct);
        if (!string.IsNullOrEmpty(_cfg.User))
            await client.AuthenticateAsync(_cfg.User, _cfg.Password, ct);
        await client.SendAsync(thu, ct);
        await client.DisconnectAsync(true, ct);
    }

    /// <summary>Bỏ xuống dòng khỏi tiêu đề và tên (chống chèn thêm tiêu đề thư) và giới hạn độ dài.</summary>
    private static string LamSach(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        s = s.Replace("\r", " ").Replace("\n", " ").Trim();
        return s.Length > 200 ? s.Substring(0, 200) : s;
    }
}