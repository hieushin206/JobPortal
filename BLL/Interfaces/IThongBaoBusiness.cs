using Model;

namespace BLL;

public interface IThongBaoBusiness
{
    /// <summary>Thông báo của người đang đăng nhập, mới nhất trước.</summary>
    Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemThongBaoRequest r);

    Task<int> DemChuaDocAsync(NguoiHienTai nguoi);

    /// <summary>Ném 404 nếu thông báo không tồn tại hoặc không phải của người gọi.</summary>
    Task DanhDauDaDocAsync(NguoiHienTai nguoi, string maThongBao);

    /// <summary>Trả về số thông báo vừa được đánh dấu.</summary>
    Task<int> DanhDauTatCaAsync(NguoiHienTai nguoi);
}