using DAL.Helper;
using Model;

namespace DAL;

public class UngVienRepository : IUngVienRepository
{
    private readonly IDbConnectionFactory _factory;

    public UngVienRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<UngVien> LayTheoNguoiDungAsync(string maNguoiDung)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<UngVien>(
            StoredProcedures.UngVienLayTheoNguoiDung, new { ma_nguoi_dung = maNguoiDung });
    }

    public async Task LuuAsync(UngVien u)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.UngVienLuu, new
        {
            u.ma_ung_vien,
            u.ma_nguoi_dung,
            u.ho_ten,
            u.so_dien_thoai,
            u.dia_chi,
            u.tieu_de_ho_so,
            u.ky_nang,
            u.so_nam_kinh_nghiem,
            u.dia_diem_mong_muon,
            u.luong_mong_muon,
            u.gioi_thieu
        });
    }
}