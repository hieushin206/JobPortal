using DAL;
using Model;

namespace BLL;

public class DanhMucBusiness : IDanhMucBusiness
{
    // Danh mục thay đổi chậm nên giữ lâu hơn báo cáo. Đánh đổi: danh mục có thể cũ tối đa 5 phút.
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);
    private const string KhoaKyNang = "danhmuc:kynang";
    private const string KhoaDiaDiem = "danhmuc:diadiem";

    private readonly IDanhMucRepository _repo;
    private readonly ICacheService _cache;

    public DanhMucBusiness(IDanhMucRepository repo, ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public Task<KetQuaCache<List<MucDanhMuc>>> KyNangAsync(bool lamMoi)
        => _cache.LayHoacTaoAsync(KhoaKyNang, Ttl, () => _repo.KyNangAsync(), lamMoi);

    public Task<KetQuaCache<List<MucDanhMuc>>> DiaDiemAsync(bool lamMoi)
        => _cache.LayHoacTaoAsync(KhoaDiaDiem, Ttl, () => _repo.DiaDiemAsync(), lamMoi);
}