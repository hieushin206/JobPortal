using DAL;
using Model;
using System.Security.Cryptography;
using System.Text;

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

        var hoTen = InputSanitizer.LamSach(r.ho_ten);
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
    // ===================== VIỆC 9.3: QUÊN / ĐẶT LẠI / ĐỔI MẬT KHẨU =====================

    private const int SoPhutHetHanDatLai = 30;

    public async Task<string> QuenMatKhauAsync(string email)
    {
        var nd = await _nguoiDung.LayTheoEmailAsync(email.Trim().ToLowerInvariant());
        if (nd == null || !nd.dang_hoat_dong) return null;

        var token = TaoTokenNgauNhien();
        // Chỉ lưu SHA-256 của token. Lộ bảng dat_lai_mat_khau cũng không dùng được để đặt lại mật khẩu.
        await _nguoiDung.TaoTokenDatLaiAsync(BamSha256(token), nd.ma_nguoi_dung, SoPhutHetHanDatLai);
        return token;
    }

    public async Task DatLaiMatKhauAsync(string token, string matKhauMoi)
    {
        var soDong = await _nguoiDung.DatLaiMatKhauBangTokenAsync(
            BamSha256((token ?? "").Trim()), _matKhau.Hash(matKhauMoi));

        if (soDong == 0)
            throw AppException.BadRequest("Liên kết đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.");
    }

    public async Task DoiMatKhauAsync(string ma, string matKhauCu, string matKhauMoi)
    {
        var nd = await _nguoiDung.LayTheoIdAsync(ma);
        if (nd == null) throw AppException.NotFound("Không tìm thấy người dùng.");
        if (!nd.dang_hoat_dong) throw AppException.Forbidden("Tài khoản đã bị khoá. Vui lòng liên hệ quản trị viên.");

        // Thủ tục lay_theo_id không trả mat_khau, nên đọc lại theo tên đăng nhập (tên đăng nhập không chứa @ nên không trùng email).
        var day = await _nguoiDung.LayTheoDangNhapAsync(nd.ten_dang_nhap);
        if (day == null || !_matKhau.Verify(matKhauCu, day.mat_khau))
            throw AppException.BadRequest("Mật khẩu hiện tại không đúng.");

        if (matKhauCu == matKhauMoi)
            throw AppException.BadRequest("Mật khẩu mới phải khác mật khẩu hiện tại.");

        await _nguoiDung.DoiMatKhauAsync(ma, _matKhau.Hash(matKhauMoi));
    }

    private static string TaoTokenNgauNhien()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);   // 256 bit ngẫu nhiên
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');   // an toàn khi đặt vào URL
    }

    private static string BamSha256(string chuoi)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(chuoi))).ToLowerInvariant();   // 64 ký tự hex
    }
    // ===================== VIỆC 10.1: QUẢN TRỊ NGƯỜI DÙNG (CHỈ ADMIN) =====================

    public async Task<ResponseModel> TimKiemAsync(TimKiemNguoiDungRequest r)
    {
        var kq = await _nguoiDung.TimKiemAsync(r.page, r.pageSize, r.tu_khoa, r.vai_tro);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    public async Task DatHoatDongAsync(string maAdmin, string ma, bool dangHoatDong)
    {
        if (maAdmin == ma)
            throw AppException.BadRequest("Không thể tự khoá hoặc mở khoá tài khoản của chính mình.");

        var soDong = await _nguoiDung.DatHoatDongAsync(ma, dangHoatDong);
        if (soDong == 0) throw AppException.NotFound("Không tìm thấy người dùng.");
    }

    public async Task XoaAsync(string maAdmin, string ma)
    {
        if (maAdmin == ma)
            throw AppException.BadRequest("Không thể tự xoá tài khoản của chính mình.");

        var soDong = await _nguoiDung.XoaMemAsync(ma);
        if (soDong == 0) throw AppException.NotFound("Không tìm thấy người dùng.");
    }
}