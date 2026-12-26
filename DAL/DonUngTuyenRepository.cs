using DAL.Helper;
using Model;

namespace DAL;

public class DonUngTuyenRepository : IDonUngTuyenRepository
{
    private readonly IDbConnectionFactory _factory;

    public DonUngTuyenRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<string> NopAsync(DonUngTuyen don, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<string>(StoredProcedures.DonUngTuyenNop, new
        {
            don.ma_don,
            don.ma_tin,
            don.ma_ung_vien,
            don.ma_cv,
            don.thu_xin_viec,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<DonUngTuyen> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<DonUngTuyen>(StoredProcedures.DonUngTuyenLayTheoId, new { ma_don = ma });
    }

    public async Task<(List<DonUngTuyen> Items, long Total)> TimKiemCuaToiAsync(string maUngVien, TimKiemDonRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<DonUngTuyen>(StoredProcedures.DonUngTuyenTimKiemCuaToi, new
        {
            ma_ung_vien = maUngVien,
            trang_thai = SqlHelper.NullIfBlank(r.trang_thai)
        }, r.page, r.pageSize);
    }

    public async Task<(List<DonUngTuyen> Items, long Total)> TimKiemQuanLyAsync(string maNguoiTao, TimKiemDonRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<DonUngTuyen>(StoredProcedures.DonUngTuyenTimKiemQuanLy, new
        {
            ma_nguoi_tao = SqlHelper.NullIfBlank(maNguoiTao),
            ma_tin = SqlHelper.NullIfBlank(r.ma_tin),
            trang_thai = SqlHelper.NullIfBlank(r.trang_thai),
            tu_khoa = SqlHelper.Like(r.tu_khoa)
        }, r.page, r.pageSize);
    }

    public async Task<int> ChuyenTrangThaiAsync(string ma, string tuTrangThai, string denTrangThai, string ghiChu, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.DonUngTuyenChuyenTrangThai, new
        {
            ma_don = ma,
            tu_trang_thai = tuTrangThai,
            den_trang_thai = denTrangThai,
            ghi_chu = ghiChu,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }
}