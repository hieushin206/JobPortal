using API.Middleware;
using BLL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddBusinessLayer();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();       // ngoài cùng: bắt mọi lỗi phía sau
app.UseMiddleware<SecurityHeadersMiddleware>();

app.MapControllers();

app.Run();

// Cần cho kiểm thử tích hợp ở Sprint 8
public partial class Program { }