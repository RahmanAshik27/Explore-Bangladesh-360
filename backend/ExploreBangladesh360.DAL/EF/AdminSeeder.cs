using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;

namespace ExploreBangladesh360.DAL.EF;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password)
    {
        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        var admin = new ApplicationUser
        {
            FullName = "System Administrator",
            UserName = email,
            Email = email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(admin, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ",
                result.Errors.Select(e => e.Code));

            throw new InvalidOperationException(errors);
        }

        var roleResult = await userManager.AddToRoleAsync(
            admin, AppRoles.Admin);

        if (!roleResult.Succeeded)
        {
            var rollback = await userManager.DeleteAsync(admin);

            if (!rollback.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin creation failed. Account cleanup required.");
            }

            throw new InvalidOperationException(
                "Failed to assign Admin role.");
        }

        Console.WriteLine("Admin account created successfully.");
    }
}