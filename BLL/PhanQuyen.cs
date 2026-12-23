using Model;

namespace BLL;

/// <summary>Kiểm tra quyền trên từng tài nguyên (phân quyền theo dữ liệu). Dùng chung cho mọi nghiệp vụ.</summary>
public static class PhanQuyen
{
    /// <summary>True nếu người gọi là chủ sở hữu của tài nguyên hoặc là Admin.</summary>
    public static bool LaChuSoHuuHoacAdmin(NguoiHienTai nguoi, string maChuSoHuu)
    {
        if (nguoi == null) return false;
        if (nguoi.LaAdmin) return true;
        return nguoi.DaDangNhap && nguoi.ma_nguoi_dung == maChuSoHuu;
    }

    /// <summary>Ném lỗi 403 nếu người gọi không phải chủ sở hữu và cũng không phải Admin.</summary>
    public static void YeuCauChuSoHuuHoacAdmin(NguoiHienTai nguoi, string maChuSoHuu, string thongBao)
    {
        if (!LaChuSoHuuHoacAdmin(nguoi, maChuSoHuu))
            throw AppException.Forbidden(thongBao);
    }
}