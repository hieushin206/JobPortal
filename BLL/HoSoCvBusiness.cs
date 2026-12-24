using System.Text.RegularExpressions;
using DAL;
using Model;

namespace BLL;

public class HoSoCvBusiness : IHoSoCvBusiness
{
    public const string ThuMuc = "resumes";
    private const int ToiDaMoiUngVien = 10;

    private readonly IHoSoCvRepository _cv;
    private readonly IUngVienRepository _ungVien;
    private readonly IFileStorage _luuTru;
    private readonly CauHinhLuuTru _cauHinh;

    public HoSoCvBusiness(IHoSoCvRepository cv, IUngVienRepository ungVien, IFileStorage luuTru, CauHinhLuuTru cauHinh)
    {
        _cv = cv;
        _ungVien = ungVien;
        _luuTru = luuTru;
        _cauHinh = cauHinh;
    }

    public async Task<HoSoCv> TaiLenAsync(NguoiHienTai nguoi, string tieuDe, string tenFile, Stream noiDung)
    {
        YeuCauUngVien(nguoi);

        var uv = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (uv == null)
            throw AppException.BadRequest("Hãy tạo hồ sơ ứng viên trước khi tải CV.");
        if (await _cv.DemAsync(uv.ma_ung_vien) >= ToiDaMoiUngVien)
            throw AppException.Conflict("Bạn chỉ được lưu tối đa " + ToiDaMoiUngVien + " CV. Hãy xoá bớt CV cũ.");

        // Đọc vào bộ nhớ (có chặn dung lượng) để kiểm tra nội dung thật trước khi ghi ra đĩa
        using var boDem = await DocToiDaAsync(noiDung, _cauHinh.DungLuongToiDa);
        var duoi = KiemTraTepCv.KiemTra(tenFile, boDem);

        boDem.Position = 0;
        var tenLuu = await _luuTru.LuuAsync(ThuMuc, boDem, duoi);
        try
        {
            var tenGoc = LamSachTenFile(tenFile, duoi);
            var tenCv = InputSanitizer.LamSachHoacNull(tieuDe) ?? tenGoc;
            if (tenCv.Length > 200) tenCv = tenCv.Substring(0, 200);

            var cv = new HoSoCv
            {
                ma_cv = "cv-" + Guid.NewGuid().ToString("N"),
                ma_ung_vien = uv.ma_ung_vien,
                ten_cv = tenCv,
                ten_file_goc = tenGoc,
                ten_file_luu = tenLuu,
                loai_noi_dung = KiemTraTepCv.LoaiNoiDung[duoi],   // do server quyết định, không tin Content-Type của client
                dung_luong = boDem.Length
            };

            if (!await _cv.TaoAsync(cv, ToiDaMoiUngVien))
                throw AppException.Conflict("Bạn chỉ được lưu tối đa " + ToiDaMoiUngVien + " CV. Hãy xoá bớt CV cũ.");

            return await _cv.LayTheoIdAsync(cv.ma_cv);
        }
        catch
        {
            _luuTru.Xoa(ThuMuc, tenLuu);   // không để lại tệp mồ côi khi ghi cơ sở dữ liệu thất bại
            throw;
        }
    }

    public async Task<List<HoSoCv>> LietKeCuaToiAsync(NguoiHienTai nguoi)
    {
        YeuCauUngVien(nguoi);
        var uv = await _ungVien.LayTheoNguoiDungAsync(nguoi.ma_nguoi_dung);
        if (uv == null) return new List<HoSoCv>();
        return await _cv.LietKeAsync(uv.ma_ung_vien);
    }

    public async Task<TepTaiXuong> TaiXuongAsync(NguoiHienTai nguoi, string ma)
    {
        var cv = await _cv.LayTheoIdAsync(ma);
        if (cv == null)
            throw AppException.NotFound("Không tìm thấy CV.");

        var duocPhep = nguoi.LaAdmin;
        if (!duocPhep && nguoi.vai_tro == VaiTro.Applicant)
        {
            duocPhep = cv.ma_nguoi_dung == nguoi.ma_nguoi_dung;
            // Chủ CV đã xoá thì với họ CV không còn tồn tại
            if (duocPhep && cv.da_xoa)
                throw AppException.NotFound("Không tìm thấy CV.");
        }
        else if (!duocPhep && nguoi.vai_tro == VaiTro.Employer)
        {
            // Chỉ khi CV được nộp kèm đơn ứng tuyển vào tin của chính nhà tuyển dụng này
            duocPhep = await _cv.NhaTuyenDungXemDuocAsync(ma, nguoi.ma_nguoi_dung);
        }

        if (!duocPhep)
            throw AppException.Forbidden("Bạn không có quyền tải CV này.");

        return new TepTaiXuong
        {
            NoiDung = _luuTru.MoDoc(ThuMuc, cv.ten_file_luu),
            TenFile = cv.ten_file_goc,
            LoaiNoiDung = cv.loai_noi_dung
        };
    }

    public async Task XoaAsync(NguoiHienTai nguoi, string ma)
    {
        YeuCauUngVien(nguoi);
        var cv = await _cv.LayTheoIdAsync(ma);
        if (cv == null || cv.da_xoa)
            throw AppException.NotFound("Không tìm thấy CV.");
        if (cv.ma_nguoi_dung != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được xoá CV của mình.");

        // Xoá mềm: tệp vẫn được giữ vì CV có thể đang gắn với đơn ứng tuyển
        if (await _cv.XoaMemAsync(ma) == 0)
            throw AppException.NotFound("Không tìm thấy CV.");
    }

    /// <summary>Đọc luồng vào bộ nhớ nhưng dừng và báo lỗi ngay khi vượt dung lượng cho phép.</summary>
    private static async Task<MemoryStream> DocToiDaAsync(Stream nguon, long toiDa)
    {
        var kq = new MemoryStream();
        var dem = new byte[81920];
        long tong = 0;
        int n;
        while ((n = await nguon.ReadAsync(dem, 0, dem.Length)) > 0)
        {
            tong += n;
            if (tong > toiDa)
            {
                kq.Dispose();
                throw AppException.BadRequest("Tệp vượt quá dung lượng cho phép (" + (toiDa / 1024 / 1024) + " MB).");
            }
            kq.Write(dem, 0, n);
        }
        return kq;
    }

    /// <summary>Chỉ giữ tên (bỏ đường dẫn), thay ký tự lạ bằng dấu gạch dưới, giới hạn độ dài.</summary>
    private static string LamSachTenFile(string tenFile, string duoi)
    {
        var ten = Path.GetFileName(tenFile ?? "");
        ten = Regex.Replace(ten, @"[^\p{L}\p{N}\.\-_ ()]", "_");
        if (ten.Length > 200) ten = ten.Substring(ten.Length - 200);
        return ten.Length == 0 ? "cv" + duoi : ten;
    }

    private static void YeuCauUngVien(NguoiHienTai nguoi)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Applicant)
            throw AppException.Forbidden("Chỉ tài khoản Ứng viên (Applicant) mới quản lý CV của mình.");
    }
}