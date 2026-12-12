using API.Middleware;
using API.Services;
using BLL;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using Serilog;

// Logger tạm cho giai đoạn khởi động, trước khi đọc xong cấu hình
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    var config = builder.Configuration;

    // ---------- Serilog: đọc cấu hình từ appsettings.json ----------
    builder.Host.UseSerilog((context, services, lc) => lc
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // ---------- MVC / API ----------
    builder.Services.AddControllers()
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value.Errors.Select(x => x.ErrorMessage).ToArray());

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Dữ liệu không hợp lệ.",
                    Instance = context.HttpContext.Request.Path
                };
                problem.Extensions["errors"] = errors;
                problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                return new BadRequestObjectResult(problem)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };
        });

    builder.Services.AddBusinessLayer(config.GetConnectionString("DefaultConnection"));

    // ---------- Swagger / OpenAPI ----------
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "JobPortal API",
            Version = "v1",
            Description = "Hệ thống quản lý việc làm trực tuyến – ASP.NET Core, mô hình 3 lớp (API – BLL – DAL)."
        });

        var xml = Path.Combine(AppContext.BaseDirectory, "API.xml");
        if (File.Exists(xml)) c.IncludeXmlComments(xml);

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Dán JWT nhận được từ /api/Users/login (không cần gõ chữ Bearer)."
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                new string[0]
            }
        });
    });

    // ---------- Health checks (ngày 2) ----------
    builder.Services.AddHealthChecks()
        .AddCheck("self", () => HealthCheckResult.Healthy("API đang chạy."), tags: new[] { "live" })
        .AddCheck<DatabaseHealthCheck>("sqlserver", tags: new[] { "ready" });

    var app = builder.Build();

    app.UseSerilogRequestLogging();                 // mỗi request một dòng log: phương thức, đường dẫn, mã, thời gian
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();

    if (app.Environment.IsDevelopment()
        || string.Equals(config["Swagger:Enabled"], "true", StringComparison.OrdinalIgnoreCase))
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "JobPortal API v1");
            c.EnablePersistAuthorization();
        });
    }

    app.MapControllers();

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live"),
        ResponseWriter = HealthResponseWriter.WriteAsync
    });
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = HealthResponseWriter.WriteAsync
    });

    app.Run();
}
catch (Exception ex) when (ex.GetType().Name != "HostAbortedException")
{
    Log.Fatal(ex, "Ứng dụng dừng đột ngột khi khởi động.");
    throw;
}
finally
{
    Log.CloseAndFlush();   // đẩy nốt log còn trong bộ nhớ đệm ra file
}

// Cần cho kiểm thử tích hợp ở Sprint 8
public partial class Program { }