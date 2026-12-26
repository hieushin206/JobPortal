using Model;

namespace BLL;

public interface IPhongVanBusiness
{
    Task<PhongVan> DatLichAsync(NguoiHienTai nguoi, DatLichPhongVanRequest r);
    Task<PhongVan> DoiLichAsync(NguoiHienTai nguoi, string ma, DoiLichPhongVanRequest r);
    Task<PhongVan> GhiKetQuaAsync(NguoiHienTai nguoi, string ma, KetQuaPhongVanRequest r);
    Task<PhongVan> HuyAsync(NguoiHienTai nguoi, string ma);
    Task<PhongVan> LayTheoIdAsync(NguoiHienTai nguoi, string ma);
    Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemPhongVanRequest r);
}