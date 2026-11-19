
using DentaCare.Web.Constants;
using Microsoft.AspNetCore.Identity;

namespace DentaCare.Web.Data.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager , ILogger logger)
    {
        foreach (var roleName in Roles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue; // already there, so running this twice is safe

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));

            if (result.Succeeded)
                logger.LogInformation("Role created: {Role}", roleName);
            else
                logger.LogError("Could not create role {Role}: {Errors}",
                    roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
        }

    }



}