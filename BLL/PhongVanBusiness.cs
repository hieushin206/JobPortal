using System.Globalization;
using DAL;
using Model;

namespace BLL;

public class PhongVanBusiness : IPhongVanBusiness
{
    private readonly IPhongVanRepository _phongVan;
    private readonly IDonUngTuyenRepository _don;

    public PhongVanBusiness(IPhongVanRepository phongVan, IDonUngTuyenRepository don)
    {
        _phongVan = phongVan;
        _don = don;
    }

    public async Task<PhongVan> DatLichAsync(NguoiHienTai nguoi, DatLichPhongVanRequest r)
    {
        YeuCauEmployer(nguoi);

        var don = await _don.LayTheoIdAsync(r.ma_don);
        if (don == null)
            throw AppException.NotFound("Không tìm thấy đơn ứng tuyển.");
        if (don.ma_nguoi_tao_tin != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được đặt lịch cho đơn ứng tuyển vào tin của mình.");

        var thoiGian = KiemTraKhungGio(r);
        if (don.trang_thai != TrangThaiDon.Screening && don.trang_thai != TrangThaiDon.Interview)
            throw AppException.Conflict("Chỉ đặt lịch phỏng vấn khi đơn đang ở bước Sàng lọc hoặc Phỏng vấn.");

        var pv = TaoTuYeuCau("pv-" + Guid.NewGuid().ToString("N"), thoiGian, r);
        pv.ma_don = don.ma_don;

        var thongBao = ThongBaoMoi.Tao(don.ma_nguoi_dung_ung_vien, "Lịch phỏng vấn mới",
            "Bạn có lịch phỏng vấn vị trí " + don.tieu_de + " vào lúc " + HienThi(thoiGian)
            + " (" + r.thoi_luong_phut + " phút, " + (r.hinh_thuc == TrangThaiPhongVan.Online ? "trực tuyến" : "trực tiếp") + ").");

        var ketQua = await _phongVan.DatLichAsync(pv, nguoi.ma_nguoi_dung, thongBao);
        switch (ketQua)
        {
            case "OK":
                return await LayVaAnNoiBoAsync(nguoi, pv.ma_phong_van);
            case "TRUNG_LICH":
                throw AppException.Conflict("Khung giờ này trùng với một lịch phỏng vấn khác của bạn.");
            default:   // DON_KHONG_HOP_LE: đơn vừa bị đổi trạng thái giữa lúc đặt lịch
                throw AppException.Conflict("Đơn ứng tuyển không còn ở bước Sàng lọc hoặc Phỏng vấn.");
        }
    }

    public async Task<PhongVan> DoiLichAsync(NguoiHienTai nguoi, string ma, DoiLichPhongVanRequest r)
    {
        YeuCauEmployer(nguoi);
        var cu = await LayBuoiCuaToiAsync(nguoi, ma);

        var thoiGian = KiemTraKhungGio(r);
        if (cu.trang_thai != TrangThaiPhongVan.Scheduled)
            throw AppException.Conflict("Chỉ đổi được lịch của buổi phỏng vấn đang ở trạng thái Scheduled.");

        var pv = TaoTuYeuCau(ma, thoiGian, r);
        var thongBao = ThongBaoMoi.Tao(cu.ma_nguoi_dung_ung_vien, "Lịch phỏng vấn thay đổi",
            "Lịch phỏng vấn vị trí " + cu.tieu_de + " được dời sang " + HienThi(thoiGian) + ".");

        var ketQua = await _phongVan.DoiLichAsync(pv, thongBao);
        switch (ketQua)
        {
            case "OK":
                return await LayVaAnNoiBoAsync(nguoi, ma);
            case "TRUNG_LICH":
                throw AppException.Conflict("Khung giờ mới trùng với một lịch phỏng vấn khác của bạn.");
            default:   // KHONG_CON_HEN
                throw AppException.Conflict("Buổi phỏng vấn không còn ở trạng thái Scheduled.");
        }
    }

    public async Task<PhongVan> GhiKetQuaAsync(NguoiHienTai nguoi, string ma, KetQuaPhongVanRequest r)
    {
        YeuCauEmployer(nguoi);
        var pv = await LayBuoiCuaToiAsync(nguoi, ma);
        if (pv.trang_thai != TrangThaiPhongVan.Scheduled)
            throw AppException.Conflict("Chỉ ghi kết quả cho buổi phỏng vấn đang ở trạng thái Scheduled.");

        var thongBao = ThongBaoMoi.Tao(pv.ma_nguoi_dung_ung_vien, "Buổi phỏng vấn đã hoàn tất",
            "Buổi phỏng vấn vị trí " + pv.tieu_de + " đã hoàn tất. Nhà tuyển dụng sẽ sớm phản hồi cho bạn.");

        var soDong = await _phongVan.GhiKetQuaAsync(ma, r.ket_qua, InputSanitizer.LamSachHoacNull(r.nhan_xet), thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Buổi phỏng vấn vừa được thay đổi. Hãy tải lại và thử lại.");

        return await LayVaAnNoiBoAsync(nguoi, ma);
    }

    public async Task<PhongVan> HuyAsync(NguoiHienTai nguoi, string ma)
    {
        YeuCauEmployer(nguoi);
        var pv = await LayBuoiCuaToiAsync(nguoi, ma);
        if (pv.trang_thai != TrangThaiPhongVan.Scheduled)
            throw AppException.Conflict("Chỉ huỷ được buổi phỏng vấn đang ở trạng thái Scheduled.");

        var thongBao = ThongBaoMoi.Tao(pv.ma_nguoi_dung_ung_vien, "Lịch phỏng vấn bị huỷ",
            "Lịch phỏng vấn vị trí " + pv.tieu_de + " lúc " + HienThi(pv.thoi_gian_hen) + " đã bị huỷ.");

        var soDong = await _phongVan.HuyAsync(ma, thongBao);
        if (soDong == 0)
            throw AppException.Conflict("Buổi phỏng vấn vừa được thay đổi. Hãy tải lại và thử lại.");

        return await LayVaAnNoiBoAsync(nguoi, ma);
    }

    public async Task<PhongVan> LayTheoIdAsync(NguoiHienTai nguoi, string ma)
    {
        var pv = await LayAsync(ma);
        var duocXem = nguoi.LaAdmin
                      || (nguoi.vai_tro == VaiTro.Employer && pv.ma_nguoi_tao_tin == nguoi.ma_nguoi_dung)
                      || (nguoi.vai_tro == VaiTro.Applicant && pv.ma_nguoi_dung_ung_vien == nguoi.ma_nguoi_dung);
        if (!duocXem)
            throw AppException.Forbidden("Bạn không có quyền xem lịch phỏng vấn này.");
        return AnNoiBoNeuLaUngVien(nguoi, pv);
    }

    public async Task<ResponseModel> TimKiemAsync(NguoiHienTai nguoi, TimKiemPhongVanRequest r)
    {
        r ??= new TimKiemPhongVanRequest();
        r.tu_ngay = r.tu_ngay.HasValue ? ChuanHoaUtc(r.tu_ngay.Value) : null;
        r.den_ngay = r.den_ngay.HasValue ? ChuanHoaUtc(r.den_ngay.Value) : null;

        // Mỗi vai trò chỉ thấy lịch của mình
        string chuTin = null, ungVien = null;
        if (nguoi.vai_tro == VaiTro.Employer) chuTin = nguoi.ma_nguoi_dung;
        else if (nguoi.vai_tro == VaiTro.Applicant) ungVien = nguoi.ma_nguoi_dung;
        else if (!nguoi.LaAdmin) throw AppException.Forbidden("Bạn không có quyền xem lịch phỏng vấn.");

        var kq = await _phongVan.TimKiemAsync(chuTin, ungVien, r);
        foreach (var pv in kq.Items) AnNoiBoNeuLaUngVien(nguoi, pv);
        return PhanTrang.Tao(kq.Items, kq.Total, r.page, r.pageSize);
    }

    // ---------- Hàm dùng chung ----------

    private async Task<PhongVan> LayAsync(string ma)
    {
        var pv = await _phongVan.LayTheoIdAsync(ma);
        if (pv == null)
            throw AppException.NotFound("Không tìm thấy lịch phỏng vấn.");
        return pv;
    }

    private async Task<PhongVan> LayBuoiCuaToiAsync(NguoiHienTai nguoi, string ma)
    {
        var pv = await LayAsync(ma);
        if (pv.ma_nguoi_tao_tin != nguoi.ma_nguoi_dung)
            throw AppException.Forbidden("Bạn chỉ được xử lý lịch phỏng vấn của tin do mình tạo.");
        return pv;
    }

    private async Task<PhongVan> LayVaAnNoiBoAsync(NguoiHienTai nguoi, string ma)
    {
        return AnNoiBoNeuLaUngVien(nguoi, await LayAsync(ma));
    }

    private static PhongVan AnNoiBoNeuLaUngVien(NguoiHienTai nguoi, PhongVan pv)
    {
        if (nguoi.vai_tro == VaiTro.Applicant)
        {
            pv.ket_qua = null;
            pv.nhan_xet = null;
        }
        return pv;
    }

    private static DateTime KiemTraKhungGio(DoiLichPhongVanRequest r)
    {
        var thoiGian = ChuanHoaUtc(r.thoi_gian_hen.Value);
        if (thoiGian <= DateTime.UtcNow)
            throw AppException.BadRequest("Thời gian phỏng vấn phải ở trong tương lai.");
        if (r.hinh_thuc == TrangThaiPhongVan.Onsite && string.IsNullOrWhiteSpace(r.dia_diem))
            throw AppException.BadRequest("Phỏng vấn trực tiếp (Onsite) cần có địa điểm.");
        return thoiGian;
    }

    private static PhongVan TaoTuYeuCau(string ma, DateTime thoiGian, DoiLichPhongVanRequest r)
    {
        return new PhongVan
        {
            ma_phong_van = ma,
            thoi_gian_hen = thoiGian,
            thoi_luong_phut = r.thoi_luong_phut,
            hinh_thuc = r.hinh_thuc,
            dia_diem = InputSanitizer.LamSachHoacNull(r.dia_diem),
            nguoi_phong_van = InputSanitizer.LamSachHoacNull(r.nguoi_phong_van)
        };
    }

    private static DateTime ChuanHoaUtc(DateTime d)
    {
        return d.Kind switch
        {
            DateTimeKind.Utc => d,
            DateTimeKind.Local => d.ToUniversalTime(),
            _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
        };
    }

    private static string HienThi(DateTime utc)
    {
        return DateTime.SpecifyKind(utc, DateTimeKind.Utc).AddHours(7)
            .ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) + " (giờ Việt Nam)";
    }

    private static void YeuCauEmployer(NguoiHienTai nguoi)
    {
        if (nguoi == null || nguoi.vai_tro != VaiTro.Employer)
            throw AppException.Forbidden("Chỉ tài khoản Nhà tuyển dụng (Employer) mới quản lý lịch phỏng vấn.");
    }
}