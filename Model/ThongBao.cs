namespace Model;

/// <summary>Một thông báo trong ứng dụng, đúng tên cột của bảng thong_bao (không có mã người nhận vì luôn là chính người gọi API).</summary>
public class ThongBao
{
    public string ma_thong_bao { get; set; }
    public string tieu_de { get; set; }
    public string noi_dung { get; set; }

    /// <summary>account, job, application, interview hoặc offer.</summary>
    public string loai { get; set; }

    /// <summary>Mã đối tượng liên quan (mã đơn, mã lịch phỏng vấn, mã offer...). Có thể trống.</summary>
    public string ma_tham_chieu { get; set; }

    public bool da_doc { get; set; }
    public DateTime ngay_tao { get; set; }
}