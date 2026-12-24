using DAL.Helper;
using Model;

namespace DAL;

public class TinTuyenDungRepository : ITinTuyenDungRepository
{
    private readonly IDbConnectionFactory _factory;

    public TinTuyenDungRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task TaoAsync(TinTuyenDung t)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.TinTuyenDungTao, new
        {
            t.ma_tin,
            t.ma_cong_ty,
            t.ma_nguoi_tao,
            t.tieu_de,
            t.mo_ta,
            t.yeu_cau,
            t.ky_nang,
            t.dia_diem,
            t.loai_hinh,
            t.luong_toi_thieu,
            t.luong_toi_da,
            t.trang_thai,
            t.han_nop
        });
    }

    public async Task<int> CapNhatAsync(TinTuyenDung t)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.TinTuyenDungCapNhat, new
        {
            t.ma_tin,
            t.ma_cong_ty,
            t.tieu_de,
            t.mo_ta,
            t.yeu_cau,
            t.ky_nang,
            t.dia_diem,
            t.loai_hinh,
            t.luong_toi_thieu,
            t.luong_toi_da,
            t.han_nop
        });
    }

    public async Task<TinTuyenDung> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<TinTuyenDung>(
            StoredProcedures.TinTuyenDungLayTheoId, new { ma_tin = ma });
    }

    public async Task<int> DatTrangThaiAsync(string ma, string trangThai, string lyDoTuChoi)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.TinTuyenDungDatTrangThai,
            new { ma_tin = ma, trang_thai = trangThai, ly_do_tu_choi = lyDoTuChoi });
    }

    public async Task<int> ChuyenTrangThaiAsync(string ma, string tuTrangThai, string denTrangThai, string lyDoTuChoi)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.TinTuyenDungChuyenTrangThai, new
        {
            ma_tin = ma,
            tu_trang_thai = tuTrangThai,
            den_trang_thai = denTrangThai,
            ly_do_tu_choi = lyDoTuChoi
        });
    }
    public async Task<int> XoaMemAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.TinTuyenDungXoaMem,
            new { ma_tin = ma });
    }

    public async Task<(List<TinTuyenDung> Items, long Total)> TimKiemCongKhaiAsync(TimKiemTinRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<TinTuyenDung>(StoredProcedures.TinTuyenDungTimKiem,
            ThamSoTimKiem(true, null, r), r.page, r.pageSize);
    }

    public async Task<(List<TinTuyenDung> Items, long Total)> TimKiemQuanLyAsync(
        string maNguoiTao, TimKiemTinRequest r)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<TinTuyenDung>(StoredProcedures.TinTuyenDungTimKiem,
            ThamSoTimKiem(false, maNguoiTao, r), r.page, r.pageSize);
    }

    /// <summary>Tham số dùng chung cho hai màn hình. Ô nào để trống thì thành null, procedure sẽ bỏ qua điều kiện đó.</summary>
    private static object ThamSoTimKiem(bool chiCongKhai, string maNguoiTao, TimKiemTinRequest r)
    {
        return new
        {
            chi_cong_khai = chiCongKhai,
            ma_nguoi_tao = SqlHelper.NullIfBlank(maNguoiTao),
            // Màn hình công khai luôn chỉ thấy tin Published, nên bỏ qua trạng thái client gửi lên
            trang_thai = chiCongKhai ? null : SqlHelper.NullIfBlank(r.trang_thai),
            tu_khoa = SqlHelper.Like(r.tu_khoa),
            ky_nang = SqlHelper.NullIfBlank(r.ky_nang),
            dia_diem = SqlHelper.Like(r.dia_diem),
            loai_hinh = SqlHelper.NullIfBlank(r.loai_hinh),
            ma_cong_ty = SqlHelper.NullIfBlank(r.ma_cong_ty),
            luong_toi_thieu = r.luong_toi_thieu,
            sap_xep_theo = SqlHelper.NullIfBlank(r.sap_xep_theo),
            chieu_sap_xep = SqlHelper.NullIfBlank(r.chieu_sap_xep)
        };
    }
}