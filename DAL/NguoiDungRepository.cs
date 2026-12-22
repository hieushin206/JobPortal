using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL.Helper;
using Model;

namespace DAL;

public class NguoiDungRepository : INguoiDungRepository
{
    private readonly IDbConnectionFactory _factory;

    public NguoiDungRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task TaoAsync(NguoiDung nd)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.NguoiDungTao, new
        {
            nd.ma_nguoi_dung,
            nd.ho_ten,
            nd.email,
            nd.ten_dang_nhap,
            nd.mat_khau,
            nd.vai_tro,
            nd.so_dien_thoai,
            nd.duong_dan_anh,
            nd.dang_hoat_dong
        });
    }

    public async Task<NguoiDung> LayTheoDangNhapAsync(string dangNhap)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<NguoiDung>(
            StoredProcedures.NguoiDungLayTheoDangNhap, new { dang_nhap = dangNhap });
    }

    public async Task<NguoiDung> LayTheoEmailAsync(string email)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<NguoiDung>(
            StoredProcedures.NguoiDungLayTheoEmail, new { email });
    }

    public async Task<NguoiDung> LayTheoIdAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultSpAsync<NguoiDung>(
            StoredProcedures.NguoiDungLayTheoId, new { ma_nguoi_dung = ma });
    }

    public async Task<int> CapNhatHoSoAsync(string ma, string hoTen, string soDienThoai, string duongDanAnh)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.NguoiDungCapNhatHoSo, new
        {
            ma_nguoi_dung = ma,
            ho_ten = hoTen,
            so_dien_thoai = soDienThoai,
            duong_dan_anh = duongDanAnh
        });
    }

    public async Task<int> DoiMatKhauAsync(string ma, string matKhau)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.NguoiDungDoiMatKhau,
            new { ma_nguoi_dung = ma, mat_khau = matKhau });
    }

    public async Task<int> DatHoatDongAsync(string ma, bool dangHoatDong)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.NguoiDungDatHoatDong,
            new { ma_nguoi_dung = ma, dang_hoat_dong = dangHoatDong });
    }

    public async Task<int> XoaMemAsync(string ma)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.NguoiDungXoaMem,
            new { ma_nguoi_dung = ma });
    }

    public async Task<(List<NguoiDung> Items, long Total)> TimKiemAsync(
        int page, int pageSize, string tuKhoa, string vaiTro)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryPagedSpAsync<NguoiDung>(StoredProcedures.NguoiDungTimKiem,
            new { tu_khoa = SqlHelper.Like(tuKhoa), vai_tro = SqlHelper.NullIfBlank(vaiTro) },
            page, pageSize);
    }
    public async Task TaoTokenDatLaiAsync(string maTokenBam, string maNguoiDung, int soPhut)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteSpAsync(StoredProcedures.DatLaiMatKhauTao, new
        {
            ma_token_bam = maTokenBam,
            ma_nguoi_dung = maNguoiDung,
            so_phut = soPhut
        });
    }

    public async Task<int> DatLaiMatKhauBangTokenAsync(string maTokenBam, string matKhau)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarSpAsync<int>(StoredProcedures.DatLaiMatKhauHoanTat,
            new { ma_token_bam = maTokenBam, mat_khau = matKhau });
    }
}
