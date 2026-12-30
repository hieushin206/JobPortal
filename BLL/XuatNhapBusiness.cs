using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using DAL;
using Model;

namespace BLL;

public class XuatNhapBusiness : IXuatNhapBusiness
{
    public const string LoaiXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string LoaiCsv = "text/csv";

    private const int ToiDaDong = 1000;
    private const long ToiDaByte = 5L * 1024 * 1024;

    private static readonly string[] CotNhap =
    {
        "tieu_de", "mo_ta", "yeu_cau", "ky_nang", "dia_diem", "loai_hinh", "luong_toi_thieu", "luong_toi_da", "han_nop"
    };

    private static readonly string[] DinhDangNgay =
    {
        "yyyy-MM-dd", "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss'Z'",
        "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "dd/MM/yyyy HH:mm:ss"
    };

    private readonly IXuatDuLieuRepository _xuat;
    private readonly ITinTuyenDungBusiness _tin;
    private readonly ICongTyRepository _congTy;

    public XuatNhapBusiness(IXuatDuLieuRepository xuat, ITinTuyenDungBusiness tin, ICongTyRepository congTy)
    {
        _xuat = xuat;
        _tin = tin;
        _congTy = congTy;
    }

    // ------------------------------------------------------------------ XUẤT

    public async Task<TepXuat> XuatTinAsync(NguoiHienTai nguoi, string dinhDang)
    {
        var csv = LayDinhDang(dinhDang);
        var ds = await _xuat.LietKeTinAsync(MaChuSo(nguoi));

        string[] cot =
        {
            "ma_tin", "tieu_de", "ten_cong_ty", "dia_diem", "loai_hinh", "ky_nang", "luong_toi_thieu", "luong_toi_da",
            "trang_thai", "han_nop", "ngay_tao"
        };
        var dong = ds.Select(t => new object[]
        {
            t.ma_tin, t.tieu_de, t.ten_cong_ty, t.dia_diem, t.loai_hinh, t.ky_nang, t.luong_toi_thieu, t.luong_toi_da,
            t.trang_thai, t.han_nop, t.ngay_tao
        });
        return TaoTep("tin-tuyen-dung", "Tin tuyển dụng", csv, cot, dong);
    }

    public async Task<TepXuat> XuatDonAsync(NguoiHienTai nguoi, string dinhDang)
    {
        var csv = LayDinhDang(dinhDang);
        var ds = await _xuat.LietKeDonAsync(MaChuSo(nguoi));

        string[] cot =
        {
            "ma_don", "tieu_de_tin", "ten_cong_ty", "ho_ten_ung_vien", "email", "so_dien_thoai", "ten_cv",
            "trang_thai", "ngay_nop", "ngay_cap_nhat"
        };
        var dong = ds.Select(d => new object[]
        {
            d.ma_don, d.tieu_de, d.ten_cong_ty, d.ho_ten_ung_vien, d.email, d.so_dien_thoai, d.ten_cv,
            d.trang_thai, d.ngay_nop, d.ngay_cap_nhat
        });
        return TaoTep("don-ung-tuyen", "Đơn ứng tuyển", csv, cot, dong);
    }

    public TepXuat TaoMauNhapTin(NguoiHienTai nguoi)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ Employer được tải tệp mẫu nhập tin.");

