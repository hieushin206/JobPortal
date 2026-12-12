using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddDataLayer();   // BLL tự đăng ký tầng DAL bên dưới
        services.AddScoped<IPingBusiness, PingBusiness>();
        return services;
    }
}
