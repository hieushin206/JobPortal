using Model;

namespace DAL;

public interface IBaoCaoRepository
{
    /// <summary>maNguoiTao = null: toàn hệ thống (Admin).</summary>
    Task<BaoCaoTongQuan> TongQuanAsync(string maNguoiTao);

    /// <summary>Số đơn theo từng trạng thái. Chỉ trả các trạng thái có đơn.</summary>
    Task<List<DongPipeline>> PipelineAsync(string maNguoiTao);
}