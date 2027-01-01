using DAL;
using Microsoft.Extensions.Logging;
using Model;

namespace BLL;

public class ThongBaoEmailBusiness : IThongBaoEmailBusiness
{
    private const int ToiDaLanThu = 3;

    private readonly IThongBaoEmailRepository _repo;
    private readonly IEmailService _email;
    private readonly ILogger<ThongBaoEmailBusiness> _log;

    public ThongBaoEmailBusiness(IThongBaoEmailRepository repo, IEmailService email, ILogger<ThongBaoEmailBusiness> log)
    {
        _repo = repo;
        _email = email;
        _log = log;
    }

    public async Task<(int da_gui, int that_bai)> GuiDotAsync(int toiDa, CancellationToken ct = default)
    {
        if (!_email.Bat) return (0, 0);

        var daGui = 0;
        var thatBai = 0;
        var danhSach = await _repo.LayChuaGuiAsync(toiDa);

        foreach (var tb in danhSach)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await _email.GuiAsync(tb.email, tb.ho_ten, tb.tieu_de, TaoNoiDung(tb), ct);
                await _repo.DanhDauAsync(tb.ma_thong_bao, "Sent", null);
                daGui++;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                thatBai++;
                // Lần thử này là lần thứ (email_so_lan + 1). Đủ 3 lần thì bỏ cuộc, chưa đủ thì để Pending thử lại sau.
                var trangThai = tb.email_so_lan + 1 >= ToiDaLanThu ? "Failed" : "Pending";
                _log.LogWarning(ex, "Gửi email thông báo {Ma} thất bại (lần {Lan}), trạng thái mới: {TrangThai}.",
                    tb.ma_thong_bao, tb.email_so_lan + 1, trangThai);
                try
                {
                    await _repo.DanhDauAsync(tb.ma_thong_bao, trangThai, Cat(ex.Message, 200));
                }
                catch (Exception ex2)
                {
                    _log.LogError(ex2, "Không ghi được kết quả gửi email của thông báo {Ma}.", tb.ma_thong_bao);
                }
            }
        }
        return (daGui, thatBai);
    }

    private static string TaoNoiDung(ThongBaoCanGuiEmail tb)
    {
        return $"Xin chào {tb.ho_ten},\n\n{tb.noi_dung}\n\nTrân trọng,\nJobPortal\n\n(Đây là email tự động, vui lòng không trả lời.)";
    }

    private static string Cat(string s, int dai) => string.IsNullOrEmpty(s) ? s : (s.Length > dai ? s.Substring(0, dai) : s);
}