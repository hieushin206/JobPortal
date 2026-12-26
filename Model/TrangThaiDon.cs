namespace Model;

/// <summary>Các trạng thái của đơn ứng tuyển và quy tắc chuyển trạng thái (máy trạng thái).</summary>
public static class TrangThaiDon
{
    public const string Applied = "Applied";       // Đã nộp
    public const string Screening = "Screening";   // Đang sàng lọc
    public const string Interview = "Interview";   // Phỏng vấn
    public const string Offer = "Offer";           // Đã gửi offer
    public const string Hired = "Hired";           // Đã tuyển
    public const string Rejected = "Rejected";     // Không đạt
    public const string Withdrawn = "Withdrawn";   // Ứng viên đã rút

    // Từ trạng thái nào được chuyển sang những trạng thái nào. Hired, Rejected, Withdrawn là trạng thái kết thúc.
    private static readonly Dictionary<string, string[]> ChoPhep = new()
    {
        { Applied,   new[] { Screening, Rejected, Withdrawn } },
        { Screening, new[] { Interview, Rejected, Withdrawn } },
        { Interview, new[] { Offer, Rejected, Withdrawn } },
        { Offer,     new[] { Hired, Rejected, Withdrawn } },
        { Hired,     Array.Empty<string>() },
        { Rejected,  Array.Empty<string>() },
        { Withdrawn, Array.Empty<string>() }
    };

    public static bool ChoPhepChuyen(string tu, string den)
    {
        return tu != null && den != null && ChoPhep.TryGetValue(tu, out var ds) && Array.IndexOf(ds, den) >= 0;
    }

    /// <summary>Tên tiếng Việt để đưa vào nội dung thông báo.</summary>
    public static string Nhan(string trangThai)
    {
        return trangThai switch
        {
            Applied => "Đã nộp",
            Screening => "Đang sàng lọc",
            Interview => "Phỏng vấn",
            Offer => "Đã gửi offer",
            Hired => "Đã tuyển",
            Rejected => "Không đạt",
            Withdrawn => "Đã rút",
            _ => trangThai
        };
    }
}