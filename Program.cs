using Microsoft.EntityFrameworkCore;
using MonitoringSampahSmartCity.Data;
using MonitoringSampahSmartCity.Services.Implementations;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ITempatSampahService, TempatSampahService>();
builder.Services.AddScoped<IPetugasService, PetugasService>();
builder.Services.AddScoped<IRiwayatPengangkutanService, RiwayatPengangkutanService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IPrioritasPengangkutanService, PrioritasPengangkutanService>();
builder.Services.AddScoped<ILaporanPengangkutanService, LaporanPengangkutanService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddAuthentication(
CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";

    options.AccessDeniedPath = "/Account/AccessDenied";

    options.LogoutPath = "/Account/Logout";

    options.ExpireTimeSpan = TimeSpan.FromHours(8);

    options.SlidingExpiration = true;
});

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.EnableDebugging = true;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
name: "default",
pattern: "{controller=Account}/{action=Login}/{id?}");


app.Run();
