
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

        // Filter by district
        if (request.DistrictId.HasValue)
        {
            int districtId = request.DistrictId.Value;

            query = query.Where(g =>
                _context.GuideServiceAreas.Any(sa =>
                    sa.GuideProfileId == g.Id &&
                    sa.DistrictId == districtId));
        }

        // Filter by language
        if (!string.IsNullOrWhiteSpace(request.Language))
        {
            string language = request.Language.Trim();

            query = query.Where(g =>
                _context.GuideLanguages.Any(gl =>
                    gl.GuideProfileId == g.Id &&
                    gl.LanguageName == language));
        }

        // Filter by maximum daily rate
        if (request.MaxDailyRate.HasValue)
        {
            decimal maxRate = request.MaxDailyRate.Value;

            query = query.Where(g =>
                g.DailyRate <= maxRate);
        }

        // Filter by group size
        if (request.MinGroupSize.HasValue)
        {
            int groupSize = request.MinGroupSize.Value;

            query = query.Where(g =>
                g.MaxGroupSize >= groupSize);
        }

        var page = await query
            .OrderBy(g => g.Id)
            .ToPagedResultAsync(request);

        var guideDTOs = _mapper.Map<
            List<GuideProfileResponseDTO>>(page.Items);

        // Include languages and districts in search results
        await PopulateProfileDetailsAsync(guideDTOs);

        return new PagedResult<GuideProfileResponseDTO>
        {
            Items = guideDTOs,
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
            : await MapProfileWithDetailsAsync(profile);
    }

    // Approved guide views their own profile
    public async Task<GuideProfileResponseDTO?>
        GetMyProfileAsync(string userId)
    {
        await EnsureGuideAsync(userId);

        var profile = await _context.GuideProfiles
            .AsNoTracking()
            .Include(g => g.User)
            .FirstOrDefaultAsync(g =>
                g.UserId == userId);

        return profile == null
            ? null
            : await MapProfileWithDetailsAsync(profile);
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
            .FirstOrDefaultAsync(g =>
                g.UserId == userId);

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

        // Update basic profile information
        profile.Bio = bio;
        profile.ExperienceYears = dto.ExperienceYears;
        profile.DailyRate = dto.DailyRate;
        profile.MaxGroupSize = dto.MaxGroupSize;
        profile.UpdatedAt = DateTime.UtcNow;

        // Update languages if provided
        if (dto.Languages != null)
        {
            var languages = dto.Languages
                .Select(l => l?.Trim() ?? string.Empty)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (languages.Any(l =>
                string.IsNullOrWhiteSpace(l) ||
                l.Length > 100))
            {
                throw new ArgumentException(
                    "Invalid guide language.");
            }

            var existingLanguages =
                await _context.GuideLanguages
                    .Where(l =>
                        l.GuideProfileId == profile.Id)
                    .ToListAsync();

            var requestedLanguages = new HashSet<string>(
                languages,
                StringComparer.OrdinalIgnoreCase);

            // Remove unselected languages
            _context.GuideLanguages.RemoveRange(
                existingLanguages.Where(l =>
                    !requestedLanguages.Contains(
                        l.LanguageName)));

            // Add newly selected languages
            foreach (var language in languages)
            {
                bool alreadyExists = existingLanguages.Any(l =>
                    string.Equals(
                        l.LanguageName,
                        language,
                        StringComparison.OrdinalIgnoreCase));

                if (!alreadyExists)
                {
                    _context.GuideLanguages.Add(
                        new GuideLanguage
                        {
                            GuideProfileId = profile.Id,
                            LanguageName = language
                        });
                }
            }
        }

        // Update service districts if provided
        if (dto.DistrictIds != null)
        {
            var districtIds = dto.DistrictIds
                .Distinct()
                .ToList();

            if (districtIds.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "Invalid district ID.");
            }

            // Verify that all district IDs exist
            int validDistrictCount = await _context
                .Set<District>()
                .CountAsync(d =>
                    districtIds.Contains(d.Id));

            if (validDistrictCount != districtIds.Count)
            {
                throw new ArgumentException(
                    "One or more districts do not exist.");
            }

            var existingAreas =
                await _context.GuideServiceAreas
                    .Where(a =>
                        a.GuideProfileId == profile.Id)
                    .ToListAsync();

            var requestedDistricts =
                districtIds.ToHashSet();

            // Remove unselected districts
            _context.GuideServiceAreas.RemoveRange(
                existingAreas.Where(a =>
                    !requestedDistricts.Contains(
                        a.DistrictId)));

            // Add newly selected districts
            foreach (var districtId in districtIds)
            {
                bool alreadyExists = existingAreas.Any(a =>
                    a.DistrictId == districtId);

                if (!alreadyExists)
                {
                    _context.GuideServiceAreas.Add(
                        new GuideServiceArea
                        {
                            GuideProfileId = profile.Id,
                            DistrictId = districtId
                        });
                }
            }
        }

        // Save all changes together
        await _context.SaveChangesAsync();

        // Return profile with languages and districts
        return await MapProfileWithDetailsAsync(profile);
    }

    // Approved guide publishes their completed profile
    public async Task<GuideProfileResponseDTO>
        PublishMyProfileAsync(string userId)
    {
        await EnsureGuideAsync(userId);

        var profile = await _context.GuideProfiles
            .Include(g => g.User)
            .FirstOrDefaultAsync(g =>
                g.UserId == userId);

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

        return await MapProfileWithDetailsAsync(profile);
    }

    // Convert one guide profile to a detailed DTO
    private async Task<GuideProfileResponseDTO>
        MapProfileWithDetailsAsync(GuideProfile profile)
    {
        var dto = _mapper.Map<GuideProfileResponseDTO>(
            profile);

        await PopulateProfileDetailsAsync(
            new List<GuideProfileResponseDTO> { dto });

        return dto;
    }

    // Load languages and districts for one or multiple guides
    private async Task PopulateProfileDetailsAsync(
        List<GuideProfileResponseDTO> guideDTOs)
    {
        if (guideDTOs.Count == 0)
            return;

        var guideIds = guideDTOs
            .Select(g => g.Id)
            .Distinct()
            .ToList();

        // Load languages from the database
        var languages = await _context.GuideLanguages
            .AsNoTracking()
            .Where(l =>
                guideIds.Contains(l.GuideProfileId))
            .Select(l => new
            {
                l.GuideProfileId,
                l.LanguageName
            })
            .ToListAsync();

        // Load service districts from the database
        var districts = await _context.GuideServiceAreas
            .AsNoTracking()
            .Where(a =>
                guideIds.Contains(a.GuideProfileId))
            .Select(a => new
            {
                a.GuideProfileId,
                a.DistrictId
            })
            .ToListAsync();

        // Populate the response DTOs
        foreach (var dto in guideDTOs)
        {
            dto.Languages = languages
                .Where(l =>
                    l.GuideProfileId == dto.Id)
                .Select(l => l.LanguageName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(l => l)
                .ToList();

            dto.DistrictIds = districts
                .Where(a =>
                    a.GuideProfileId == dto.Id)
                .Select(a => a.DistrictId)
                .Distinct()
                .OrderBy(id => id)
                .ToList();
        }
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
