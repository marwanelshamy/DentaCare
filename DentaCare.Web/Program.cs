using DentaCare.Web.Configuration;
using DentaCare.Web.Constants;
using DentaCare.Web.Data;
using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DentaCare.Web.Data.Seed;
var builder = WebApplication.CreateBuilder(args);

// 1) MVC + anti-forgery token on every POST request (protects against CSRF)
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// 2) Settings classes bound to appsettings.json (Options pattern)
builder.Services.Configure<ClinicOptions>(builder.Configuration.GetSection(ClinicOptions.SectionName));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection(UploadOptions.SectionName));
builder.Services.Configure<WhatsAppOptions>(builder.Configuration.GetSection(WhatsAppOptions.SectionName));

// 3) Database. The key "DefaultConnection" must match appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4) Identity: users, roles, password rules, lockout
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false; // we turn this on later with email confirmation
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 5) Login cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;                          // JavaScript cannot read the cookie
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // sent over HTTPS only
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// 6) Authorization policies (names are in Constants/Policies.cs)
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.StaffOnly, p => p.RequireRole(Roles.SuperAdmin, Roles.Admin, Roles.Receptionist))
    .AddPolicy(Policies.AdminOnly, p => p.RequireRole(Roles.SuperAdmin, Roles.Admin))
    .AddPolicy(Policies.DoctorOnly, p => p.RequireRole(Roles.Doctor))
    .AddPolicy(Policies.PatientOnly, p => p.RequireRole(Roles.Patient));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // who are you?   (must come BEFORE authorization)
app.UseAuthorization();  // what may you do?

app.MapStaticAssets();

// Areas (Admin, Doctor, Patient) must be mapped before the default route
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await AppDbInitializer.InitializeAsync(app.Services);

app.Run();