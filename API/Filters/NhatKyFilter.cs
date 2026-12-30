using System.Reflection;
using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Model;

namespace API;

public class NhatKyFilter : IAsyncActionFilter
{
    private readonly INhatKyBusiness _nhatKy;
    private readonly IPhienBanBusiness _phienBan;
    private readonly ILogger<NhatKyFilter> _log;

    public NhatKyFilter(INhatKyBusiness nhatKy, IPhienBanBusiness phienBan, ILogger<NhatKyFilter> log)
    {
        _nhatKy = nhatKy;
        _phienBan = phienBan;
        _log = log;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cfg = context.ActionDescriptor.EndpointMetadata.OfType<NhatKyAttribute>().FirstOrDefault();
        if (cfg == null)
        {
            await next();
            return;
        }

        var maRoute = context.RouteData.Values.TryGetValue("id", out var v) ? v?.ToString() : null;

        string truoc = null;
        var coPhienBan = cfg.PhienBan != null && maRoute != null;
        if (coPhienBan)
            truoc = await ChupAnhAsync(cfg.PhienBan, maRoute);

        var executed = await next();

        var status = LayMaTrangThai(executed);
        var thanhCong = status >= 200 && status < 300;
        if (!thanhCong && !cfg.GhiCaKhiLoi)
            return;

        var ketQua = (executed.Result as ObjectResult)?.Value;
        var nguoi = context.HttpContext.User.LayNguoiHienTai();

        var maNguoi = nguoi.DaDangNhap ? nguoi.ma_nguoi_dung : null;
        if (maNguoi == null && cfg.NguoiTuKetQua != null && thanhCong && ketQua != null)
            maNguoi = LayGiaTri(ketQua, cfg.NguoiTuKetQua)?.ToString();

        var maDoiTuong = maRoute;
        if (maDoiTuong == null && cfg.MaTuKetQua != null && thanhCong && ketQua != null)
            maDoiTuong = LayGiaTri(ketQua, cfg.MaTuKetQua)?.ToString();
        if (maDoiTuong == null && cfg.LaChinhMinh)
            maDoiTuong = maNguoi;

        var req = context.HttpContext.Request;
        var chiTiet = new Dictionary<string, object>
        {
            ["phuong_thuc"] = req.Method,
            ["duong_dan"] = Cat(req.Path.Value, 300),
            ["ma_trang_thai"] = status
        };

        var yeuCau = LayTruongYeuCau(context, cfg.TruongYeuCau);
        if (yeuCau.Count > 0) chiTiet["yeu_cau"] = yeuCau;

        var truyVan = LayTruongTruyVan(req, cfg.TruongTruyVan);
        if (truyVan.Count > 0) chiTiet["truy_van"] = truyVan;

        try
        {
            await _nhatKy.GhiAsync(maNguoi, cfg.HanhDong, cfg.DoiTuong, maDoiTuong, chiTiet,
                context.HttpContext.Connection.RemoteIpAddress?.ToString());
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Không ghi được nhật ký kiểm toán ({HanhDong} {DoiTuong} {Ma}).", cfg.HanhDong, cfg.DoiTuong, maDoiTuong);
        }

        if (coPhienBan && thanhCong)
        {
            try
            {
                var sau = await _phienBan.ChupAsync(cfg.PhienBan, maRoute);
                await _phienBan.GhiAsync(cfg.PhienBan, maRoute, truoc, sau, maNguoi);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Không lưu được phiên bản ({DoiTuong} {Ma}).", cfg.PhienBan, maRoute);
            }
        }
    }

    private async Task<string> ChupAnhAsync(string doiTuong, string ma)
    {
        try
        {
            return await _phienBan.ChupAsync(doiTuong, ma);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Không chụp được ảnh bản ghi ({DoiTuong} {Ma}).", doiTuong, ma);
            return null;
        }
    }

    private static int LayMaTrangThai(ActionExecutedContext executed)
    {
        if (executed.Exception is AppException ae) return ae.StatusCode;
        if (executed.Exception != null) return 500;
        return executed.Result is IStatusCodeActionResult r && r.StatusCode.HasValue ? r.StatusCode.Value : 200;
    }

    private static Dictionary<string, object> LayTruongYeuCau(ActionExecutingContext context, string danhSach)
    {
        var kq = new Dictionary<string, object>();
        if (string.IsNullOrWhiteSpace(danhSach)) return kq;

        foreach (var ten in danhSach.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            foreach (var doiSo in context.ActionArguments.Values)
            {
                var giaTri = doiSo == null ? null : LayGiaTri(doiSo, ten);
                if (giaTri == null) continue;
                kq[ten] = giaTri is string s ? Cat(s, 150) : giaTri;
                break;
            }
        }
        return kq;
    }

    private static Dictionary<string, string> LayTruongTruyVan(HttpRequest req, string danhSach)
    {
        var kq = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(danhSach)) return kq;

        foreach (var ten in danhSach.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (req.Query.TryGetValue(ten, out var gt))
                kq[ten] = Cat(gt.ToString(), 150);
        }
        return kq;
    }

    private static object LayGiaTri(object goc, string duongDan)
    {
        var hien = goc;
        foreach (var ten in duongDan.Split('.'))
        {
            if (hien == null) return null;
            var p = hien.GetType().GetProperty(ten, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p == null) return null;
            hien = p.GetValue(hien);
        }
        return hien;
    }

    private static string Cat(string s, int toiDa)
    {
        if (s == null) return null;
        return s.Length <= toiDa ? s : s.Substring(0, toiDa);
    }
}