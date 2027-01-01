namespace Model;

/// <summary>Một thông báo đang chờ gửi email, kèm địa chỉ và tên người nhận.</summary>
public class ThongBaoCanGuiEmail
{
    public string ma_thong_bao { get; set; }
    public string tieu_de { get; set; }
    public string noi_dung { get; set; }
    public int email_so_lan { get; set; }
    public string email { get; set; }
    public string ho_ten { get; set; }
}