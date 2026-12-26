using DAL.Helper;
using Model;

namespace DAL;

public class PhongVanRepository : IPhongVanRepository
{
    private readonly IDbConnectionFactory _factory;

    public PhongVanRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<string> DatLichAsync(PhongVan pv, string maNguoiTao, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<string>(StoredProcedures.PhongVanDatLich, new
        {
            pv.ma_phong_van,
            pv.ma_don,
            pv.thoi_gian_hen,
            pv.thoi_luong_phut,
            pv.hinh_thuc,
            pv.dia_diem,
            pv.nguoi_phong_van,
            ma_nguoi_tao = maNguoiTao,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<string> DoiLichAsync(PhongVan pv, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<string>(StoredProcedures.PhongVanDoiLich, new
        {
            pv.ma_phong_van,
            pv.thoi_gian_hen,
            pv.thoi_luong_phut,
            pv.hinh_thuc,
            pv.dia_diem,
            pv.nguoi_phong_van,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<int> GhiKetQuaAsync(string ma, string ketQua, string nhanXet, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.PhongVanGhiKetQua, new
        {
            ma_phong_van = ma,
            ket_qua = ketQua,
            nhan_xet = nhanXet,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<int> HuyAsync(string ma, ThongBaoMoi tb)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.PhongVanHuy, new
        {
            ma_phong_van = ma,
            ma_nguoi_nhan = tb.ma_nguoi_nhan,
            ma_thong_bao = tb.ma_thong_bao,
            tieu_de_thong_bao = tb.tieu_de,
            noi_dung_thong_bao = tb.noi_dung
        });
    }

    public async Task<PhongVan> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<PhongVan>(StoredProcedures.PhongVanLayTheoId, new { ma_phong_van = ma });
    }

    public async Task<(List<PhongVan> Items, long Total)> TimKiemAsync(
        string maNguoiTaoTin, string maNguoiDungUngVien, TimKiemPhongVanRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<PhongVan>(StoredProcedures.PhongVanTimKiem, new
        {
            ma_nguoi_tao_tin = SqlHelper.NullIfBlank(maNguoiTaoTin),
            ma_nguoi_dung_ung_vien = SqlHelper.NullIfBlank(maNguoiDungUngVien),
            ma_don = SqlHelper.NullIfBlank(r.ma_don),
            trang_thai = SqlHelper.NullIfBlank(r.trang_thai),
            tu_ngay = r.tu_ngay,
            den_ngay = r.den_ngay
        }, r.page, r.pageSize);
    }
}