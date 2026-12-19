using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;

namespace ExploreBangladesh360.DAL.EF;

public static class RoleSeeder
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole> roleManager)
    {
        string[] roles =
        {
            AppRoles.Admin,
            AppRoles.Tourist,
            AppRoles.TourCompany,
            AppRoles.Guide
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role: {role}");
                }
            }
        }
    }
}