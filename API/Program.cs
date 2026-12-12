using BLL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddBusinessLayer();

var app = builder.Build();

app.MapControllers();

app.Run();

// Cần cho kiểm thử tích hợp ở Sprint 8
public partial class Program { }