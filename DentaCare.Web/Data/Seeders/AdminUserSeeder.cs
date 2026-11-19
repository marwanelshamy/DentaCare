using DentaCare.Web.Constants;
using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace DentaCare.Web.Data.Seed;

public static class AdminUserSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration config,
        ILogger logger)
    {
        var email = config["Seed:AdminEmail"];
        var fullName = config["Seed:AdminFullName"] ?? "System Admin";
        var password = config["Seed:AdminPassword"]; // from User Secrets, never from appsettings.json

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin user not seeded: Seed:AdminEmail or Seed:AdminPassword is missing.");
            return;
        }

        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
            return; // never overwrite an existing admin

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            PreferredLanguage = "ar",
            IsActive = true
        };

        var create = await userManager.CreateAsync(admin, password);
        if (!create.Succeeded)
        {
            logger.LogError("Could not create admin: {Errors}",
                string.Join(", ", create.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, Roles.Admin);
        logger.LogInformation("Admin user created: {Email}", email);
    }
}