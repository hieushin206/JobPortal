using Model;

namespace BLL;

public interface IHoSoCvBusiness
{
    Task<HoSoCv> TaiLenAsync(NguoiHienTai nguoi, string tieuDe, string tenFile, Stream noiDung);
    Task<List<HoSoCv>> LietKeCuaToiAsync(NguoiHienTai nguoi);
    Task<TepTaiXuong> TaiXuongAsync(NguoiHienTai nguoi, string ma);
    Task XoaAsync(NguoiHienTai nguoi, string ma);
}