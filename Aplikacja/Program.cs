using AnkietyWebowe.Data;
using AnkietyWebowe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var budowniczy = WebApplication.CreateBuilder(args);

budowniczy.Services.AddDbContext<BazaDanych>(opcje =>
    opcje.UseSqlite(budowniczy.Configuration.GetConnectionString("DefaultConnection")));

budowniczy.Services.AddIdentity<Uzytkownik, IdentityRole>(opcje =>
{
    opcje.SignIn.RequireConfirmedAccount = false;
    opcje.Password.RequireDigit           = true;
    opcje.Password.RequiredLength         = 6;
    opcje.Password.RequireNonAlphanumeric = false;
    opcje.Password.RequireUppercase       = false;
})
.AddEntityFrameworkStores<BazaDanych>()
.AddDefaultTokenProviders();

budowniczy.Services.ConfigureApplicationCookie(opcje =>
{
    opcje.LoginPath        = "/Konto/Logowanie";
    opcje.AccessDeniedPath = "/Start/BrakDostepu";
});

budowniczy.Services.AddControllersWithViews();

var aplikacja = budowniczy.Build();

using (var zakres = aplikacja.Services.CreateScope())
{
    await DaneStartowe.InicjalizujAsync(zakres.ServiceProvider);
}

if (!aplikacja.Environment.IsDevelopment())
{
    aplikacja.UseExceptionHandler("/Start/Blad");
    aplikacja.UseHsts();
}

aplikacja.UseHttpsRedirection();
aplikacja.UseStaticFiles();
aplikacja.UseRouting();
aplikacja.UseAuthentication();
aplikacja.UseAuthorization();

aplikacja.MapControllerRoute(
    name: "domyslna",
    pattern: "{controller=Start}/{action=Index}/{id?}");

aplikacja.Run();
