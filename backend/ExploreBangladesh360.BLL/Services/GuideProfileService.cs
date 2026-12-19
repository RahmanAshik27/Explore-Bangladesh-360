
using AutoMapper;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.BLL.Services;

public class GuideProfileService : IGuideProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public GuideProfileService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    // Only approved, active and published guides are public
    private IQueryable<GuideProfile> PublicGuides()
    {
        return _context.GuideProfiles
            .AsNoTracking()
            .Include(g => g.User)
            .Where(g =>
                g.IsActive &&
                g.IsPublished &&
                g.User.IsActive &&
                _context.GuideApplications.Any(a =>
                    a.UserId == g.UserId &&
                    a.Status == VerificationStatus.Approved));
    }

    // Public guide search with filters and pagination
    public async Task<PagedResult<GuideProfileResponseDTO>>
        SearchAsync(GuideSearchRequestDTO request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.DistrictId <= 0 ||
            request.MinGroupSize <= 0 ||
            request.MaxDailyRate < 0 ||
            request.Language?.Length > 100)
        {
            throw new ArgumentException(
                "Invalid guide search parameters.");
        }

        var query = PublicGuides();

        if (request.DistrictId.HasValue)
        {
            int districtId = request.DistrictId.Value;

            query = query.Where(g =>
                _context.GuideServiceAreas.Any(sa =>
                    sa.GuideProfileId == g.Id &&
                    sa.DistrictId == districtId));
        }

        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            string language = request.Language.Trim();

            query = query.Where(g =>
                _context.GuideLanguages.Any(gl =>
                    gl.GuideProfileId == g.Id &&
                    gl.LanguageName == language));
        }

        if (request.MaxDailyRate.HasValue)
        {
            decimal maxRate = request.MaxDailyRate.Value;

            query = query.Where(g =>
                g.DailyRate <= maxRate);
        }

        if (request.MinGroupSize.HasValue)
        {
            int groupSize = request.MinGroupSize.Value;

            query = query.Where(g =>
                g.MaxGroupSize >= groupSize);
        }

        var page = await query
            .OrderBy(g => g.Id)
            .ToPagedResultAsync(request);

        return new PagedResult<GuideProfileResponseDTO>
        {
            Items = _mapper.Map<
                List<GuideProfileResponseDTO>>(page.Items),

            TotalCount = page.TotalCount,
            Page = page.Page,
            PageSize = page.PageSize
        };
    }

    // View a public guide by ID
    public async Task<GuideProfileResponseDTO?>
        GetByIdAsync(int guideProfileId)
    {
        if (guideProfileId <= 0)
            return null;

        var profile = await PublicGuides()
            .FirstOrDefaultAsync(g =>
                g.Id == guideProfileId);

        return profile == null
            ? null
            : _mapper.Map<GuideProfileResponseDTO>(
                profile);
    }

    // Approved guide views their own profile
    public async Task<GuideProfileResponseDTO?>
        GetMyProfileAsync(string userId)
    {
        await EnsureGuideAsync(userId);

        var profile = await _context.GuideProfiles
            .AsNoTracking()
            .Include(g => g.User)
            .FirstOrDefaultAsync(g => g.UserId == userId);

        return profile == null
            ? null
            : _mapper.Map<GuideProfileResponseDTO>(
                profile);
    }

    // Approved guide updates their own profile
    public async Task<GuideProfileResponseDTO>
        UpdateMyProfileAsync(
            string userId,
            UpdateGuideProfileDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsureGuideAsync(userId);

        var bio = dto.Bio?.Trim();

        if (string.IsNullOrWhiteSpace(bio) ||
            bio.Length > 2000 ||
            dto.ExperienceYears < 0 ||
            dto.DailyRate < 0 ||
            dto.MaxGroupSize < 1)
        {
            throw new ArgumentException(
                "Invalid guide profile information.");
        }

        var profile = await _context.GuideProfiles
            .Include(g => g.User)
            .FirstOrDefaultAsync(g => g.UserId == userId);

        if (profile == null)
        {
            throw new KeyNotFoundException(
                "Guide profile not found.");
        }

        bool approved = await _context.GuideApplications
            .AnyAsync(a =>
                a.UserId == userId &&
                a.Status == VerificationStatus.Approved);

        if (!approved)
        {
            throw new UnauthorizedAccessException(
                "Guide approval required.");
        }

        profile.Bio = bio;
        profile.ExperienceYears = dto.ExperienceYears;
        profile.DailyRate = dto.DailyRate;
        profile.MaxGroupSize = dto.MaxGroupSize;
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideProfileResponseDTO>(
            profile);
    }

    // Approved guide publishes their completed profile
    public async Task<GuideProfileResponseDTO>
        PublishMyProfileAsync(string userId)
    {
        await EnsureGuideAsync(userId);

        var profile = await _context.GuideProfiles
            .Include(g => g.User)
            .FirstOrDefaultAsync(g => g.UserId == userId);

        if (profile == null)
        {
            throw new KeyNotFoundException(
                "Guide profile not found.");
        }

        bool approved = await _context.GuideApplications
            .AnyAsync(a =>
                a.UserId == userId &&
                a.Status == VerificationStatus.Approved);

        if (!approved)
        {
            throw new UnauthorizedAccessException(
                "Guide approval required.");
        }

        if (!profile.IsActive)
        {
            throw new InvalidOperationException(
                "Guide profile must be activated by an administrator.");
        }

        if (string.IsNullOrWhiteSpace(profile.Bio) ||
            profile.DailyRate <= 0 ||
            profile.MaxGroupSize < 1)
        {
            throw new InvalidOperationException(
                "Complete your bio, daily rate and group size before publishing.");
        }

        profile.IsPublished = true;
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideProfileResponseDTO>(profile);
    }

    // Confirm the user has an active Guide account
    private async Task EnsureGuideAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException();

        var user = await _userManager
            .FindByIdAsync(userId);

        if (user == null ||
            !user.IsActive ||
            !await _userManager.IsInRoleAsync(
                user, AppRoles.Guide))
        {
            throw new UnauthorizedAccessException(
                "Active Guide account required.");
        }
    }
}
