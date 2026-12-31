using System.Threading.Channels;
using Model;

namespace BLL;

public interface ITacVuBusiness
{
    /// <summary>Đầu đọc của hàng đợi: BackgroundService lấy mã tác vụ từ đây.</summary>
    ChannelReader<string> Doc { get; }

    /// <summary>Đưa tác vụ vào hàng đợi (trạng thái Queued). Trả về ngay, không chờ tạo tệp.</summary>
    TacVuXuat Tao(NguoiHienTai nguoi, string loai);

    /// <summary>Xem trạng thái. Chỉ người tạo tác vụ xem được; người khác nhận 404.</summary>
    TacVuXuat Lay(NguoiHienTai nguoi, string ma);

    /// <summary>Tải tệp của tác vụ đã xong. Chưa xong hoặc thất bại thì 409.</summary>
    TepXuat Tai(NguoiHienTai nguoi, string ma);

    /// <summary>Do BackgroundService gọi: tạo tệp cho một tác vụ trong hàng đợi.</summary>
    Task XuLyAsync(string ma, IXuatNhapBusiness xuatNhap, IPdfBusiness pdf);
}