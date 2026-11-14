using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProxyServer.Data;
using ProxyServer.Services;
using SQLitePCL; // Thêm using này

var builder = WebApplication.CreateBuilder(args);

// Thêm CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SQLite
builder.Services.AddDbContext<ProxyDbContext>(options =>
    options.UseSqlite("Data Source=proxy.db"));

// Add Proxy services
builder.Services.AddHostedService<ProxyService>();
builder.Services.AddSingleton<ProxyManager>();
builder.Services.AddSingleton<ProxyLogger>();

var app = builder.Build();

// Use CORS
app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Tắt HTTPS Redirection để tránh redirect request HTTP trong mạng LAN
app.UseAuthorization();
app.MapControllers();

// Khởi tạo SQLitePCL
Batteries.Init(); // Thêm dòng này
app.Run();