using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class PackageItineraryService : IPackageItineraryService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public PackageItineraryService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<List<PackageItineraryDTO>> GetAllAsync(
        int packageId)
    {
        await CompanyMarketplaceRules.EnsurePublicPackageAsync(
            _context, packageId);

        var publicPackages =
            CompanyMarketplaceRules.PublicPackages(_context);

        return await _context.PackageItineraries.AsNoTracking()
            .Where(i => i.TourPackageId == packageId
                && publicPackages.Any(p => p.Id == i.TourPackageId)
                && (!i.DestinationId.HasValue
                    || i.Destination!.IsPublished))
            .OrderBy(i => i.DayNumber)
            .ThenBy(i => i.SortOrder)
            .ThenBy(i => i.Id)
            .ProjectTo<PackageItineraryDTO>(
                _mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<PackageItineraryDTO> CreateAsync(
        int packageId, string userId,
        CreatePackageItineraryDTO dto)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, packageId, userId);

        await ValidateAsync(dto, package);

        var activity = _mapper.Map<PackageItinerary>(dto);

        activity.TourPackageId = packageId;
        activity.Title = activity.Title.Trim();

        _context.PackageItineraries.Add(activity);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(activity.Id);
    }

    public async Task<PackageItineraryDTO> UpdateAsync(
        int id, string userId,
        UpdatePackageItineraryDTO dto)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var activity = await _context.PackageItineraries
            .FirstOrDefaultAsync(i => i.Id == id
                && i.TourPackage.TourCompany.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Itinerary activity not found.");

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, activity.TourPackageId, userId);

        await ValidateAsync(dto, package);

        _mapper.Map(dto, activity);

        activity.Title = activity.Title.Trim();

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var activity = await _context.PackageItineraries
            .FirstOrDefaultAsync(i => i.Id == id
                && i.TourPackage.TourCompany.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Itinerary activity not found.");

        await CompanyMarketplaceRules.GetOwnedPackageAsync(
            _context, activity.TourPackageId, userId);

        _context.PackageItineraries.Remove(activity);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task ValidateAsync(
        CreatePackageItineraryDTO dto, TourPackage package)
    {
        CompanyMarketplaceRules.Validate(dto);

        if (dto.DayNumber > package.DurationDays)
            throw new ValidationException(
                "Day number exceeds the package duration.");

        if (dto.StartTime.HasValue
            && dto.EndTime.HasValue
            && dto.EndTime.Value < dto.StartTime.Value)
        {
            throw new ValidationException(
                "End time cannot precede start time.");
        }

        if (dto.DestinationId.HasValue &&
            !await _context.Destinations.AnyAsync(
                d => d.Id == dto.DestinationId.Value
                    && d.IsPublished))
        {
            throw new ValidationException(
                "Published destination does not exist.");
        }
    }

    private async Task RequireCompanyAsync(string userId)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);
    }

    private async Task<PackageItineraryDTO> GetDetailsAsync(
        int id)
    {
        return await _context.PackageItineraries.AsNoTracking()
            .Where(i => i.Id == id)
            .ProjectTo<PackageItineraryDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Itinerary activity not found.");
    }
}
