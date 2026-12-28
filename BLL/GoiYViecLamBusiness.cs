using DAL;
using Model;

namespace BLL;

public class GoiYViecLamBusiness : IGoiYViecLamBusiness
{
    private const int MacDinh = 10;
    private const int ToiDa = 50;

    /// <summary>Chỉ chấm điểm trong số tin mới đăng nhất (giữ cho câu trả lời luôn nhanh).</summary>
    private const int SoUngCuVien = 300;

    private readonly IUngVienRepository _ungVien;
    private readonly IGoiYViecLamRepository _goiY;

    public GoiYViecLamBusiness(IUngVienRepository ungVien, IGoiYViecLamRepository goiY)
    {
        _ungVien = ungVien;
        _goiY = goiY;
    }

    public async Task<List<GoiYViecLam>> GoiYAsync(NguoiHienTai nguoi, int top)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Applicant)
            throw AppException.Forbidden("Chỉ tài khoản Ứng viên (Applicant) mới xem gợi ý việc làm.");

        var ungVien = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (ungVien == null)
            throw AppException.BadRequest("Hãy cập nhật hồ sơ ứng viên trước khi xem gợi ý việc làm.");

        if (top < 1) top = MacDinh;
        if (top > ToiDa) top = ToiDa;

        var ungCuVien = await _goiY.LayUngCuVienAsync(ungVien.ma_ung_vien, SoUngCuVien);

        var duocGoiY = new List<GoiYViecLam>();
        foreach (var tin in ungCuVien)
        {
            if (ChamDiemGoiY.Cham(ungVien, tin))
                duocGoiY.Add(tin);
        }

        // Điểm cao trước; bằng điểm thì tin mới đăng trước
        return duocGoiY
            .OrderByDescending(t => t.diem_phu_hop)
            .ThenByDescending(t => t.ngay_dang)
            .Take(top)
            .ToList();
    }
}