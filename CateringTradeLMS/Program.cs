using Microsoft.EntityFrameworkCore;
using CateringTradeLMS.Models;
using Microsoft.AspNetCore.Authentication.Cookies; // <--- Нужно для входа

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы
builder.Services.AddControllersWithViews();

// Подключение к БД
builder.Services.AddDbContext<CateringTradeCollegeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- НАСТРОЙКА АВТОРИЗАЦИИ (COOKIE) ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Куда перенаправлять, если не вошел
        options.AccessDeniedPath = "/Account/Login"; // Куда, если нет прав
    });
// --------------------------------------

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- ВАЖНЫЙ ПОРЯДОК: Сначала Аутентификация, потом Авторизация ---
app.UseAuthentication();
app.UseAuthorization();
// -----------------------------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();