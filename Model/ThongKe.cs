namespace Model;

/// <summary>Số tin mới và số đơn nộp trong một tháng (giờ UTC). thang có dạng yyyy-MM.</summary>
public class ThongKeThang
{
    public string thang { get; set; }
    public int so_tin { get; set; }
    public int so_don { get; set; }
}

/// <summary>Số đơn ở một trạng thái và tỷ lệ phần trăm trên tổng số đơn (làm tròn 1 chữ số).</summary>
public class BuocPipeline
{
    public string trang_thai { get; set; }
    public int so_luong { get; set; }
    public double ty_le { get; set; }
}

/// <summary>Dashboard pipeline: luôn đủ 7 trạng thái, thứ tự cố định từ nộp đến kết thúc.</summary>
public class ThongKePipeline
{
    public int tong_don { get; set; }
    public List<BuocPipeline> cac_buoc { get; set; }
}