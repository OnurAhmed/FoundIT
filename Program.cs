using FoundIT_Core.Data;
using FoundIT_Core.Models;
using FoundIT_Core.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FoundITContext")));

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
    });

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

// Application services
builder.Services.AddScoped<IFileService, FileService>();

var app = builder.Build();

// Auto migrate
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Seed admin user if configuration provides credentials
    try
    {
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var adminEmail = config["AdminUser:Email"];
        var adminPassword = config["AdminUser:Password"];
        var adminFullName = config["AdminUser:FullName"] ?? "Administrator";

        if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword))
        {
            var exists = db.Users.Any(u => u.Role == "Admin" || u.Email == adminEmail);
            if (!exists)
            {
                db.Users.Add(new User
                {
                    FullName = adminFullName,
                    Email = adminEmail,
                    Password = adminPassword,
                    Role = "Admin"
                });
                db.SaveChanges();
            }
        }
    }
    catch { /* ignore seeding errors */ }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
