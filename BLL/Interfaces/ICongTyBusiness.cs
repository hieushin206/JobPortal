using Model;

namespace BLL;

public interface ICongTyBusiness
{
    Task<CongTy> TaoAsync(TaoCongTyRequest r);
    Task<CongTy> CapNhatAsync(string ma, CongTyRequest r);
    Task<CongTy> LayTheoIdAsync(string ma);
    Task XoaAsync(string ma);
    Task<ResponseModel> TimKiemAsync(TimKiemCongTyRequest r);
}