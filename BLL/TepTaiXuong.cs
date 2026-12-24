namespace BLL;

/// <summary>Kết quả tải CV: luồng nội dung cùng tên và loại tệp để controller trả về.</summary>
public class TepTaiXuong
{
    public Stream NoiDung { get; set; }
    public string TenFile { get; set; }
    public string LoaiNoiDung { get; set; }
}