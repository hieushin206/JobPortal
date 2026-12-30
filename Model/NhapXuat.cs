namespace Model;

public class TepXuat
{
    public byte[] NoiDung { get; set; }
    public string TenTep { get; set; }
    public string LoaiNoiDung { get; set; }
}

public class DongXuatDon
{
    public string ma_don { get; set; }
    public string tieu_de { get; set; }
    public string ten_cong_ty { get; set; }
    public string ho_ten_ung_vien { get; set; }
    public string email { get; set; }
    public string so_dien_thoai { get; set; }
    public string ten_cv { get; set; }
    public string trang_thai { get; set; }
    public DateTime ngay_nop { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}

public class KetQuaNhap
{
    public int tong { get; set; }
    public int thanh_cong { get; set; }
    public int that_bai { get; set; }
    public List<LoiNhap> loi { get; set; } = new List<LoiNhap>();
}

public class LoiNhap
{
    /// <summary>Số dòng trong tệp (dòng 1 là tiêu đề cột, dữ liệu bắt đầu từ dòng 2).</summary>
    public int dong { get; set; }
    public string thong_bao { get; set; }
}