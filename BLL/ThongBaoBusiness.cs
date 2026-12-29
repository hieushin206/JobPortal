using DAL;
using Model;

namespace BLL;

public class ThongBaoBusiness : IThongBaoBusiness
{
    private readonly IThongBaoRepository _thongBao;

    public ThongBaoBusiness(IThongBaoRepository thongBao)
    {
        _thongBao = thongBao;
    }

    public async Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemThongBaoRequest r)
    {
        YeuCauDangNhap(nguoi);
        r ??= new TimKiemThongBaoRequest();

        var kq = await _thongBao.TimKiemAsync(nguoi.ma_nguoi_dung, r);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public Task<int> DemChuaDocAsync(NguoiHienTai nguoi)
    {
        YeuCauDangNhap(nguoi);
        return _thongBao.DemChuaDocAsync(nguoi.ma_nguoi_dung);
    }

    public async Task DanhDauDaDocAsync(NguoiHienTai nguoi, string maThongBao)
    {
        YeuCauDangNhap(nguoi);
        var soDong = await _thongBao.DanhDauDaDocAsync(nguoi.ma_nguoi_dung, maThongBao);

        // Thông báo của người khác và thông báo không tồn tại cùng trả 404 để không lộ sự tồn tại của chúng
        if (soDong == 0)
            throw AppException.NotFound("Không tìm thấy thông báo.");
    }

    public Task<int> DanhDauTatCaAsync(NguoiHienTai nguoi)
    {
        YeuCauDangNhap(nguoi);
        return _thongBao.DanhDauTatCaAsync(nguoi.ma_nguoi_dung);
    }

    private static void YeuCauDangNhap(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.DaDangNhap)
            throw AppException.Unauthorized("Bạn cần đăng nhập để xem thông báo.");
    }
}