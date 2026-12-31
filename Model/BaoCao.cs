namespace Model;

/// <summary>Các con số tổng quan cho báo cáo. Employer: dữ liệu của mình. Admin: toàn hệ thống.</summary>
public class BaoCaoTongQuan
{
    public int tong_tin { get; set; }
    public int tin_dang_dang { get; set; }
    public int tin_cho_duyet { get; set; }
    public int tong_cong_ty { get; set; }
    public int tong_ung_vien { get; set; }
    public int tong_don { get; set; }
    public int da_nhan_viec { get; set; }
    public int phong_van_sap_toi { get; set; }
    public int offer_cho_phan_hoi { get; set; }
}

/// <summary>Số đơn ứng tuyển ở một trạng thái.</summary>
public class DongPipeline
{
    public string trang_thai { get; set; }
    public int so_luong { get; set; }
}