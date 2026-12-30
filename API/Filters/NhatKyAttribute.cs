namespace API;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class NhatKyAttribute : Attribute
{
    public NhatKyAttribute(string hanhDong, string doiTuong)
    {
        HanhDong = hanhDong;
        DoiTuong = doiTuong;
    }

    public string HanhDong { get; }
    public string DoiTuong { get; }

    /// <summary>Thuộc tính trong kết quả trả về chứa mã đối tượng (API tạo mới), ví dụ ma_tin.</summary>
    public string MaTuKetQua { get; set; }

    /// <summary>Đường dẫn thuộc tính trong kết quả chứa mã người thực hiện (đăng nhập).</summary>
    public string NguoiTuKetQua { get; set; }

    /// <summary>Các trường của yêu cầu được ghi, cách nhau dấu phẩy. TUYỆT ĐỐI không liệt kê mật khẩu.</summary>
    public string TruongYeuCau { get; set; }

    /// <summary>Các tham số trên URL được ghi, cách nhau dấu phẩy.</summary>
    public string TruongTruyVan { get; set; }

    /// <summary>true: đối tượng chính là người đang thực hiện.</summary>
    public bool LaChinhMinh { get; set; }

    /// <summary>true: ghi cả lần bị từ chối hoặc lỗi. Mặc định chỉ ghi lần thành công.</summary>
    public bool GhiCaKhiLoi { get; set; }

    /// <summary>"job" hoặc "offer": chụp bản ghi trước và sau khi gọi API, lưu thành một phiên bản.</summary>
    public string PhienBan { get; set; }
}