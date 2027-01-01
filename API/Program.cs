using API;
using API.Middleware;
using API.Services;
using BLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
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

    // ---------- Cache: Redis nếu có cấu hình, ngược lại dùng bộ nhớ ----------
    var redis = builder.Configuration["Redis:Configuration"];
    if (!string.IsNullOrWhiteSpace(redis))
    {
        builder.Services.AddStackExchangeRedisCache(o =>
        {
            o.Configuration = redis;
            o.InstanceName = "jobportal:";
        });
    }
    else
    {
        builder.Services.AddDistributedMemoryCache();
    }

    var cauHinhEmail = builder.Configuration.GetSection("Smtp").Get<CauHinhEmail>() ?? new CauHinhEmail();
    builder.Services.AddSingleton(cauHinhEmail);

    builder.Services.AddBusinessLayer(config.GetConnectionString("DefaultConnection"));
    builder.Services.AddHostedService<TacVuWorker>();
    builder.Services.AddHostedService<EmailWorker>();
    var cauHinhJwt = new CauHinhJwt
    {
        Secret = builder.Configuration["Jwt:Secret"],
        GioHetHan = builder.Configuration.GetValue("Jwt:GioHetHan", 8)
    };
    if (string.IsNullOrWhiteSpace(cauHinhJwt.Secret) || cauHinhJwt.Secret.Length < 32)
        throw new InvalidOperationException(
            "Thiếu Jwt:Secret (tối thiểu 32 ký tự). Đặt bằng lệnh: dotnet user-secrets set \"Jwt:Secret\" \"<chuỗi ngẫu nhiên>\"");
    builder.Services.AddSingleton(cauHinhJwt);

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.MapInboundClaims = false;   // giữ nguyên tên claim ngắn: sub, role, name, email
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cauHinhJwt.Secret)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
                NameClaimType = "name",
                RoleClaimType = "role"
            };

            // Trả lỗi 401 và 403 cùng định dạng ProblemDetails như các lỗi khác
            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    await GhiLoiAsync(context.HttpContext, StatusCodes.Status401Unauthorized,
                        "Chưa đăng nhập hoặc token không hợp lệ.");
                },
                OnForbidden = async context =>
                {
                    await GhiLoiAsync(context.HttpContext, StatusCodes.Status403Forbidden,
                        "Bạn không có quyền thực hiện thao tác này.");
                }
            };
        });
    builder.Services.AddAuthorization();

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

    // Ẩn header "Server: Kestrel" để không lộ công nghệ máy chủ
    builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);

    // CORS: chỉ cho phép các địa chỉ web khai báo trong appsettings. Danh sách rỗng nghĩa là không mở cho ai.
    var originChoPhep = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
        {
            if (originChoPhep.Length > 0)
            {
                policy.WithOrigins(originChoPhep)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
            }
        });
    });

    // Giới hạn tần suất theo địa chỉ IP, cửa sổ cố định 1 phút
    var gioiHanToanCuc = builder.Configuration.GetValue<int>("RateLimit:GlobalPerMinute", 300);
    var gioiHanXacThuc = builder.Configuration.GetValue<int>("RateLimit:AuthPerMinute", 10);

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        // Mức chung cho mọi yêu cầu
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
            RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "khong-ro",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = gioiHanToanCuc,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

        // Mức chặt hơn cho đăng ký, đăng nhập, quên và đặt lại mật khẩu (chống dò mật khẩu)
        options.AddPolicy("xac-thuc", ctx =>
            RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "khong-ro",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = gioiHanXacThuc,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

        options.OnRejected = async (context, token) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var thoiGianCho))
                context.HttpContext.Response.Headers.RetryAfter = ((int)thoiGianCho.TotalSeconds).ToString();

            await GhiLoiAsync(context.HttpContext, StatusCodes.Status429TooManyRequests,
                "Bạn gửi quá nhiều yêu cầu. Vui lòng thử lại sau.");
        };
    });
    var thuMucLuuTru = Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Storage:RootPath"] ?? "uploads");
    builder.Services.AddSingleton(new CauHinhLuuTru(
        thuMucLuuTru,
        builder.Configuration.GetValue<int>("Storage:MaxResumeMb", 5)));

    builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(o => o.Filters.Add<API.NhatKyFilter>());

    var app = builder.Build();

    app.UseSerilogRequestLogging();                 // mỗi request một dòng log: phương thức, đường dẫn, mã, thời gian
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseCors("Frontend");                          
    app.UseRateLimiter();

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
    app.UseAuthentication();
    app.UseAuthorization();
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
static async Task GhiLoiAsync(HttpContext context, int status, string tieuDe)
{
    context.Response.StatusCode = status;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails
    {
        Status = status,
        Title = tieuDe
    }));
}
// Cần cho kiểm thử tích hợp ở Sprint 8
public partial class Program { }