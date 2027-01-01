using DAL.Helper;
using Microsoft.Extensions.DependencyInjection;

namespace DAL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
    {
        // Singleton: factory không giữ trạng thái, chỉ giữ chuỗi kết nối
        services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(connectionString));

        services.AddScoped<IPingRepository, PingRepository>();
        services.AddScoped<INguoiDungRepository, NguoiDungRepository>();
        services.AddScoped<ICongTyRepository, CongTyRepository>();
        services.AddScoped<ITinTuyenDungRepository, TinTuyenDungRepository>();
        services.AddScoped<IUngVienRepository, UngVienRepository>();
        services.AddScoped<IHoSoCvRepository, HoSoCvRepository>();
        services.AddScoped<IDonUngTuyenRepository, DonUngTuyenRepository>();
        services.AddScoped<IPhongVanRepository, PhongVanRepository>();
        services.AddScoped<IThuMoiRepository, ThuMoiRepository>();
        services.AddScoped<IGoiYViecLamRepository, GoiYViecLamRepository>();
        services.AddScoped<IThongBaoRepository, ThongBaoRepository>();
        services.AddScoped<INhatKyRepository, NhatKyRepository>();
        services.AddScoped<IBanGhiRepository, BanGhiRepository>();
        services.AddScoped<IXuatDuLieuRepository, XuatDuLieuRepository>();
        services.AddScoped<IBaoCaoRepository, BaoCaoRepository>();
        services.AddScoped<IDanhMucRepository, DanhMucRepository>();
        services.AddScoped<IThongBaoEmailRepository, ThongBaoEmailRepository>();
        return services;
    }
}