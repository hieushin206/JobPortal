using Model;

namespace BLL;

public interface IGoiYViecLamBusiness
{
    Task<List<GoiYViecLam>> GoiYAsync(NguoiHienTai nguoi, int top);
}