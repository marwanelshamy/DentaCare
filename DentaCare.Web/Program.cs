using DentaCare.Web.Configuration;
using DentaCare.Web.Constants;
using DentaCare.Web.Data;
using DentaCare.Web.Data.Seed;
using DentaCare.Web.Extensions;
using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using DentaCare.Web;

var builder = WebApplication.CreateBuilder(args);

// 1) MVC + anti-forgery on every POST + view/validation-message localization
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
})
.AddViewLocalization()
.AddDataAnnotationsLocalization(options =>
{
    options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource));
});
// 2) Settings classes bound to appsettings.json
builder.Services.Configure<ClinicOptions>(builder.Configuration.GetSection(ClinicOptions.SectionName));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection(UploadOptions.SectionName));
builder.Services.Configure<WhatsAppOptions>(builder.Configuration.GetSection(WhatsAppOptions.SectionName));

// 3) Localization (Arabic / English)
builder.Services.AddLocalizationConfiguration(builder.Configuration);

// 3b) Application services (AccountService and later feature services)
builder.Services.AddApplicationServices();

// 4) Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 5) Identity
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
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 6) Login cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    // Development runs on plain http://localhost, so the cookie must not require HTTPS there.
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// 7) Authorization policies
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.StaffOnly, p => p.RequireRole(Roles.SuperAdmin, Roles.Admin, Roles.Receptionist))
    .AddPolicy(Policies.AdminOnly, p => p.RequireRole(Roles.SuperAdmin, Roles.Admin))
    .AddPolicy(Policies.DoctorOnly, p => p.RequireRole(Roles.Doctor))
    .AddPolicy(Policies.PatientOnly, p => p.RequireRole(Roles.Patient));

var app = builder.Build();

var clinicOptions = app.Services.GetRequiredService<IOptions<ClinicOptions>>().Value;

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler($"/{clinicOptions.DefaultCulture}/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseDefaultCultureRedirect();   // "/" -> "/ar"
app.UseRouting();
app.UseRequestLocalization();      // after routing: it reads {culture} from the route
app.UseAuthentication();           // who are you?
app.UseAuthorization();            // what may you do?

app.MapStaticAssets();

var cultureConstraint = string.Join("|", clinicOptions.SupportedCultures); // "ar|en"

app.MapControllerRoute(
    name: "areas",
    pattern: "{culture}/{area:exists}/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: null,
    constraints: new { culture = cultureConstraint });

app.MapControllerRoute(
    name: "default",
    pattern: "{culture}/{controller=Home}/{action=Index}/{id?}",
    defaults: null,
    constraints: new { culture = cultureConstraint })
    .WithStaticAssets();

await AppDbInitializer.InitializeAsync(app.Services);

app.Run();