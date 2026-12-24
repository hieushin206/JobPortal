using DAL.Helper;
using Model;

namespace DAL;

public class HoSoCvRepository : IHoSoCvRepository
{
    private readonly IDbConnectionFactory _factory;

    public HoSoCvRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<bool> TaoAsync(HoSoCv cv, int toiDa)
    {
        using var conn = _factory.CreateConnection();
        var daTao = await conn.ExecuteScalarSpAsync<int>(StoredProcedures.HoSoCvTao, new
        {
            cv.ma_cv,
            cv.ma_ung_vien,
            cv.ten_cv,
            cv.ten_file_goc,
            cv.ten_file_luu,
            cv.loai_noi_dung,
            cv.dung_luong,
            toi_da = toiDa
        });
        return daTao == 1;
    }

    public async Task<int> DemAsync(string maUngVien)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.HoSoCvDem, new { ma_ung_vien = maUngVien });
    }

    public async Task<List<HoSoCv>> LietKeAsync(string maUngVien)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<HoSoCv>(StoredProcedures.HoSoCvLietKe, new { ma_ung_vien = maUngVien });
        return kq.ToList();
    }

    public async Task<HoSoCv> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<HoSoCv>(StoredProcedures.HoSoCvLayTheoId, new { ma_cv = ma });
    }

    public async Task<int> XoaMemAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.HoSoCvXoaMem, new { ma_cv = ma });
    }

    public async Task<bool> NhaTuyenDungXemDuocAsync(string maCv, string maNguoiDung)
    {
        using var conn = _factory.CreateConnection();
        var coQuyen = await conn.ExecuteScalarSpAsync<int>(StoredProcedures.HoSoCvNhaTuyenDungXemDuoc,
            new { ma_cv = maCv, ma_nguoi_dung = maNguoiDung });
        return coQuyen == 1;
    }
}