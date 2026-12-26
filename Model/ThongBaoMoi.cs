namespace Model;

/// <summary>Một thông báo sẽ được ghi vào bảng thong_bao cùng giao dịch với nghiệp vụ sinh ra nó.</summary>
public class ThongBaoMoi
{
    public string ma_thong_bao { get; set; }
    public string ma_nguoi_nhan { get; set; }
    public string tieu_de { get; set; }
    public string noi_dung { get; set; }

    public static ThongBaoMoi Tao(string maNguoiNhan, string tieuDe, string noiDung)
    {
        return new ThongBaoMoi
        {
            ma_thong_bao = "tb-" + Guid.NewGuid().ToString("N"),
            ma_nguoi_nhan = maNguoiNhan,
            tieu_de = Cat(tieuDe, 200),
            noi_dung = Cat(noiDung, 1000)
        };
    }

    private static string Cat(string s, int toiDa)
    {
        s ??= "";
        return s.Length <= toiDa ? s : s.Substring(0, toiDa);
    }
}