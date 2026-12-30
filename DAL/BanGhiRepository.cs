using DAL.Helper;
using Model;

namespace DAL;

public class BanGhiRepository : IBanGhiRepository
{
    private readonly IDbConnectionFactory _factory;

    public BanGhiRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task GhiPhienBanAsync(string doiTuong, string maDoiTuong, string duLieuCu, string duLieuMoi, string nguoiSua)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.PhienBanGhi, new
        {
            doi_tuong = doiTuong,
            ma_doi_tuong = maDoiTuong,
            du_lieu_cu = duLieuCu,
            du_lieu_moi = duLieuMoi,
            nguoi_sua = nguoiSua
        });
    }

    public async Task<List<PhienBan>> LietKePhienBanAsync(string doiTuong, string maDoiTuong)
    {
        using var conn = _factory.CreateConnection();
        var kq = await conn.QuerySpAsync<PhienBan>(StoredProcedures.PhienBanLietKe,
            new { doi_tuong = doiTuong, ma_doi_tuong = maDoiTuong });
        return kq.ToList();
    }

    public async Task<string> KhoiPhucTinAsync(string maTin)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<string>(StoredProcedures.TinTuyenDungKhoiPhuc, new { ma_tin = maTin });
    }
}