using Model;

namespace BLL;

public interface IBaoCaoBusiness
{
    /// <summary>Số liệu tổng quan. Employer: dữ liệu của mình. Admin: toàn hệ thống.</summary>
    Task<BaoCaoTongQuan> TongQuanAsync(NguoiHienTai nguoi);

    /// <summary>Số tin và số đơn theo tháng. soThang từ 1 đến 12.</summary>
    Task<List<ThongKeThang>> TheoThangAsync(NguoiHienTai nguoi, int soThang);

    /// <summary>Số đơn theo trạng thái, luôn đủ 7 trạng thái, kèm tỷ lệ phần trăm.</summary>
    Task<ThongKePipeline> PipelineAsync(NguoiHienTai nguoi);
}