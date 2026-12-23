using System.Text.RegularExpressions;

namespace BLL;

/// <summary>
/// Làm sạch dữ liệu chữ người dùng nhập trước khi lưu: bỏ khối script/style, bỏ thẻ HTML,
/// bỏ ký tự điều khiển. Đây là lớp phòng thủ thứ nhất chống XSS lưu trữ;
/// lớp thứ hai là giao diện hiển thị bằng textContent và CSP.
/// </summary>
public static class InputSanitizer
{
    private static readonly TimeSpan GioiHanThoiGian = TimeSpan.FromMilliseconds(200);

    // Cả khối <script>...</script> hoặc <style>...</style> (bỏ luôn phần nội dung bên trong)
    private static readonly Regex KhoiNguyHiem = new(
        @"<\s*(script|style)\b[^>]*>.*?<\s*/\s*\1\s*>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled, GioiHanThoiGian);

    // Mọi thẻ HTML còn lại, kể cả thẻ mở dở và chú thích
    private static readonly Regex TheHtml = new(
        @"</?[a-zA-Z!][^>]*>",
        RegexOptions.Compiled, GioiHanThoiGian);

    // Ký tự điều khiển (trừ xuống dòng và tab)
    private static readonly Regex KyTuDieuKhien = new(
        @"[\u0000-\u0008\u000B\u000C\u000E-\u001F\u007F]",
        RegexOptions.Compiled, GioiHanThoiGian);

    /// <summary>Trả về chuỗi đã làm sạch và cắt khoảng trắng hai đầu. Đầu vào null trả về chuỗi rỗng.</summary>
    public static string LamSach(string s)
    {
        if (string.IsNullOrEmpty(s))
            return "";

        try
        {
            // Lặp lại cho tới khi ổn định để chống kiểu lồng thẻ như <scr<script>ipt>
            for (var i = 0; i < 5; i++)
            {
                var truoc = s;
                s = KhoiNguyHiem.Replace(s, "");
                s = TheHtml.Replace(s, "");
                if (s == truoc) break;
            }
            s = KyTuDieuKhien.Replace(s, "");
        }
        catch (RegexMatchTimeoutException)
        {
            // Chuỗi cố tình làm treo bộ so khớp: bỏ hết ký tự < và > cho an toàn
            s = s.Replace("<", "").Replace(">", "");
        }

        return s.Trim();
    }

    /// <summary>Như LamSach nhưng trả về null nếu kết quả rỗng (dùng cho trường không bắt buộc).</summary>
    public static string LamSachHoacNull(string s)
    {
        var v = LamSach(s);
        return v.Length == 0 ? null : v;
    }
}