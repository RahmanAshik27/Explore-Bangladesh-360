using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Model;
using ExploreBangladesh360.DAL.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class TourPackageService : ITourPackageService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public TourPackageService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<PagedResult<TourPackageDTO>> GetAllAsync(
        TourPackageFilterDTO filter)
    {
        return await Filter(
                CompanyMarketplaceRules.PublicPackages(_context), filter)
            .OrderByDescending(p => p.IsFeatured)
            .ThenBy(p => p.Title)
            .ThenBy(p => p.Id)
            .ProjectTo<TourPackageDTO>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<TourPackageDTO> GetByIdAsync(int id)
    {
        return await CompanyMarketplaceRules.PublicPackages(_context)
            .Where(p => p.Id == id)
            .ProjectTo<TourPackageDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Published package not found.");
    }

    public async Task<PagedResult<TourPackageDTO>> GetMineAsync(
        string userId, TourPackageFilterDTO filter)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        var query = _context.TourPackages.AsNoTracking()
            .Where(p => p.TourCompany.OwnerUserId == userId);

        return await Filter(query, filter)
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ProjectTo<TourPackageDTO>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<TourPackageDTO> CreateAsync(
        string userId, CreateTourPackageDTO dto)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        await ValidatePackageAsync(dto);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var company = await _context.TourCompanies
            .FirstOrDefaultAsync(c => c.Id == dto.TourCompanyId
                && c.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Company not found.");

        if (!CompanyMarketplaceRules.IsApproved(company))
            throw new ConflictException(
                "Company must be approved and active.");

        var package = _mapper.Map<TourPackage>(dto);

        package.TourCompanyId = company.Id;
        package.Title = package.Title.Trim();
        package.Description = package.Description.Trim();
        package.IsActive = true;
        package.IsPublished = false;
        package.IsFeatured = false;
        package.CreatedAt = DateTime.UtcNow;

        _context.TourPackages.Add(package);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(package.Id);
    }

    public async Task<TourPackageDTO> UpdateAsync(
        int id, string userId, UpdateTourPackageDTO dto)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        await ValidatePackageAsync(dto);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, id, userId);

        bool structuralChange =
            package.DurationDays != dto.DurationDays
            || package.DurationNights != dto.DurationNights
            || package.DestinationId != dto.DestinationId
            || package.StartingDistrictId != dto.StartingDistrictId
            || package.MinTravelers != dto.MinTravelers
            || package.MaxTravelers != dto.MaxTravelers;

        if (structuralChange &&
            await _context.PackageDepartures.AnyAsync(
                d => d.TourPackageId == id))
        {
            throw new ConflictException(
                "Cannot change package structure after departures exist.");
        }

        if (await _context.PackageItineraries.AnyAsync(
            i => i.TourPackageId == id && i.DayNumber > dto.DurationDays))
        {
            throw new ConflictException(
                "Existing itinerary exceeds the new duration.");
        }

        _mapper.Map(dto, package);

        package.Title = package.Title.Trim();
        package.Description = package.Description.Trim();
        package.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, id, userId, false);

        // Soft deletion preserves departures and booking history.
        package.IsPublished = false;
        package.IsActive = false;
        package.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<TourPackageDTO> SetPublishedAsync(
        int id, string userId, bool published)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, id, userId, published);

        if (published && !await _context.Destinations.AnyAsync(
            d => d.Id == package.DestinationId && d.IsPublished))
        {
            throw new ConflictException(
                "Destination must be published.");
        }

        package.IsPublished = published;
        package.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    private async Task<TourPackageDTO> GetDetailsAsync(int id)
    {
        return await _context.TourPackages.AsNoTracking()
            .Where(p => p.Id == id)
            .ProjectTo<TourPackageDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Package not found.");
    }

    private async Task ValidatePackageAsync(UpdateTourPackageDTO dto)
    {
        CompanyMarketplaceRules.Validate(dto);

        if (dto.DurationNights > dto.DurationDays)
            throw new ValidationException(
                "Nights cannot exceed days.");

        if (dto.DiscountPrice > dto.PricePerPerson)
            throw new ValidationException(
                "Discount cannot exceed base price.");

        if (dto.MaxTravelers < dto.MinTravelers)
            throw new ValidationException(
                "Maximum travelers must be at least minimum travelers.");

        if (decimal.Round(dto.PricePerPerson, 2) != dto.PricePerPerson
            || (dto.DiscountPrice.HasValue
                && decimal.Round(dto.DiscountPrice.Value, 2)
                    != dto.DiscountPrice.Value))
        {
            throw new ValidationException(
                "Prices can have at most two decimal places.");
        }

        if (!await _context.Destinations.AnyAsync(
            d => d.Id == dto.DestinationId))
        {
            throw new ValidationException(
                "Destination does not exist.");
        }

        if (!await _context.Districts.AnyAsync(
            d => d.Id == dto.StartingDistrictId))
        {
            throw new ValidationException(
                "Starting district does not exist.");
        }
    }

    private static IQueryable<TourPackage> Filter(
        IQueryable<TourPackage> query,
        TourPackageFilterDTO filter)
    {
        if (filter.MinPrice > filter.MaxPrice)
            throw new ValidationException(
                "Minimum price cannot exceed maximum price.");

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            query = query.Where(p => p.Title.Contains(search)
                || p.Description.Contains(search)
                || p.TourCompany.CompanyName.Contains(search));
        }

        if (filter.DestinationId.HasValue)
            query = query.Where(p =>
                p.DestinationId == filter.DestinationId.Value);

        if (filter.StartingDistrictId.HasValue)
            query = query.Where(p =>
                p.StartingDistrictId == filter.StartingDistrictId.Value);

        if (filter.CompanyId.HasValue)
            query = query.Where(p =>
                p.TourCompanyId == filter.CompanyId.Value);

        if (filter.PackageType.HasValue)
            query = query.Where(p =>
                p.PackageType == filter.PackageType.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(p =>
                (p.DiscountPrice ?? p.PricePerPerson) >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p =>
                (p.DiscountPrice ?? p.PricePerPerson) <= filter.MaxPrice.Value);

        if (filter.DurationDays.HasValue)
            query = query.Where(p =>
                p.DurationDays == filter.DurationDays.Value);

        if (filter.IncludesTransport.HasValue)
            query = query.Where(p =>
                p.IncludesTransport == filter.IncludesTransport.Value);

        if (filter.IncludesAccommodation.HasValue)
            query = query.Where(p =>
                p.IncludesAccommodation == filter.IncludesAccommodation.Value);

        if (filter.IncludesMeals.HasValue)
            query = query.Where(p =>
                p.IncludesMeals == filter.IncludesMeals.Value);

        if (filter.IncludesGuide.HasValue)
            query = query.Where(p =>
                p.IncludesGuide == filter.IncludesGuide.Value);

        if (filter.IsFeatured.HasValue)
            query = query.Where(p =>
                p.IsFeatured == filter.IsFeatured.Value);

        return query;
    }
}
