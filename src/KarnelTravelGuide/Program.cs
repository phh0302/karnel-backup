// =====================================================================
// Karnel Travel Guide - application start-up
// Registers services (database, admin login, MVC) and the URL routes.
// =====================================================================
using System.Globalization;
using KarnelTravelGuide.Data;
using KarnelTravelGuide.Helpers;
using KarnelTravelGuide.Models.Entities;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Optional appsettings.local.json (ignored by Git) for secrets such as the SMTP password
builder.Configuration.AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true);

// ---- Services ----

// Do not tell visitors which web server runs the site ("Server: Kestrel" header)
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);

// MVC controllers with views; text from forms is trimmed before it is validated
builder.Services.AddControllersWithViews(o => o.ModelBinderProviders.Insert(0, new TrimStringBinderProvider()));

// Counts wrong admin passwords so the login can be locked for a few minutes
builder.Services.AddMemoryCache();

// Database: SQL Server connection string "KarnelDb" from appsettings.json
builder.Services.AddDbContext<KarnelDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KarnelDb")));

// Admin login with a cookie. Pages marked [Authorize] send anonymous users to the login page.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Login";
        options.Cookie.Name = "KarnelAdmin";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// Email sent to customers (booking confirmations), settings from the "Email" section
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

// Photos of hotels, restaurants and resorts (table PlaceImages + files in wwwroot/images/uploads)
builder.Services.AddScoped<PlacePhotoStore>();

// Password hasher that verifies the hashes stored in Admins.PasswordHash
builder.Services.AddScoped<IPasswordHasher<Admin>, PasswordHasher<Admin>>();

var app = builder.Build();

// ---- Database ----
// On a new PC the database does not exist yet: create it from the scripts in /Database.
try
{
    DatabaseSetup.EnsureCreated(builder.Configuration.GetConnectionString("KarnelDb")!,
        app.Environment.ContentRootPath, app.Logger);
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Automatic database setup failed. Run the scripts in /Database by hand (see README).");
}

// ---- Culture ----
// Use en-US for parsing form input so numbers like "4.5" and dates "2026-12-01" bind the same
// way on every PC, whatever the Windows regional setting is. Prices are still shown in VND
// format by the Money helper.
var enUs = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(enUs),
    SupportedCultures = new[] { enUs },
    SupportedUICultures = new[] { enUs }
});

// ---- Request pipeline ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
// Security headers on every response: no MIME sniffing, the site cannot be shown inside
// another site's frame (clickjacking), and other sites only get the origin as referrer
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

// 404 and other error codes show a friendly page instead of a blank one
app.UseStatusCodePagesWithReExecute("/Home/Missing");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ---- Routes ----
// Admin area: /Admin/{controller}/{action}/{id?}, default = Dashboard
app.MapAreaControllerRoute(
    name: "adminArea",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");

// Short public addresses from the sitemap
app.MapControllerRoute("about", "About", new { controller = "Home", action = "About" });

// Default route: /{controller}/{action}/{id?}, default = Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
