using System.Text.Json.Serialization;

namespace Model;

/// <summary>Bảng don_ung_tuyen kèm vài cột lấy từ bảng khác (tên tin, tên công ty, họ tên ứng viên) do procedure JOIN trả về.</summary>
public class DonUngTuyen
{
    public string ma_don { get; set; }
    public string ma_tin { get; set; }
    public string tieu_de { get; set; }
    public string ten_cong_ty { get; set; }

    /// <summary>Mã người dùng đã tạo tin (nhà tuyển dụng). Chỉ để kiểm tra quyền, không trả ra ngoài API.</summary>
    [JsonIgnore]
    public string ma_nguoi_tao_tin { get; set; }

    public string ma_ung_vien { get; set; }

    /// <summary>Mã người dùng của ứng viên. Chỉ để kiểm tra quyền, không trả ra ngoài API.</summary>
    [JsonIgnore]
    public string ma_nguoi_dung_ung_vien { get; set; }

    public string ho_ten_ung_vien { get; set; }
    public string ma_cv { get; set; }
    public string ten_cv { get; set; }
    public string thu_xin_viec { get; set; }

    /// <summary>Applied, Screening, Interview, Offer, Hired, Rejected hoặc Withdrawn.</summary>
    public string trang_thai { get; set; }

    /// <summary>Ghi chú nội bộ của nhà tuyển dụng. Ứng viên không được xem.</summary>
    public string ghi_chu_nha_tuyen_dung { get; set; }

    public DateTime ngay_nop { get; set; }
    public DateTime ngay_cap_nhat { get; set; }
}