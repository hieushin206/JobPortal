namespace BLL;

/// <summary>Cấu hình nơi lưu tệp tải lên. Đăng ký một lần trong Program.cs.</summary>
public class CauHinhLuuTru
{
    public CauHinhLuuTru(string thuMucGoc, int dungLuongToiDaMb)
    {
        ThuMucGoc = Path.GetFullPath(thuMucGoc);
        DungLuongToiDa = (dungLuongToiDaMb > 0 ? dungLuongToiDaMb : 5) * 1024L * 1024L;
    }

    /// <summary>Đường dẫn tuyệt đối của thư mục gốc, nằm NGOÀI wwwroot nên không bao giờ được phát ra như tệp tĩnh.</summary>
    public string ThuMucGoc { get; }

    /// <summary>Dung lượng tối đa của một tệp, tính bằng byte.</summary>
    public long DungLuongToiDa { get; }
}