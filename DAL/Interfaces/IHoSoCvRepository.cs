using Model;

namespace DAL;

public interface IHoSoCvRepository
{
    /// <summary>Tạo CV. Trả false nếu ứng viên đã có đủ số CV tối đa (kiểm tra trong giao dịch).</summary>
    Task<bool> TaoAsync(HoSoCv cv, int toiDa);

    Task<int> DemAsync(string maUngVien);
    Task<List<HoSoCv>> LietKeAsync(string maUngVien);

    /// <summary>Lấy theo mã, kể cả CV đã xoá mềm (có cờ da_xoa), kèm mã người dùng sở hữu.</summary>
    Task<HoSoCv> LayTheoIdAsync(string ma);

    Task<int> XoaMemAsync(string ma);

    /// <summary>True nếu CV này được nộp kèm một đơn ứng tuyển vào tin của chính nhà tuyển dụng đó.</summary>
    Task<bool> NhaTuyenDungXemDuocAsync(string maCv, string maNguoiDung);
}