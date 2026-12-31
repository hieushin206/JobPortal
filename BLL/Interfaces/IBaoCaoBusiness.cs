using Model;

namespace BLL;

public interface IBaoCaoBusiness
{
    /// <summary>Số liệu tổng quan. Employer: dữ liệu của mình. Admin: toàn hệ thống. lamMoi = true: bỏ qua cache và tính lại.</summary>
    Task<KetQuaCache<BaoCaoTongQuan>> TongQuanAsync(NguoiHienTai nguoi, bool lamMoi = false);

    /// <summary>Số tin và số đơn theo tháng. soThang từ 1 đến 12.</summary>
    Task<KetQuaCache<List<ThongKeThang>>> TheoThangAsync(NguoiHienTai nguoi, int soThang, bool lamMoi = false);

    /// <summary>Số đơn theo trạng thái, luôn đủ 7 trạng thái, kèm tỷ lệ phần trăm.</summary>
    Task<KetQuaCache<ThongKePipeline>> PipelineAsync(NguoiHienTai nguoi, bool lamMoi = false);
}