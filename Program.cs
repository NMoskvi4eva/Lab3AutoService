using Microsoft.EntityFrameworkCore;
using Lab3AutoService.Models; 
var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов (Регистрация контекста)
builder.Services.AddDbContext<MobileContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Service}/{action=Index}/{id?}"); // Контроллер по умолчанию

app.Run();