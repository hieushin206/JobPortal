using System.Globalization;
using DAL;
using Model;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BLL;

public class PdfBusiness : IPdfBusiness
{
    private const string Font = "Arial";
    private static readonly string[] TatCaTrangThaiDon =
        { "Applied", "Screening", "Interview", "Offer", "Hired", "Rejected", "Withdrawn" };

    private readonly IThuMoiBusiness _thuMoi;
    private readonly IPhongVanBusiness _phongVan;
    private readonly IBaoCaoRepository _baoCao;

    static PdfBusiness()
    {
        // Giấy phép Community của QuestPDF: miễn phí cho dự án học tập
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public PdfBusiness(IThuMoiBusiness thuMoi, IPhongVanBusiness phongVan, IBaoCaoRepository baoCao)
    {
        _thuMoi = thuMoi;
        _phongVan = phongVan;
        _baoCao = baoCao;
    }

    // ===================== Thư mời nhận việc =====================
    public async Task<TepXuat> ThuMoiAsync(NguoiHienTai nguoi, string maThuMoi)
    {
        var t = await _thuMoi.LayTheoIdAsync(nguoi, maThuMoi); // đã kiểm tra quyền: không có thì 404, không được xem thì 403
        if (t.trang_thai == "Withdrawn")
            throw AppException.Conflict("Thư mời này đã bị thu hồi nên không thể xuất.");

        var pdf = Document.Create(doc =>
        {
            doc.Page(page =>
            {
                Khung(page);
                page.Header().Column(c =>
                {
                    c.Item().Text(string.IsNullOrWhiteSpace(t.ten_cong_ty) ? "—" : t.ten_cong_ty).FontSize(14).Bold();
                    c.Item().PaddingTop(4).LineHorizontal(1);
                });
                page.Content().PaddingVertical(16).Column(c =>
                {
                    c.Spacing(10);
                    c.Item().AlignCenter().Text("THƯ MỜI NHẬN VIỆC").FontSize(20).Bold();
                    c.Item().Text($"Kính gửi: {t.ho_ten_ung_vien}").Bold();
                    c.Item().Text($"Chúng tôi vui mừng thông báo bạn đã trúng tuyển vị trí \"{t.tieu_de}\" tại {t.ten_cong_ty}.");
                    c.Item().Table(bang =>
                    {
                        bang.ColumnsDefinition(x => { x.ConstantColumn(150); x.RelativeColumn(); });
                        Dong(bang, "Vị trí", t.tieu_de);
                        Dong(bang, "Mức lương", TienLuong(t.muc_luong));
                        Dong(bang, "Ngày bắt đầu", Ngay(t.ngay_bat_dau));
                        Dong(bang, "Hạn phản hồi", Ngay(t.han_phan_hoi));
                        Dong(bang, "Mã thư mời", t.ma_thu_moi);
                    });
                    if (!string.IsNullOrWhiteSpace(t.ghi_chu))
                        c.Item().Text($"Ghi chú: {t.ghi_chu}");
                    c.Item().Text("Vui lòng phản hồi trước hạn nêu trên. Thư mời này có hiệu lực đến hết hạn phản hồi.");
                    c.Item().PaddingTop(30).AlignRight().Text("Đại diện nhà tuyển dụng").Italic();
                });
                ChanTrang(page);
            });
        }).GeneratePdf();

        return new TepXuat { NoiDung = pdf, TenTep = $"thu-moi-{t.ma_thu_moi}.pdf", LoaiNoiDung = "application/pdf" };
    }

    // ===================== Phiếu lịch phỏng vấn =====================
    public async Task<TepXuat> PhieuPhongVanAsync(NguoiHienTai nguoi, string maPhongVan)
    {
        var p = await _phongVan.LayTheoIdAsync(nguoi, maPhongVan);
        if (p.trang_thai == "Cancelled")
            throw AppException.Conflict("Buổi phỏng vấn này đã bị huỷ nên không thể xuất phiếu.");

        var gioVn = p.thoi_gian_hen.AddHours(7);

        var pdf = Document.Create(doc =>
        {
            doc.Page(page =>
            {
                Khung(page);
                page.Header().Column(c =>
                {
                    c.Item().Text(string.IsNullOrWhiteSpace(p.ten_cong_ty) ? "—" : p.ten_cong_ty).FontSize(14).Bold();
                    c.Item().PaddingTop(4).LineHorizontal(1);
                });
                page.Content().PaddingVertical(16).Column(c =>
                {
                    c.Spacing(10);
                    c.Item().AlignCenter().Text("PHIẾU LỊCH PHỎNG VẤN").FontSize(20).Bold();
                    c.Item().Text($"Ứng viên: {p.ho_ten_ung_vien}").Bold();
                    c.Item().Table(bang =>
                    {
                        bang.ColumnsDefinition(x => { x.ConstantColumn(150); x.RelativeColumn(); });
                        Dong(bang, "Vị trí", p.tieu_de);
                        Dong(bang, "Thời gian", gioVn.ToString("HH:mm 'ngày' dd/MM/yyyy", CultureInfo.InvariantCulture) + " (giờ Việt Nam, UTC+7)");
                        Dong(bang, "Thời lượng", $"{p.thoi_luong_phut} phút");
                        Dong(bang, "Hình thức", p.hinh_thuc);
                        Dong(bang, "Địa điểm / liên kết", p.dia_diem);
                        Dong(bang, "Người phỏng vấn", p.nguoi_phong_van);
                        Dong(bang, "Mã buổi phỏng vấn", p.ma_phong_van);
                    });
                    c.Item().Text("Vui lòng có mặt đúng giờ và mang theo giấy tờ tuỳ thân.");
                });
                ChanTrang(page);
            });
        }).GeneratePdf();

        return new TepXuat { NoiDung = pdf, TenTep = $"phieu-phong-van-{p.ma_phong_van}.pdf", LoaiNoiDung = "application/pdf" };
    }

    // ===================== Báo cáo tổng hợp =====================
    public async Task<TepXuat> BaoCaoAsync(NguoiHienTai nguoi)
    {
        if (nguoi == null || !nguoi.DaDangNhap)
            throw AppException.Unauthorized("Vui lòng đăng nhập.");
        if (nguoi.vai_tro != VaiTro.Admin && nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ Admin hoặc Employer được xuất báo cáo.");

        var phamVi = nguoi.LaAdmin ? null : nguoi.ma_nguoi_dung;
        var tq = await _baoCao.TongQuanAsync(phamVi) ?? new BaoCaoTongQuan();
        var theoTrangThai = (await _baoCao.PipelineAsync(phamVi)).ToDictionary(x => x.trang_thai, x => x.so_luong);
        var bayGio = DateTime.UtcNow.AddHours(7);

        var pdf = Document.Create(doc =>
        {
            doc.Page(page =>
            {
                Khung(page);
                page.Header().Column(c =>
                {
                    c.Item().Text("BÁO CÁO TỔNG HỢP TUYỂN DỤNG").FontSize(18).Bold();
                    c.Item().Text(nguoi.LaAdmin ? "Phạm vi: toàn hệ thống" : "Phạm vi: dữ liệu của nhà tuyển dụng").FontSize(10);
                    c.Item().Text("Lập lúc " + bayGio.ToString("HH:mm dd/MM/yyyy", CultureInfo.InvariantCulture) + " (giờ Việt Nam, UTC+7)").FontSize(10);
                    c.Item().PaddingTop(4).LineHorizontal(1);
                });
                page.Content().PaddingVertical(14).Column(c =>
                {
                    c.Spacing(12);
                    c.Item().Text("1. Số liệu tổng quan").Bold().FontSize(13);
                    c.Item().Table(bang =>
                    {
                        bang.ColumnsDefinition(x => { x.RelativeColumn(); x.ConstantColumn(90); });
                        Dong(bang, "Tổng số tin tuyển dụng", tq.tong_tin.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Tin đang đăng", tq.tin_dang_dang.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Tin chờ duyệt", tq.tin_cho_duyet.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Số công ty", tq.tong_cong_ty.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Số ứng viên đã nộp đơn", tq.tong_ung_vien.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Tổng số đơn ứng tuyển", tq.tong_don.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Số người đã nhận việc", tq.da_nhan_viec.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Phỏng vấn sắp tới", tq.phong_van_sap_toi.ToString(CultureInfo.InvariantCulture));
                        Dong(bang, "Thư mời chờ phản hồi", tq.offer_cho_phan_hoi.ToString(CultureInfo.InvariantCulture));
                    });

                    c.Item().PaddingTop(6).Text("2. Đơn ứng tuyển theo trạng thái").Bold().FontSize(13);
                    c.Item().Table(bang =>
                    {
                        bang.ColumnsDefinition(x => { x.RelativeColumn(); x.ConstantColumn(90); });
                        foreach (var tt in TatCaTrangThaiDon)
                            Dong(bang, tt, (theoTrangThai.TryGetValue(tt, out var n) ? n : 0).ToString(CultureInfo.InvariantCulture));
                    });
                });
                ChanTrang(page);
            });
        }).GeneratePdf();

        return new TepXuat
        {
            NoiDung = pdf,
            TenTep = $"bao-cao-tong-hop-{bayGio:yyyyMMdd-HHmm}.pdf",
            LoaiNoiDung = "application/pdf"
        };
    }

    // ===================== Hàm dùng chung =====================
    private static void Khung(PageDescriptor page)
    {
        page.Size(PageSizes.A4);
        page.Margin(40);
        page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Font));
    }

    private static void ChanTrang(PageDescriptor page)
    {
        page.Footer().AlignCenter().Text(x =>
        {
            x.Span("Trang ").FontSize(9);
            x.CurrentPageNumber().FontSize(9);
            x.Span(" / ").FontSize(9);
            x.TotalPages().FontSize(9);
        });
    }

    private static void Dong(TableDescriptor bang, string nhan, string giaTri)
    {
        bang.Cell().Border(0.5f).Padding(5).Text(nhan).Bold();
        bang.Cell().Border(0.5f).Padding(5).Text(string.IsNullOrWhiteSpace(giaTri) ? "—" : giaTri);
    }

    private static string Ngay(DateTime? d) => d.HasValue ? d.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : null;

    private static string TienLuong(decimal? tien)
    {
        if (!tien.HasValue) return null;
        // định dạng thủ công (dấu chấm ngăn cách nghìn) để không phụ thuộc dữ liệu văn hoá của máy
        return tien.Value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".") + " VND";
    }
}