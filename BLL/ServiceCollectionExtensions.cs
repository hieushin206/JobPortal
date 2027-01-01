using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDataLayer(connectionString);   // BLL đăng ký tầng DAL bên dưới
        services.AddScoped<IPingBusiness, PingBusiness>();
        services.AddScoped<ICongTyBusiness, CongTyBusiness>();
        services.AddScoped<ITinTuyenDungBusiness, TinTuyenDungBusiness>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddScoped<INguoiDungBusiness, NguoiDungBusiness>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddScoped<IUngVienBusiness, UngVienBusiness>();
        services.AddScoped<IHoSoCvBusiness, HoSoCvBusiness>();
        services.AddScoped<IDonUngTuyenBusiness, DonUngTuyenBusiness>();
        services.AddScoped<IPhongVanBusiness, PhongVanBusiness>();
        services.AddScoped<IThuMoiBusiness, ThuMoiBusiness>();
        services.AddScoped<IGoiYViecLamBusiness, GoiYViecLamBusiness>();
        services.AddScoped<IThongBaoBusiness, ThongBaoBusiness>();
        services.AddScoped<INhatKyBusiness, NhatKyBusiness>();
        services.AddScoped<IPhienBanBusiness, PhienBanBusiness>();
        services.AddScoped<IXuatNhapBusiness, XuatNhapBusiness>();
        services.AddScoped<IPdfBusiness, PdfBusiness>();
        services.AddScoped<IBaoCaoBusiness, BaoCaoBusiness>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddScoped<IDanhMucBusiness, DanhMucBusiness>();
        services.AddSingleton<ITacVuBusiness, TacVuBusiness>();
        services.AddSingleton<IEmailService, EmailService>();
        services.AddScoped<IThongBaoEmailBusiness, ThongBaoEmailBusiness>();
        return services;
    }
}