using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        return services;
    }
}
