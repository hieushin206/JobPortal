using DAL.Helper;
using Model;

namespace DAL;

public class ThuMoiRepository : IThuMoiRepository
{
    private readonly IDbConnectionFactory _factory;

    public ThuMoiRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<string> TaoAsync(ThuMoi tm, string maNguoiTao, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<string>(StoredProcedures.ThuMoiTao, new
        {
            tm.ma_thu_moi,
            tm.ma_don,
            tm.muc_luong,
            tm.ngay_bat_dau,
            tm.han_phan_hoi,
            tm.ghi_chu,
            ma_nguoi_tao = maNguoiTao,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<int> CapNhatAsync(ThuMoi tm, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThuMoiCapNhat, new
        {
            tm.ma_thu_moi,
            tm.muc_luong,
            tm.ngay_bat_dau,
            tm.han_phan_hoi,
            tm.ghi_chu,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<int> ThuHoiAsync(string ma, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThuMoiThuHoi, new
        {
            ma_thu_moi = ma,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<int> PhanHoiAsync(string ma, string trangThaiThuMoi, string trangThaiDon, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.ThuMoiPhanHoi, new
        {
            ma_thu_moi = ma,
            trang_thai_thu_moi = trangThaiThuMoi,
            trang_thai_don = trangThaiDon,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<ThuMoi> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<ThuMoi>(StoredProcedures.ThuMoiLayTheoId, new { ma_thu_moi = ma });
    }

    public async Task<(List<ThuMoi> Items, long Total)> TimKiemAsync(
        string maNguoiTaoTin, string maNguoiDungUngVien, TimKiemThuMoiRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<ThuMoi>(StoredProcedures.ThuMoiTimKiem, new
        {
            ma_nguoi_tao_tin = SqlHelper.NullIfBlank(maNguoiTaoTin),
            ma_nguoi_dung_ung_vien = SqlHelper.NullIfBlank(maNguoiDungUngVien),
            ma_don = SqlHelper.NullIfBlank(r.ma_don),
            trang_thai = SqlHelper.NullIfBlank(r.trang_thai)
        }, r.page, r.pageSize);
    }
}