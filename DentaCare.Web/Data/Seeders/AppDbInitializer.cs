using DentaCare.Web.Data.Seeders;
using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Data.Seed;

public static class AppDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("AppDbInitializer");
        var env = sp.GetRequiredService<IHostEnvironment>();
        var config = sp.GetRequiredService<IConfiguration>();
        var db = sp.GetRequiredService<AppDbContext>();

        if (env.IsDevelopment() || config.GetValue<bool>("Database:AutoMigrate"))
        {
            await db.Database.MigrateAsync();
        }

        await RoleSeeder.SeedAsync(sp.GetRequiredService<RoleManager<IdentityRole>>(), logger);
        await AdminUserSeeder.SeedAsync(sp.GetRequiredService<UserManager<ApplicationUser>>(), config, logger);
        await SpecializationSeeder.SeedAsync(db, logger);
        await ServiceCatalogSeeder.SeedAsync(db, logger);
        await BranchSeeder.SeedAsync(db, logger);
    }
}