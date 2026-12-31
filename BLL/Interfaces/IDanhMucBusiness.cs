using Model;

namespace BLL;

public interface IDanhMucBusiness
{
    Task<KetQuaCache<List<MucDanhMuc>>> KyNangAsync(bool lamMoi);
    Task<KetQuaCache<List<MucDanhMuc>>> DiaDiemAsync(bool lamMoi);
}