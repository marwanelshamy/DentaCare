using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Data.Seed;

public static class AppDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        // Seeding runs outside an HTTP request, so we create our own DI scope.
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("AppDbInitializer");
        var env = sp.GetRequiredService<IHostEnvironment>();
        var config = sp.GetRequiredService<IConfiguration>();
        var db = sp.GetRequiredService<AppDbContext>();

        // Apply migrations automatically in Development.
        // In production this happens only if you set "Database:AutoMigrate": true.
        if (env.IsDevelopment() || config.GetValue<bool>("Database:AutoMigrate"))
        {
            await db.Database.MigrateAsync();
        }

        await RoleSeeder.SeedAsync(sp.GetRequiredService<RoleManager<IdentityRole>>(), logger);
        await AdminUserSeeder.SeedAsync(sp.GetRequiredService<UserManager<ApplicationUser>>(), config, logger);
        await SpecializationSeeder.SeedAsync(db, logger);
    }
}