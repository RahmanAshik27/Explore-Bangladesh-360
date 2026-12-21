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

public class TourCompanyService : ITourCompanyService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public TourCompanyService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<TourCompanyDetailsDTO> CreateAsync(
        string userId, CreateTourCompanyDTO dto)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.Tourist);

        await ValidateCompanyAsync(dto);

        var company = _mapper.Map<TourCompany>(dto);

        Normalize(company);

        company.OwnerUserId = userId;
        company.VerificationStatus = VerificationStatus.Pending;
        company.IsActive = false;
        company.CreatedAt = DateTime.UtcNow;

        _context.TourCompanies.Add(company);
        await _context.SaveChangesAsync();

        return await GetDetailsAsync(company.Id);
    }

    public async Task<PagedResult<TourCompanyDTO>> GetAllAsync(
        TourCompanyFilterDTO filter)
    {
        var query = _context.TourCompanies.AsNoTracking()
            .Where(c => c.IsActive
                && c.OwnerUser.IsActive
                && c.VerificationStatus
                    == VerificationStatus.Approved);

        return await Filter(query, filter)
            .OrderBy(c => c.CompanyName)
            .ThenBy(c => c.Id)
            .ProjectTo<TourCompanyDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<TourCompanyDTO> GetByIdAsync(int id)
    {
        return await _context.TourCompanies.AsNoTracking()
            .Where(c => c.Id == id
                && c.IsActive
                && c.OwnerUser.IsActive
                && c.VerificationStatus
                    == VerificationStatus.Approved)
            .ProjectTo<TourCompanyDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Approved company not found.");
    }

    public async Task<PagedResult<TourCompanyDetailsDTO>> GetMineAsync(
        string userId, TourCompanyFilterDTO filter)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId);

        var query = _context.TourCompanies.AsNoTracking()
            .Where(c => c.OwnerUserId == userId);

        return await Filter(query, filter)
            .OrderByDescending(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ProjectTo<TourCompanyDetailsDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<PagedResult<TourCompanyDetailsDTO>> GetPendingAsync(
        string adminId, TourCompanyFilterDTO filter)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, adminId, AppRoles.Admin);

        var query = _context.TourCompanies.AsNoTracking()
            .Where(c => c.VerificationStatus
                == VerificationStatus.Pending);

        return await Filter(query, filter)
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ProjectTo<TourCompanyDetailsDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(filter);
    }

    public async Task<TourCompanyDetailsDTO> UpdateAsync(
        int id, string userId, UpdateTourCompanyDTO dto)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId);

        await ValidateCompanyAsync(dto);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var company = await _context.TourCompanies
            .FirstOrDefaultAsync(c => c.Id == id
                && c.OwnerUserId == userId)
            ?? throw new KeyNotFoundException(
                "Company not found.");

        if (company.VerificationStatus == VerificationStatus.Suspended)
            throw new ConflictException(
                "Suspended companies cannot be modified.");

        bool identityChanged =
            company.CompanyName != dto.CompanyName.Trim()
            || company.DistrictId != dto.DistrictId
            || company.RegistrationNumber !=
                CompanyMarketplaceRules.Clean(dto.RegistrationNumber)
            || company.TradeLicenseNumber !=
                CompanyMarketplaceRules.Clean(dto.TradeLicenseNumber);

        _mapper.Map(dto, company);
        Normalize(company);

        if (company.VerificationStatus == VerificationStatus.Rejected
            || (identityChanged &&
                company.VerificationStatus == VerificationStatus.Approved))
        {
            company.VerificationStatus = VerificationStatus.Pending;
            company.IsActive = false;
            company.VerifiedAt = null;
            company.VerifiedByUserId = null;
            company.RejectionReason = null;
        }

        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    public async Task<TourCompanyDetailsDTO> ReviewAsync(
        int id, string adminId, VerificationStatus status,
        ReviewTourCompanyDTO dto)
    {
        CompanyMarketplaceRules.Validate(dto);

        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, adminId, AppRoles.Admin);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var company = await _context.TourCompanies.FindAsync(id)
            ?? throw new KeyNotFoundException(
                "Company not found.");

        if (company.OwnerUserId == adminId)
            throw new UnauthorizedAccessException(
                "Administrators cannot review their own company.");

        var reason = CompanyMarketplaceRules.Clean(dto.Reason);

        switch (status)
        {
            case VerificationStatus.Approved:
                if (company.VerificationStatus != VerificationStatus.Pending
                    && company.VerificationStatus != VerificationStatus.Suspended)
                {
                    throw new ConflictException(
                        "Company cannot be approved from its current status.");
                }

                var owner =
                    await _userManager.FindByIdAsync(company.OwnerUserId);

                if (owner == null || !owner.IsActive)
                    throw new ConflictException(
                        "Company owner is inactive.");

                if (!await _userManager.IsInRoleAsync(
                    owner, AppRoles.TourCompany))
                {
                    var result = await _userManager.AddToRoleAsync(
                        owner, AppRoles.TourCompany);

                    if (!result.Succeeded)
                        throw new ConflictException(
                            "Company role assignment failed.");
                }

                company.IsActive = true;
                company.RejectionReason = null;
                break;

            case VerificationStatus.Rejected:
                if (company.VerificationStatus != VerificationStatus.Pending)
                    throw new ConflictException(
                        "Only pending companies can be rejected.");

                if (reason == null)
                    throw new ValidationException(
                        "Rejection reason is required.");

                company.IsActive = false;
                company.RejectionReason = reason;
                break;

            case VerificationStatus.Suspended:
                if (company.VerificationStatus != VerificationStatus.Approved)
                    throw new ConflictException(
                        "Only approved companies can be suspended.");

                if (reason == null)
                    throw new ValidationException(
                        "Suspension reason is required.");

                company.IsActive = false;
                company.RejectionReason = reason;
                break;

            default:
                throw new ValidationException(
                    "Invalid review status.");
        }

        company.VerificationStatus = status;
        company.VerifiedByUserId = adminId;
        company.VerifiedAt = DateTime.UtcNow;
        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    private async Task<TourCompanyDetailsDTO> GetDetailsAsync(int id)
    {
        return await _context.TourCompanies.AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<TourCompanyDetailsDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Company not found.");
    }

    private async Task ValidateCompanyAsync(CreateTourCompanyDTO dto)
    {
        CompanyMarketplaceRules.Validate(dto);

        if (dto.EstablishedYear > DateTime.UtcNow.Year)
            throw new ValidationException(
                "Established year cannot be in the future.");

        if (!await _context.Districts.AnyAsync(
            d => d.Id == dto.DistrictId))
        {
            throw new ValidationException(
                "District does not exist.");
        }

        CompanyMarketplaceRules.ValidateUrl(dto.WebsiteUrl);
        CompanyMarketplaceRules.ValidateUrl(dto.FacebookUrl);
        CompanyMarketplaceRules.ValidateUrl(dto.LogoUrl);
        CompanyMarketplaceRules.ValidateUrl(dto.CoverImageUrl);
    }

    private static void Normalize(TourCompany company)
    {
        company.CompanyName = company.CompanyName.Trim();
        company.Description = company.Description.Trim();
        company.Email = company.Email.Trim();
        company.Phone = company.Phone.Trim();
        company.Address = company.Address.Trim();

        company.RegistrationNumber =
            CompanyMarketplaceRules.Clean(company.RegistrationNumber);

        company.TradeLicenseNumber =
            CompanyMarketplaceRules.Clean(company.TradeLicenseNumber);
    }

    private static IQueryable<TourCompany> Filter(
        IQueryable<TourCompany> query,
        TourCompanyFilterDTO filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            query = query.Where(c =>
                c.CompanyName.Contains(search)
                || c.Description.Contains(search));
        }

        if (filter.DistrictId.HasValue)
            query = query.Where(c =>
                c.DistrictId == filter.DistrictId.Value);

        return query;
    }
}
