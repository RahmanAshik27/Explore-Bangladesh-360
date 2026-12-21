using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class PackageMediaService : IPackageMediaService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public PackageMediaService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<List<PackageMediaDTO>> GetAllAsync(
        int packageId)
    {
        await CompanyMarketplaceRules.EnsurePublicPackageAsync(
            _context, packageId);

        var publicPackages =
            CompanyMarketplaceRules.PublicPackages(_context);

        return await _context.PackageMedia.AsNoTracking()
            .Where(m => m.TourPackageId == packageId
                && publicPackages.Any(p => p.Id == m.TourPackageId))
            .OrderByDescending(m => m.IsCover)
            .ThenBy(m => m.SortOrder)
            .ThenBy(m => m.Id)
            .ProjectTo<PackageMediaDTO>(
                _mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<PackageMediaDTO> CreateAsync(
        int packageId, string userId,
        CreatePackageMediaDTO dto)
    {
        await RequireCompanyAsync(userId);

        CompanyMarketplaceRules.Validate(dto);
        CompanyMarketplaceRules.ValidateUrl(dto.MediaUrl);

        if (dto.IsCover && dto.MediaType != MediaType.Image)
            throw new ValidationException(
                "Only images can be used as cover media.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        await CompanyMarketplaceRules.GetOwnedPackageAsync(
            _context, packageId, userId);

        if (dto.IsCover)
            await ClearCoverAsync(packageId);

        var media = _mapper.Map<PackageMedia>(dto);

        media.TourPackageId = packageId;
        media.MediaUrl = media.MediaUrl.Trim();
        media.IsCover = dto.IsCover;
        media.CreatedAt = DateTime.UtcNow;

        _context.PackageMedia.Add(media);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(media.Id);
    }

    public async Task<PackageMediaDTO> SetCoverAsync(
        int id, string userId)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var media = await _context.PackageMedia
            .FirstOrDefaultAsync(m => m.Id == id
                && m.TourPackage.TourCompany.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Package media not found.");

        await CompanyMarketplaceRules.GetOwnedPackageAsync(
            _context, media.TourPackageId, userId);

        if (media.MediaType != MediaType.Image)
            throw new ValidationException(
                "Only images can be used as cover media.");

        if (!media.IsCover)
        {
            await ClearCoverAsync(media.TourPackageId);

            media.IsCover = true;

            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var media = await _context.PackageMedia
            .FirstOrDefaultAsync(m => m.Id == id
                && m.TourPackage.TourCompany.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Package media not found.");

        await CompanyMarketplaceRules.GetOwnedPackageAsync(
            _context, media.TourPackageId, userId);

        _context.PackageMedia.Remove(media);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task ClearCoverAsync(int packageId)
    {
        var existingCover = await _context.PackageMedia
            .Where(m => m.TourPackageId == packageId
                && m.IsCover)
            .ToListAsync();

        foreach (var media in existingCover)
            media.IsCover = false;

        // Save removal before assigning a new unique cover.
        await _context.SaveChangesAsync();
    }

    private async Task RequireCompanyAsync(string userId)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);
    }

    private async Task<PackageMediaDTO> GetDetailsAsync(int id)
    {
        return await _context.PackageMedia.AsNoTracking()
            .Where(m => m.Id == id)
            .ProjectTo<PackageMediaDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Package media not found.");
    }
}