        var vd = new object[]
        {
            "Lập trình viên .NET", "Phát triển và bảo trì API cho hệ thống tuyển dụng.", "Tối thiểu 2 năm kinh nghiệm",
            "C#, SQL Server", "Hà Nội", "Full-time", 15000000m, 25000000m, DateTime.UtcNow.AddMonths(3).Date
        };
        return TaoTep("mau-nhap-tin", "Nhập tin", false, CotNhap, new[] { vd });
    }

    /// <summary>Employer chỉ thấy dữ liệu của mình (trả về mã của họ), Admin thấy tất cả (trả về null).</summary>
    private static string MaChuSo(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.DaDangNhap)
            throw AppException.Unauthorized("Bạn chưa đăng nhập.");
        if (nguoi.LaAdmin) return null;
        if (nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Bạn không có quyền xuất dữ liệu này.");
        return nguoi.ma_nguoi_dung;
    }

    private static bool LayDinhDang(string dinhDang)
    {
        var d = string.IsNullOrWhiteSpace(dinhDang) ? "xlsx" : dinhDang.Trim().ToLowerInvariant();
        if (d != "xlsx" && d != "csv")
            throw AppException.BadRequest("Định dạng không hợp lệ. Hợp lệ: xlsx hoặc csv.");
        return d == "csv";
    }

    private static TepXuat TaoTep(string tien_to, string tenSheet, bool csv, string[] cot, IEnumerable<object[]> dong)
    {
        var dau = tien_to + "-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        return csv
            ? new TepXuat { NoiDung = VietCsv(cot, dong), TenTep = dau + ".csv", LoaiNoiDung = LoaiCsv }
            : new TepXuat { NoiDung = VietExcel(tenSheet, cot, dong), TenTep = dau + ".xlsx", LoaiNoiDung = LoaiXlsx };
    }

    /// <summary>Chống chèn công thức: ô văn bản bắt đầu bằng = + - @ thì thêm dấu ' đứng trước.</summary>
    private static string An(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var c = s[0];
        return (c == '=' || c == '+' || c == '-' || c == '@' || c == '\t' || c == '\r') ? "'" + s : s;
    }

    private static byte[] VietExcel(string tenSheet, string[] cot, IEnumerable<object[]> dong)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(tenSheet);
        for (var i = 0; i < cot.Length; i++) ws.Cell(1, i + 1).Value = cot[i];
        ws.Row(1).Style.Font.Bold = true;

        var r = 2;
        foreach (var d in dong)
        {
            for (var c = 0; c < d.Length; c++)
            {
                var o = d[c];
                var cell = ws.Cell(r, c + 1);
                if (o == null) continue;
                if (o is string s) cell.Value = An(s);
                else if (o is DateTime dt)
                {
                    cell.Value = dt;
                    cell.Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
                }
                else if (o is decimal m) cell.Value = m;
                else cell.Value = Convert.ToString(o, CultureInfo.InvariantCulture);
            }
            r++;
        }
        ws.Columns().AdjustToContents(1, Math.Min(r, 200));

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static byte[] VietCsv(string[] cot, IEnumerable<object[]> dong)
    {
        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture);
        using var ms = new MemoryStream();
        // UTF-8 có BOM để Excel hiển thị đúng tiếng Việt khi mở tệp .csv
        using (var w = new StreamWriter(ms, new UTF8Encoding(true), 1024, true))
        using (var csv = new CsvWriter(w, cfg))
        {
            foreach (var c in cot) csv.WriteField(c);
            csv.NextRecord();
            foreach (var d in dong)
            {
                foreach (var o in d)
                {
                    if (o == null) csv.WriteField("");
                    else if (o is string s) csv.WriteField(An(s));
                    else if (o is DateTime dt) csv.WriteField(dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    else csv.WriteField(Convert.ToString(o, CultureInfo.InvariantCulture));
                }
                csv.NextRecord();
            }
        }
        return ms.ToArray();
    }

    // ------------------------------------------------------------------ NHẬP

    public async Task<KetQuaNhap> NhapTinAsync(NguoiHienTai nguoi, string maCongTy, string tenTep, Stream noiDung)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ Employer được nhập tin.");
        if (string.IsNullOrWhiteSpace(maCongTy))
            throw AppException.BadRequest("Thiếu mã công ty (ma_cong_ty).");

        var cty = await _congTy.LayTheoIdAsync(maCongTy);
        if (cty == null)
            throw AppException.NotFound("Không tìm thấy công ty.");
        if (cty.ma_chu_so_huu != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được nhập tin cho công ty của mình.");

        var duoi = Path.GetExtension(tenTep ?? "").ToLowerInvariant();
        if (duoi != ".xlsx" && duoi != ".csv")
            throw AppException.BadRequest("Chỉ chấp nhận tệp .xlsx hoặc .csv.");

        using var bo = new MemoryStream();
        await noiDung.CopyToAsync(bo);
        if (bo.Length == 0)
            throw AppException.BadRequest("Tệp tải lên bị rỗng.");
        if (bo.Length > ToiDaByte)
            throw AppException.BadRequest("Tệp vượt quá 5 MB.");
        var byteTep = bo.ToArray();

        var dongDuLieu = duoi == ".csv" ? DocCsv(byteTep) : DocExcel(byteTep);
        if (dongDuLieu.Count == 0)
            throw AppException.BadRequest("Tệp không có dòng dữ liệu nào.");

        var kq = new KetQuaNhap();
        foreach (var d in dongDuLieu)
        {
            kq.tong++;
            var soDong = int.Parse(d["#dong"], CultureInfo.InvariantCulture);
            try
            {
                if (d.ContainsKey("#loi"))
                    throw AppException.BadRequest(d["#loi"]);

                var yc = new TinTuyenDungRequest
                {
                    ma_cong_ty = maCongTy,
                    tieu_de = d["tieu_de"],
                    mo_ta = d["mo_ta"],
                    yeu_cau = d["yeu_cau"],
                    ky_nang = d["ky_nang"],
                    dia_diem = d["dia_diem"],
                    loai_hinh = d["loai_hinh"],
                    luong_toi_thieu = DocSo(d["luong_toi_thieu"], "luong_toi_thieu"),
                    luong_toi_da = DocSo(d["luong_toi_da"], "luong_toi_da"),
                    han_nop = DocNgay(d["han_nop"], "han_nop")
                };
                KiemTraDuLieu(yc);

                // Mỗi dòng đi qua đúng các quy tắc của việc tạo tin thông thường
                await _tin.TaoAsync(nguoi, yc);
                kq.thanh_cong++;
            }
            catch (AppException ex)
            {
                kq.that_bai++;
                kq.loi.Add(new LoiNhap { dong = soDong, thong_bao = ex.Message });
            }
        }
        return kq;
    }

    private static void KiemTraDuLieu(TinTuyenDungRequest yc)
    {
        var loi = new List<ValidationResult>();
        if (Validator.TryValidateObject(yc, new ValidationContext(yc), loi, true)) return;
        throw AppException.BadRequest(string.Join(" ", loi.Select(l => l.ErrorMessage)));
    }

    private static decimal? DocSo(string s, string cot)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (decimal.TryParse(s.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var v)) return v;
        throw AppException.BadRequest("Cột " + cot + " phải là số.");
    }

    private static DateTime? DocNgay(string s, string cot)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (DateTime.TryParseExact(s.Trim(), DinhDangNgay, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var v))
            return v;
        throw AppException.BadRequest("Cột " + cot + " phải có dạng yyyy-MM-dd hoặc dd/MM/yyyy.");
    }

    private static List<Dictionary<string, string>> DocCsv(byte[] byteTep)
    {
        // Tệp văn bản thật không chứa byte 0; tệp nhị phân đổi đuôi thành .csv bị chặn ở đây
        var kiemTra = Math.Min(byteTep.Length, 4096);
        for (var i = 0; i < kiemTra; i++)
            if (byteTep[i] == 0)
                throw AppException.BadRequest("Tệp không phải văn bản CSV hợp lệ.");

        string van;
        try
        {
            van = new UTF8Encoding(false, true).GetString(byteTep);
        }
        catch (DecoderFallbackException)
        {
            throw AppException.BadRequest("Tệp CSV phải được lưu bằng mã hoá UTF-8.");
        }
        if (van.Length > 0 && van[0] == '\uFEFF') van = van.Substring(1);

        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            PrepareHeaderForMatch = a => (a.Header ?? "").Trim().ToLowerInvariant(),
            MissingFieldFound = null,
            BadDataFound = null,
            DetectDelimiter = true   // Excel tiếng Việt thường lưu CSV với dấu chấm phẩy
        };

        var kq = new List<Dictionary<string, string>>();
        try
        {
            using var doc = new StringReader(van);
            using var csv = new CsvReader(doc, cfg);
            if (!csv.Read() || !csv.ReadHeader() || csv.HeaderRecord == null)
                throw AppException.BadRequest("Tệp không có dòng tiêu đề cột.");

            var tieuDe = csv.HeaderRecord.Select(h => (h ?? "").Trim().ToLowerInvariant()).ToList();
            YeuCauCotBatBuoc(tieuDe);

            while (csv.Read())
            {
                if (kq.Count >= ToiDaDong)
                    throw AppException.BadRequest("Tệp có nhiều hơn " + ToiDaDong + " dòng dữ liệu.");
                var d = new Dictionary<string, string>
                {
                    ["#dong"] = csv.Parser.Row.ToString(CultureInfo.InvariantCulture)
                };
                foreach (var c in CotNhap)
                    d[c] = csv.TryGetField<string>(c, out var v) ? v : null;
                kq.Add(d);
            }
        }
        catch (CsvHelperException)
        {
            throw AppException.BadRequest("Tệp CSV không đúng định dạng.");
        }
        return kq;
    }

    private static List<Dictionary<string, string>> DocExcel(byte[] byteTep)
    {
        // Tệp .xlsx thật là một tệp ZIP, luôn bắt đầu bằng 'PK' 03 04
        if (byteTep.Length < 4 || byteTep[0] != 0x50 || byteTep[1] != 0x4B || byteTep[2] != 0x03 || byteTep[3] != 0x04)
            throw AppException.BadRequest("Tệp không phải Excel .xlsx hợp lệ.");

        XLWorkbook wb;
        try
        {
            wb = new XLWorkbook(new MemoryStream(byteTep));
        }
        catch (Exception)
        {
            throw AppException.BadRequest("Không đọc được tệp Excel (tệp hỏng hoặc không đúng định dạng).");
        }

        using (wb)
        {
            var ws = wb.Worksheets.FirstOrDefault();
            if (ws == null)
                throw AppException.BadRequest("Tệp Excel không có trang tính nào.");

            var cot = new Dictionary<string, int>();
            foreach (var o in ws.Row(1).CellsUsed())
                cot[o.GetString().Trim().ToLowerInvariant()] = o.Address.ColumnNumber;
            YeuCauCotBatBuoc(cot.Keys);

            var cuoi = ws.LastRowUsed()?.RowNumber() ?? 1;
            if (cuoi - 1 > ToiDaDong)
                throw AppException.BadRequest("Tệp có nhiều hơn " + ToiDaDong + " dòng dữ liệu.");

            var kq = new List<Dictionary<string, string>>();
            for (var r = 2; r <= cuoi; r++)
            {
                var d = new Dictionary<string, string> { ["#dong"] = r.ToString(CultureInfo.InvariantCulture) };
                var coDuLieu = false;
                foreach (var c in CotNhap)
                {
                    if (!cot.TryGetValue(c, out var soCot)) { d[c] = null; continue; }
                    var o = ws.Cell(r, soCot);
                    if (o.IsEmpty()) { d[c] = null; continue; }
                    coDuLieu = true;
                    if (o.HasFormula)
                    {
                        d["#loi"] = "Cột " + c + " chứa công thức, không được phép nhập công thức.";
                        d[c] = null;
                        continue;
                    }
                    d[c] = DocO(o);
                }
                if (coDuLieu) kq.Add(d);   // bỏ qua dòng trống hoàn toàn
            }
            return kq;
        }
    }

    private static string DocO(IXLCell o)
    {
        if (o.DataType == XLDataType.DateTime)
            return o.GetDateTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        if (o.DataType == XLDataType.Number)
            return o.GetDouble().ToString("R", CultureInfo.InvariantCulture);
        return o.GetString();
    }

    private static void YeuCauCotBatBuoc(IEnumerable<string> tieuDe)
    {
        var co = new HashSet<string>(tieuDe);
        var thieu = new[] { "tieu_de", "mo_ta" }.Where(c => !co.Contains(c)).ToList();
        if (thieu.Count > 0)
            throw AppException.BadRequest("Thiếu cột bắt buộc: " + string.Join(", ", thieu) + ".");
    }
}