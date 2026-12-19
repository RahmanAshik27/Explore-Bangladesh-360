
using ExploreBangladesh360.BLL.DTOs;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class GuideAvailabilityService : IGuideAvailabilityService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public GuideAvailabilityService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Public: Get availability of a published guide
    public async Task<IReadOnlyList<GuideAvailabilityResponseDTO>>
        GetByGuideIdAsync(int guideProfileId)
    {
        if (guideProfileId <= 0)
            throw new KeyNotFoundException(
                "Guide not found.");

        bool publicGuide = await _context.GuideProfiles
            .AsNoTracking()
            .AnyAsync(g =>
                g.Id == guideProfileId &&
                g.IsActive &&
                g.IsPublished &&
                g.User.IsActive &&
                _context.GuideApplications.Any(a =>
                    a.UserId == g.UserId &&
                    a.Status == VerificationStatus.Approved));

        if (!publicGuide)
            throw new KeyNotFoundException(
                "Published guide not found.");

        return await _context.GuideAvailabilities
            .AsNoTracking()
            .Where(a => a.GuideProfileId == guideProfileId)
            .OrderBy(a => a.StartDate)
            .Select(a => new GuideAvailabilityResponseDTO
            {
                Id = a.Id,
                GuideProfileId = a.GuideProfileId,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                IsAvailable = a.IsAvailable
            })
            .ToListAsync();
    }

    // Guide: View own availability
    public async Task<IReadOnlyList<GuideAvailabilityResponseDTO>>
        GetMyAvailabilityAsync(string guideUserId)
    {
        var profile = await GetApprovedGuideAsync(guideUserId);

        return await _context.GuideAvailabilities
            .AsNoTracking()
            .Where(a => a.GuideProfileId == profile.Id)
            .OrderBy(a => a.StartDate)
            .Select(a => new GuideAvailabilityResponseDTO
            {
                Id = a.Id,
                GuideProfileId = a.GuideProfileId,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                IsAvailable = a.IsAvailable
            })
            .ToListAsync();
    }

    // Guide: Add or update an availability period
    public async Task<GuideAvailabilityResponseDTO>
        SetMyAvailabilityAsync(
            string guideUserId,
            UpdateGuideAvailabilityDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        ValidateDates(dto.StartDate, dto.EndDate);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var profile = await GetApprovedGuideAsync(guideUserId);

        // Find an exact matching period for updating
        var existing = await _context.GuideAvailabilities
            .FirstOrDefaultAsync(a =>
                a.GuideProfileId == profile.Id &&
                a.StartDate == dto.StartDate &&
                a.EndDate == dto.EndDate);

        int? existingId = existing?.Id;

        // Reject overlapping availability records
        bool overlaps = await _context.GuideAvailabilities
            .AnyAsync(a =>
                a.GuideProfileId == profile.Id &&
                (!existingId.HasValue ||
                 a.Id != existingId.Value) &&
                a.StartDate <= dto.EndDate &&
                a.EndDate >= dto.StartDate);

        if (overlaps)
        {
            throw new InvalidOperationException(
                "This period overlaps another availability record.");
        }

        // Confirmed bookings cannot be marked unavailable
        if (!dto.IsAvailable)
        {
            bool hasConfirmedBooking =
                await _context.GuideBookings.AnyAsync(b =>
                    b.GuideProfileId == profile.Id &&
                    b.Status == BookingStatus.Confirmed &&
                    b.StartDate <= dto.EndDate &&
                    b.EndDate >= dto.StartDate);

            if (hasConfirmedBooking)
            {
                throw new InvalidOperationException(
                    "Cannot block dates containing a confirmed booking.");
            }
        }

        GuideAvailability availability;

        if (existing != null)
        {
            // Update the existing exact date range
            availability = existing;
            availability.IsAvailable = dto.IsAvailable;
            availability.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // Create a new availability period
            availability = new GuideAvailability
            {
                GuideProfileId = profile.Id,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsAvailable = dto.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            _context.GuideAvailabilities.Add(availability);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new GuideAvailabilityResponseDTO
        {
            Id = availability.Id,
            GuideProfileId = availability.GuideProfileId,
            StartDate = availability.StartDate,
            EndDate = availability.EndDate,
            IsAvailable = availability.IsAvailable
        };
    }

    // Verify that the user is an approved guide
    private async Task<GuideProfile> GetApprovedGuideAsync(
        string guideUserId)
    {
        if (string.IsNullOrWhiteSpace(guideUserId))
            throw new UnauthorizedAccessException();

        var user = await _userManager
            .FindByIdAsync(guideUserId);

        if (user == null ||
            !user.IsActive ||
            !await _userManager.IsInRoleAsync(
                user, AppRoles.Guide))
        {
            throw new UnauthorizedAccessException(
                "Active Guide account required.");
        }

        bool approved = await _context.GuideApplications
            .AnyAsync(a =>
                a.UserId == guideUserId &&
                a.Status == VerificationStatus.Approved);

        if (!approved)
        {
            throw new UnauthorizedAccessException(
                "Guide approval required.");
        }

        var profile = await _context.GuideProfiles
            .FirstOrDefaultAsync(g =>
                g.UserId == guideUserId);

        return profile ?? throw new KeyNotFoundException(
            "Guide profile not found.");
    }

    // Validate the availability dates
    private static void ValidateDates(
        DateTime startDate,
        DateTime endDate)
    {
        if (startDate == default ||
            endDate == default ||
            startDate.Kind != DateTimeKind.Utc ||
            endDate.Kind != DateTimeKind.Utc ||
            startDate.TimeOfDay != TimeSpan.Zero ||
            endDate.TimeOfDay != TimeSpan.Zero)
        {
            throw new ArgumentException(
                "Availability dates must use UTC midnight.");
        }

        if (startDate.Date < DateTime.UtcNow.Date ||
            endDate.Date < startDate.Date)
        {
            throw new ArgumentException(
                "Invalid availability date range.");
        }
    }
}
