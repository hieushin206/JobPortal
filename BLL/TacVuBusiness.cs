using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Model;

namespace BLL;

/// <summary>Hàng đợi tác vụ xuất tệp trong bộ nhớ (Channel). Đăng ký Singleton. Khởi động lại API thì mất các tác vụ chưa xong.</summary>
public class TacVuBusiness : ITacVuBusiness
{
    private const int ToiDaChuaXongMoiNguoi = 3;
    private const int DungLuongHangDoi = 100;
    private static readonly TimeSpan GiuKetQua = TimeSpan.FromMinutes(30);
    private static readonly HashSet<string> LoaiHopLe = new()
    {
        "jobs-xlsx", "jobs-csv", "applications-xlsx", "applications-csv", "report-pdf"
    };

    private class TacVu
    {
        public string Ma;
        public string MaNguoi;
        public string VaiTro;
        public string Loai;
        public string TrangThai;
        public DateTime NgayTao;
        public DateTime? NgayHoanThanh;
        public DateTime? HetHan;
        public TepXuat Tep;
        public string Loi;
    }

    private readonly Channel<string> _hang = Channel.CreateBounded<string>(
        new BoundedChannelOptions(DungLuongHangDoi) { SingleReader = true, FullMode = BoundedChannelFullMode.Wait });
    private readonly ConcurrentDictionary<string, TacVu> _kho = new();
    private readonly ILogger<TacVuBusiness> _log;

    public TacVuBusiness(ILogger<TacVuBusiness> log)
    {
        _log = log;
    }

    public ChannelReader<string> Doc => _hang.Reader;

    public TacVuXuat Tao(NguoiHienTai nguoi, string loai)
    {
        KiemTraQuyen(nguoi);
        if (string.IsNullOrWhiteSpace(loai) || !LoaiHopLe.Contains(loai))
            throw AppException.BadRequest("Loại tệp không hợp lệ.");

        DonDep();

        var chuaXong = _kho.Values.Count(t => t.MaNguoi == nguoi.ma_nguoi_dung
                                              && (t.TrangThai == "Queued" || t.TrangThai == "Running"));
        if (chuaXong >= ToiDaChuaXongMoiNguoi)
            throw new AppException($"Bạn đang có {chuaXong} tác vụ chưa xong. Vui lòng đợi chúng hoàn thành.", 429);

        var tv = new TacVu
        {
            Ma = "tv-" + Guid.NewGuid().ToString("N"),
            MaNguoi = nguoi.ma_nguoi_dung,
            VaiTro = nguoi.vai_tro,
            Loai = loai,
            TrangThai = "Queued",
            NgayTao = DateTime.UtcNow
        };
        _kho[tv.Ma] = tv;

        if (!_hang.Writer.TryWrite(tv.Ma))
        {
            _kho.TryRemove(tv.Ma, out _);
            throw new AppException("Hàng đợi đang đầy. Vui lòng thử lại sau ít phút.", 429);
        }
        return Xem(tv);
    }

    public TacVuXuat Lay(NguoiHienTai nguoi, string ma)
    {
        KiemTraQuyen(nguoi);
        return Xem(LayCuaChu(nguoi, ma));
    }

    public TepXuat Tai(NguoiHienTai nguoi, string ma)
    {
        KiemTraQuyen(nguoi);
        var tv = LayCuaChu(nguoi, ma);
        lock (tv)
        {
            if (tv.TrangThai == "Done") return tv.Tep;
            if (tv.TrangThai == "Failed")
                throw AppException.Conflict("Tác vụ đã thất bại nên không có tệp để tải.");
            throw AppException.Conflict("Tác vụ chưa hoàn thành. Vui lòng thử lại sau.");
        }
    }

    public async Task XuLyAsync(string ma, IXuatNhapBusiness xuatNhap, IPdfBusiness pdf)
    {
        if (!_kho.TryGetValue(ma, out var tv)) return;
        lock (tv) { tv.TrangThai = "Running"; }

        try
        {
            var nguoi = new NguoiHienTai { ma_nguoi_dung = tv.MaNguoi, vai_tro = tv.VaiTro };
            TepXuat tep = tv.Loai switch
            {
                "jobs-xlsx" => await xuatNhap.XuatTinAsync(nguoi, "xlsx"),
                "jobs-csv" => await xuatNhap.XuatTinAsync(nguoi, "csv"),
                "applications-xlsx" => await xuatNhap.XuatDonAsync(nguoi, "xlsx"),
                "applications-csv" => await xuatNhap.XuatDonAsync(nguoi, "csv"),
                "report-pdf" => await pdf.BaoCaoAsync(nguoi),
                _ => throw new InvalidOperationException("Loại tác vụ không hợp lệ: " + tv.Loai)
            };
            lock (tv)
            {
                tv.Tep = tep;
                tv.TrangThai = "Done";
                tv.NgayHoanThanh = DateTime.UtcNow;
                tv.HetHan = DateTime.UtcNow.Add(GiuKetQua);
            }
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Tác vụ xuất tệp {Ma} ({Loai}) thất bại.", ma, tv.Loai);
            lock (tv)
            {
                tv.TrangThai = "Failed";
                tv.Loi = "Không tạo được tệp. Vui lòng thử lại sau."; // không lộ chi tiết nội bộ
                tv.NgayHoanThanh = DateTime.UtcNow;
                tv.HetHan = DateTime.UtcNow.Add(GiuKetQua);
            }
        }
    }

    // ---------------- hàm phụ ----------------
    private static void KiemTraQuyen(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.DaDangNhap)
            throw AppException.Unauthorized("Vui lòng đăng nhập.");
        if (nguoi.vai_tro != VaiTro.Admin && nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ Admin hoặc Employer được xuất tệp.");
    }

    private TacVu LayCuaChu(NguoiHienTai nguoi, string ma)
    {
        DonDep();
        if (string.IsNullOrWhiteSpace(ma) || !_kho.TryGetValue(ma, out var tv) || tv.MaNguoi != nguoi.ma_nguoi_dung)
            throw AppException.NotFound("Không tìm thấy tác vụ."); // không phân biệt "không có" với "của người khác"
        return tv;
    }

    private void DonDep()
    {
        var bayGio = DateTime.UtcNow;
        foreach (var kv in _kho)
            if (kv.Value.HetHan != null && kv.Value.HetHan < bayGio)
                _kho.TryRemove(kv.Key, out _);
    }

    private static TacVuXuat Xem(TacVu tv)
    {
        lock (tv)
        {
            return new TacVuXuat
            {
                ma_tac_vu = tv.Ma,
                loai = tv.Loai,
                trang_thai = tv.TrangThai,
                ngay_tao = tv.NgayTao,
                ngay_hoan_thanh = tv.NgayHoanThanh,
                ten_tep = tv.TrangThai == "Done" ? tv.Tep.TenTep : null,
                dung_luong = tv.TrangThai == "Done" ? tv.Tep.NoiDung.LongLength : null,
                loi = tv.Loi
            };
        }
    }
}