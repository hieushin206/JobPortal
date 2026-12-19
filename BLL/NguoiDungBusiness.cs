using DAL;
using Model;

namespace BLL;

public class NguoiDungBusiness : INguoiDungBusiness
{
    private readonly INguoiDungRepository _nguoiDung;
    private readonly IPasswordService _matKhau;
    private readonly ITokenService _token;

    public NguoiDungBusiness(INguoiDungRepository nguoiDung, IPasswordService matKhau, ITokenService token)
    {
        _nguoiDung = nguoiDung;
        _matKhau = matKhau;
        _token = token;
    }

    public async Task<NguoiDung> DangKyAsync(RegisterRequest r)
    {
        // Kiểm tra lại ở BLL dù API đã kiểm tra: không bao giờ cho tự đăng ký Admin
        if (r.vai_tro != "Applicant" && r.vai_tro != "Employer")
            throw AppException.BadRequest("Vai trò không hợp lệ. Chỉ được đăng ký Applicant hoặc Employer.");

        var hoTen = (r.ho_ten ?? "").Trim();
        if (hoTen.Length == 0)
            throw AppException.BadRequest("Họ tên không được để trống.");

        var email = r.email.Trim().ToLowerInvariant();
        var tenDangNhap = r.ten_dang_nhap.Trim();

        if (await _nguoiDung.LayTheoDangNhapAsync(tenDangNhap) != null)
            throw AppException.Conflict("Tên đăng nhập đã tồn tại.");
        if (await _nguoiDung.LayTheoEmailAsync(email) != null)
            throw AppException.Conflict("Email đã được sử dụng.");

        var nd = new NguoiDung
        {
            ma_nguoi_dung = "u-" + Guid.NewGuid().ToString("N"),
            ho_ten = hoTen,
            email = email,
            ten_dang_nhap = tenDangNhap,
            mat_khau = _matKhau.Hash(r.mat_khau),
            vai_tro = r.vai_tro,
            so_dien_thoai = string.IsNullOrWhiteSpace(r.so_dien_thoai) ? null : r.so_dien_thoai.Trim(),
            dang_hoat_dong = true
        };
        await _nguoiDung.TaoAsync(nd);

        // Đọc lại từ CSDL: thủ tục lay_theo_id không trả cột mat_khau
        return await _nguoiDung.LayTheoIdAsync(nd.ma_nguoi_dung);
    }

    public async Task<DangNhapResponse> DangNhapAsync(LoginRequest r)
    {
        var nd = await _nguoiDung.LayTheoDangNhapAsync(r.ten_dang_nhap.Trim());

        // Luôn gọi Verify (kể cả khi không có tài khoản) để thời gian phản hồi không lộ tài khoản nào tồn tại.
        // Sai tên đăng nhập và sai mật khẩu cũng dùng chung một thông báo.
        var dung = _matKhau.Verify(r.mat_khau, nd?.mat_khau);
        if (nd == null || !dung)
            throw AppException.Unauthorized("Tài khoản hoặc mật khẩu không đúng.");

        if (!nd.dang_hoat_dong)
            throw AppException.Forbidden("Tài khoản đã bị khoá. Vui lòng liên hệ quản trị viên.");

        var (token, hetHan) = _token.TaoToken(nd);
        nd.mat_khau = null;

        return new DangNhapResponse
        {
            token = token,
            het_han_luc = hetHan,
            nguoi_dung = nd
        };
    }

    public async Task<NguoiDung> LayHoSoAsync(string ma)
    {
        var nd = await _nguoiDung.LayTheoIdAsync(ma);
        if (nd == null)
            throw AppException.NotFound("Không tìm thấy tài khoản.");

        // Token còn hạn nhưng tài khoản đã bị khoá sau đó thì không cho dùng nữa
        if (!nd.dang_hoat_dong)
            throw AppException.Forbidden("Tài khoản đã bị khoá. Vui lòng liên hệ quản trị viên.");

        return nd;
    }
}