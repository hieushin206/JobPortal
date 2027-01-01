namespace BLL;

public interface IThongBaoEmailBusiness
{
    /// <summary>Gửi một đợt tối đa toiDa email cho các thông báo đang chờ. Trả về số thư đã gửi và số lần gửi thất bại.</summary>
    Task<(int da_gui, int that_bai)> GuiDotAsync(int toiDa, CancellationToken ct = default);
}