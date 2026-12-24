using System.Text.Json.Serialization;

namespace Model;

/// <summary>Bảng ho_so_cv: thông tin của một tệp CV. Bản thân tệp nằm ngoài cơ sở dữ liệu.</summary>
public class HoSoCv
{
    public string ma_cv { get; set; }
    public string ma_ung_vien { get; set; }
    public string ten_cv { get; set; }
    public string ten_file_goc { get; set; }

    /// <summary>Tên tệp thật trên đĩa (GUID). Nội bộ, không bao giờ trả ra ngoài API.</summary>
    [JsonIgnore]
    public string ten_file_luu { get; set; }

    public string loai_noi_dung { get; set; }
    public long dung_luong { get; set; }
    public DateTime ngay_tao { get; set; }

    /// <summary>Mã người dùng sở hữu CV, do procedure lay_theo_id trả về để kiểm tra quyền. Không trả ra ngoài API.</summary>
    [JsonIgnore]
    public string ma_nguoi_dung { get; set; }

    [JsonIgnore]
    public bool da_xoa { get; set; }
}