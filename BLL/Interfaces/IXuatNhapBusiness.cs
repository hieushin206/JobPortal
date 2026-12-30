using Model;

namespace BLL;

public interface IXuatNhapBusiness
{
    Task<TepXuat> XuatTinAsync(NguoiHienTai nguoi, string dinhDang);
    Task<TepXuat> XuatDonAsync(NguoiHienTai nguoi, string dinhDang);
    TepXuat TaoMauNhapTin(NguoiHienTai nguoi);
    Task<KetQuaNhap> NhapTinAsync(NguoiHienTai nguoi, string maCongTy, string tenTep, Stream noiDung);
}