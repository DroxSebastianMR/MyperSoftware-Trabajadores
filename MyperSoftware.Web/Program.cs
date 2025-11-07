using Microsoft.EntityFrameworkCore;
using MyperSoftware.Application.Interfaces;
using MyperSoftware.Application.Services;
using MyperSoftware.Infrastructure.Context;
using MyperSoftware.Infrastructure.Interfaces;
using MyperSoftware.Infrastructure.Repositories;
using MyperSoftware.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<TrabajadoresContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITrabajadorRepository, TrabajadorRepository>();
builder.Services.AddScoped<ILogRepository, LogRepository>();

builder.Services.AddScoped<ITrabajadorService, TrabajadorService>();
builder.Services.AddScoped<ILogService, LogService>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


app.UseMiddleware<ExceptionMiddleware>(); 

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
