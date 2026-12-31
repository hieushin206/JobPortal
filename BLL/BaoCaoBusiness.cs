using DAL;
using Model;

namespace BLL;

public class BaoCaoBusiness : IBaoCaoBusiness
{
    private static readonly string[] ThuTuTrangThai =
        { "Applied", "Screening", "Interview", "Offer", "Hired", "Rejected", "Withdrawn" };

    private readonly IBaoCaoRepository _repo;

    public BaoCaoBusiness(IBaoCaoRepository repo)
    {
        _repo = repo;
    }

    public async Task<BaoCaoTongQuan> TongQuanAsync(NguoiHienTai nguoi)
    {
        var phamVi = PhamVi(nguoi);
        return await _repo.TongQuanAsync(phamVi) ?? new BaoCaoTongQuan();
    }

    public async Task<List<ThongKeThang>> TheoThangAsync(NguoiHienTai nguoi, int soThang)
    {
        var phamVi = PhamVi(nguoi);
        if (soThang < 1 || soThang > 12)
            throw AppException.BadRequest("Số tháng phải từ 1 đến 12.");
        return await _repo.TheoThangAsync(phamVi, soThang);
    }

    public async Task<ThongKePipeline> PipelineAsync(NguoiHienTai nguoi)
    {
        var phamVi = PhamVi(nguoi);
        var theoTrangThai = (await _repo.PipelineAsync(phamVi)).ToDictionary(x => x.trang_thai, x => x.so_luong);
        var tong = theoTrangThai.Values.Sum();

        var cacBuoc = ThuTuTrangThai.Select(tt =>
        {
            var n = theoTrangThai.TryGetValue(tt, out var v) ? v : 0;
            return new BuocPipeline
            {
                trang_thai = tt,
                so_luong = n,
                ty_le = tong == 0 ? 0 : Math.Round(n * 100.0 / tong, 1)
            };
        }).ToList();

        return new ThongKePipeline { tong_don = tong, cac_buoc = cacBuoc };
    }

    /// <summary>Kiểm tra vai trò và trả phạm vi dữ liệu: null = toàn hệ thống (Admin), có giá trị = dữ liệu của Employer đó.</summary>
    private static string PhamVi(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.DaDangNhap)
            throw AppException.Unauthorized("Vui lòng đăng nhập.");
        if (nguoi.vai_tro != VaiTro.Admin && nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ Admin hoặc Employer được xem báo cáo.");
        return nguoi.LaAdmin ? null : nguoi.ma_nguoi_dung;
    }
}