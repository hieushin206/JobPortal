using Model;

namespace BLL;

public interface ITokenService
{
    /// <summary>Tạo JWT cho một tài khoản, kèm thời điểm hết hạn.</summary>
    (string Token, DateTime HetHanLuc) TaoToken(NguoiDung nd);
}