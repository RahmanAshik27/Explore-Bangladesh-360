using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

internal static class CompanyMarketplaceRules
{
    public static void Validate(object dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        Validator.ValidateObject(
            dto, new ValidationContext(dto), true);
    }

    public static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null : value.Trim();
    }

    public static void ValidateUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp
                && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ValidationException(
                "Only HTTP and HTTPS URLs are allowed.");
        }
    }

    public static async Task<ApplicationUser> RequireUserAsync(
        UserManager<ApplicationUser> manager,
        string userId,
        string? role = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException();

        var user = await manager.FindByIdAsync(userId);

        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException(
                "User not found or inactive.");

        if (role != null
            && !await manager.IsInRoleAsync(user, role))
        {
            throw new UnauthorizedAccessException(
                "Required role is missing.");
        }

        return user;
    }

    public static bool IsApproved(TourCompany company)
    {
        return company.IsActive &&
            company.VerificationStatus
                == VerificationStatus.Approved;
    }

    public static IQueryable<TourPackage> PublicPackages(
        ApplicationDbContext context)
    {
        return context.TourPackages.AsNoTracking()
            .Where(p => p.IsActive
                && p.IsPublished
                && p.Destination.IsPublished
                && p.TourCompany.IsActive
                && p.TourCompany.OwnerUser.IsActive
                && p.TourCompany.VerificationStatus
                    == VerificationStatus.Approved);
    }

    public static async Task<TourPackage> GetOwnedPackageAsync(
        ApplicationDbContext context,
        int packageId,
        string userId,
        bool requireApproved = true)
    {
        var package = await context.TourPackages
            .Include(p => p.TourCompany)
            .FirstOrDefaultAsync(p =>
                p.Id == packageId &&
                p.TourCompany.OwnerUserId == userId);

        if (package == null)
            throw new KeyNotFoundException(
                "Package not found.");

        if (requireApproved &&
            (!package.IsActive || !IsApproved(package.TourCompany)))
        {
            throw new ConflictException(
                "Package or company is not active and approved.");
        }

        return package;
    }

    public static async Task EnsurePublicPackageAsync(
        ApplicationDbContext context, int packageId)
    {
        if (!await PublicPackages(context)
            .AnyAsync(p => p.Id == packageId))
        {
            throw new KeyNotFoundException(
                "Published package not found.");
        }
    }
}
