using System.Text.RegularExpressions;
using Model;

namespace BLL;

public class LocalFileStorage : IFileStorage
{
    // Chỉ chấp nhận thư mục và tên tệp đúng mẫu do hệ thống sinh ra
    private static readonly Regex TenThuMucHopLe = new("^[a-z0-9_-]{1,40}$", RegexOptions.Compiled);
    private static readonly Regex TenTepHopLe = new("^[a-f0-9]{32}\\.[a-z0-9]{1,5}$", RegexOptions.Compiled);

    private readonly string _goc;

    public LocalFileStorage(CauHinhLuuTru cauHinh)
    {
        _goc = cauHinh.ThuMucGoc;
    }

    public async Task<string> LuuAsync(string thuMuc, Stream noiDung, string duoiFile)
    {
        var ten = Guid.NewGuid().ToString("N") + ChuanHoaDuoi(duoiFile);
        var duongDan = GiaiQuyet(thuMuc, ten);
        Directory.CreateDirectory(Path.GetDirectoryName(duongDan));

        // CreateNew: không bao giờ ghi đè tệp có sẵn
        using (var fs = new FileStream(duongDan, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await noiDung.CopyToAsync(fs);
        }
        return ten;
    }

    public Stream MoDoc(string thuMuc, string tenLuu)
    {
        var duongDan = GiaiQuyet(thuMuc, tenLuu);
        if (!File.Exists(duongDan))
            throw AppException.NotFound("Không tìm thấy tệp trên máy chủ.");
        return new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    public void Xoa(string thuMuc, string tenLuu)
    {
        try
        {
            var duongDan = GiaiQuyet(thuMuc, tenLuu);
            if (File.Exists(duongDan)) File.Delete(duongDan);
        }
        catch
        {
            // Dọn dẹp cố gắng hết sức: lỗi ở đây không được làm hỏng yêu cầu đang xử lý
        }
    }

    /// <summary>Ghép đường dẫn và chặn mọi nỗ lực thoát ra ngoài thư mục gốc (path traversal).</summary>
    private string GiaiQuyet(string thuMuc, string ten)
    {
        if (thuMuc == null || !TenThuMucHopLe.IsMatch(thuMuc) || ten == null || !TenTepHopLe.IsMatch(ten))
            throw AppException.BadRequest("Tên tệp không hợp lệ.");

        var day = Path.GetFullPath(Path.Combine(_goc, thuMuc, ten));
        var tienTo = _goc.EndsWith(Path.DirectorySeparatorChar) ? _goc : _goc + Path.DirectorySeparatorChar;
        if (!day.StartsWith(tienTo, StringComparison.Ordinal))
            throw AppException.BadRequest("Đường dẫn tệp không hợp lệ.");
        return day;
    }

    private static string ChuanHoaDuoi(string duoi)
    {
        if (string.IsNullOrWhiteSpace(duoi)) return "";
        var d = duoi.StartsWith(".") ? duoi : "." + duoi;
        return Regex.IsMatch(d, "^\\.[A-Za-z0-9]{1,5}$") ? d.ToLowerInvariant() : "";
    }
}