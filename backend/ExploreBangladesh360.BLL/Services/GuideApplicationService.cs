
using AutoMapper;
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class GuideApplicationService : IGuideApplicationService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public GuideApplicationService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    // Tourist applies to become a guide
    public async Task<GuideApplicationResponseDTO> ApplyAsync(
        string userId,
        CreateGuideApplicationDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException();

        var motivation = dto.Motivation?.Trim();

        if (string.IsNullOrWhiteSpace(motivation) ||
            motivation.Length > 2000 ||
            dto.ExperienceYears < 0)
        {
            throw new ArgumentException(
                "Invalid guide application information.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException(
                "User not found or inactive.");

        if (await _userManager.IsInRoleAsync(
            user, AppRoles.Guide))
        {
            throw new InvalidOperationException(
                "You are already a registered guide.");
        }

        bool hasActiveApplication =
            await _context.GuideApplications.AnyAsync(a =>
                a.UserId == userId &&
                (a.Status == VerificationStatus.Pending ||
                 a.Status == VerificationStatus.Approved ||
                 a.Status == VerificationStatus.Suspended));

        if (hasActiveApplication)
        {
            throw new InvalidOperationException(
                "You already have an active guide application.");
        }

        bool hasProfile =
            await _context.GuideProfiles.AnyAsync(
                p => p.UserId == userId);

        if (hasProfile)
            throw new InvalidOperationException(
                "A guide profile already exists.");

        var application = new GuideApplication
        {
            UserId = userId,
            Motivation = motivation,
            ExperienceYears = dto.ExperienceYears,
            Status = VerificationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.GuideApplications.Add(application);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return _mapper.Map<GuideApplicationResponseDTO>(
            application);
    }

    // Tourist views their own applications
    public async Task<IReadOnlyList<GuideApplicationResponseDTO>>
        GetMyApplicationsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException();

        var applications = await _context.GuideApplications
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return _mapper.Map<
            List<GuideApplicationResponseDTO>>(
                applications);
    }

    // Admin views applications
    // The controller must enforce Admin authorization.
    public async Task<IReadOnlyList<GuideApplicationResponseDTO>>
        GetAllAsync(VerificationStatus? status = null)
    {
        var query = _context.GuideApplications
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(
                a => a.Status == status.Value);
        }

        var applications = await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return _mapper.Map<
            List<GuideApplicationResponseDTO>>(
                applications);
    }

    // Admin approves a guide application
    public async Task<GuideApplicationResponseDTO> ApproveAsync(
        int applicationId,
        string adminUserId,
        ReviewGuideApplicationDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsureAdminAsync(adminUserId);

        var notes = ValidateNotes(dto.ReviewNotes);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var application = await _context.GuideApplications
            .FirstOrDefaultAsync(a => a.Id == applicationId);

        if (application == null)
            throw new KeyNotFoundException(
                "Guide application not found.");

        if (application.Status != VerificationStatus.Pending)
            throw new InvalidOperationException(
                "Only pending applications can be approved.");

        var user = await _userManager
            .FindByIdAsync(application.UserId);

        if (user == null || !user.IsActive)
            throw new InvalidOperationException(
                "Applicant not found or inactive.");

        bool profileExists =
            await _context.GuideProfiles.AnyAsync(
                p => p.UserId == user.Id);

        if (profileExists)
            throw new InvalidOperationException(
                "Guide profile already exists.");

        // Assign the existing Guide role
        if (!await _userManager.IsInRoleAsync(
            user, AppRoles.Guide))
        {
            var result = await _userManager.AddToRoleAsync(
                user, AppRoles.Guide);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(errors);
            }
        }

        // Create a draft guide profile
        var profile = new GuideProfile
        {
            UserId = user.Id,
            ExperienceYears = application.ExperienceYears,
            Bio = string.Empty,
            DailyRate = 0m,
            MaxGroupSize = 1,
            IsActive = false,
            IsPublished = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.GuideProfiles.Add(profile);

        application.Status = VerificationStatus.Approved;
        application.ReviewNotes = notes;
        application.ReviewedByUserId = adminUserId;
        application.ReviewedAt = DateTime.UtcNow;
        application.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return _mapper.Map<GuideApplicationResponseDTO>(
            application);
    }

    // Admin rejects a guide application
    public async Task<GuideApplicationResponseDTO> RejectAsync(
        int applicationId,
        string adminUserId,
        ReviewGuideApplicationDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsureAdminAsync(adminUserId);

        var notes = ValidateNotes(dto.ReviewNotes);

        var application = await _context.GuideApplications
            .FirstOrDefaultAsync(a => a.Id == applicationId);

        if (application == null)
            throw new KeyNotFoundException(
                "Guide application not found.");

        if (application.Status != VerificationStatus.Pending)
            throw new InvalidOperationException(
                "Only pending applications can be rejected.");

        application.Status = VerificationStatus.Rejected;
        application.ReviewNotes = notes;
        application.ReviewedByUserId = adminUserId;
        application.ReviewedAt = DateTime.UtcNow;
        application.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideApplicationResponseDTO>(
            application);
    }

    // Verify administrator permissions
    private async Task EnsureAdminAsync(string adminUserId)
    {
        if (string.IsNullOrWhiteSpace(adminUserId))
            throw new UnauthorizedAccessException();

        var admin = await _userManager
            .FindByIdAsync(adminUserId);

        if (admin == null ||
            !admin.IsActive ||
            !await _userManager.IsInRoleAsync(
                admin, AppRoles.Admin))
        {
            throw new UnauthorizedAccessException(
                "Administrator permission required.");
        }
    }

    private static string? ValidateNotes(string? notes)
    {
        var trimmed = notes?.Trim();

        if (trimmed?.Length > 1000)
            throw new ArgumentException(
                "Review notes cannot exceed 1000 characters.");

        return trimmed;
    }
}
