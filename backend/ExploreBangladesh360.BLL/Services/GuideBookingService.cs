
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

public class GuideBookingService : IGuideBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public GuideBookingService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
    }

    // Tourist creates a booking request
    public async Task<GuideBookingResponseDTO> CreateAsync(
        string touristUserId,
        CreateGuideBookingDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var tourist = await GetActiveUserAsync(touristUserId);

        if (!await _userManager.IsInRoleAsync(
            tourist, AppRoles.Tourist))
        {
            throw new UnauthorizedAccessException(
                "Tourist account required.");
        }

        ValidateBookingDates(dto.StartDate, dto.EndDate);

        if (dto.GroupSize < 1 ||
            dto.GuideProfileId < 1 ||
            dto.SpecialRequests?.Length > 1000)
        {
            throw new ArgumentException(
                "Invalid booking information.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var profile = await _context.GuideProfiles
            .Include(g => g.User)
            .FirstOrDefaultAsync(g =>
                g.Id == dto.GuideProfileId);

        if (profile == null ||
            !profile.IsActive ||
            !profile.IsPublished ||
            !profile.User.IsActive)
        {
            throw new KeyNotFoundException(
                "Available guide not found.");
        }

        bool approved = await _context.GuideApplications
            .AnyAsync(a =>
                a.UserId == profile.UserId &&
                a.Status == VerificationStatus.Approved);

        if (!approved ||
            !await _userManager.IsInRoleAsync(
                profile.User, AppRoles.Guide))
        {
            throw new InvalidOperationException(
                "Guide is not approved.");
        }

        if (dto.GroupSize > profile.MaxGroupSize)
        {
            throw new ArgumentException(
                "Group size exceeds guide capacity.");
        }

        if (profile.DailyRate <= 0)
        {
            throw new InvalidOperationException(
                "Guide daily rate is not configured.");
        }

        bool available = await IsAvailableAsync(
            profile.Id, dto.StartDate, dto.EndDate);

        if (!available)
        {
            throw new InvalidOperationException(
                "Guide is unavailable for these dates.");
        }

        bool hasConfirmedBooking =
            await HasConfirmedOverlapAsync(
                profile.Id, dto.StartDate, dto.EndDate);

        if (hasConfirmedBooking)
        {
            throw new InvalidOperationException(
                "Guide is already booked for these dates.");
        }

        // Both start and end dates count as booking days
        int totalDays =
            (dto.EndDate.Date - dto.StartDate.Date).Days + 1;

        decimal totalPrice = checked(
            profile.DailyRate * totalDays);

        if (totalPrice > 9999999999999999.99m)
        {
            throw new ArgumentException(
                "Booking price exceeds the supported limit.");
        }

        var booking = new GuideBooking
        {
            GuideProfileId = profile.Id,
            TouristUserId = touristUserId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            GroupSize = dto.GroupSize,
            TotalPrice = totalPrice,
            SpecialRequests = dto.SpecialRequests?.Trim(),
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.GuideBookings.Add(booking);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return _mapper.Map<GuideBookingResponseDTO>(booking);
    }

    // Tourist or guide views their own bookings
    public async Task<IReadOnlyList<GuideBookingResponseDTO>>
        GetMyBookingsAsync(string userId)
    {
        await GetActiveUserAsync(userId);

        var bookings = await _context.GuideBookings
            .AsNoTracking()
            .Where(b =>
                b.TouristUserId == userId ||
                b.GuideProfile.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return _mapper.Map<
            List<GuideBookingResponseDTO>>(bookings);
    }

    // Guide confirms a pending booking
    public async Task<GuideBookingResponseDTO> ConfirmAsync(
        int bookingId,
        string guideUserId)
    {
        await EnsureGuideAsync(guideUserId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var booking = await GetBookingAsync(bookingId);

        EnsureGuideOwnsBooking(booking, guideUserId);

        if (booking.Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending bookings can be confirmed.");
        }

        if (booking.StartDate.Date < DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException(
                "Cannot confirm a booking in the past.");
        }

        if (!booking.GuideProfile.IsActive ||
            booking.GroupSize > booking.GuideProfile.MaxGroupSize)
        {
            throw new InvalidOperationException(
                "Guide is inactive or capacity is insufficient.");
        }

        bool available = await IsAvailableAsync(
            booking.GuideProfileId,
            booking.StartDate,
            booking.EndDate);

        if (!available)
        {
            throw new InvalidOperationException(
                "Guide is unavailable for these dates.");
        }

        bool overlap = await HasConfirmedOverlapAsync(
            booking.GuideProfileId,
            booking.StartDate,
            booking.EndDate,
            booking.Id);

        if (overlap)
        {
            throw new InvalidOperationException(
                "Another confirmed booking overlaps these dates.");
        }

        booking.Status = BookingStatus.Confirmed;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return _mapper.Map<GuideBookingResponseDTO>(booking);
    }

    // Guide rejects a pending booking
    public async Task<GuideBookingResponseDTO> RejectAsync(
        int bookingId,
        string guideUserId)
    {
        await EnsureGuideAsync(guideUserId);

        var booking = await GetBookingAsync(bookingId);

        EnsureGuideOwnsBooking(booking, guideUserId);

        if (booking.Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending bookings can be rejected.");
        }

        booking.Status = BookingStatus.Rejected;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideBookingResponseDTO>(booking);
    }

    // Tourist or assigned guide cancels a booking
    public async Task<GuideBookingResponseDTO> CancelAsync(
        int bookingId,
        string userId)
    {
        await GetActiveUserAsync(userId);

        var booking = await GetBookingAsync(bookingId);

        bool isTourist = booking.TouristUserId == userId;
        bool isGuide = booking.GuideProfile.UserId == userId;

        if (!isTourist && !isGuide)
        {
            throw new UnauthorizedAccessException(
                "You cannot cancel this booking.");
        }

        if (booking.Status != BookingStatus.Pending &&
            booking.Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "This booking cannot be cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideBookingResponseDTO>(booking);
    }

    // Guide completes a confirmed booking
    public async Task<GuideBookingResponseDTO> CompleteAsync(
        int bookingId,
        string guideUserId)
    {
        await EnsureGuideAsync(guideUserId);

        var booking = await GetBookingAsync(bookingId);

        EnsureGuideOwnsBooking(booking, guideUserId);

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "Only confirmed bookings can be completed.");
        }

        if (DateTime.UtcNow.Date <= booking.EndDate.Date)
        {
            throw new InvalidOperationException(
                "The booking period has not ended.");
        }

        booking.Status = BookingStatus.Completed;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<GuideBookingResponseDTO>(booking);
    }

    // -----------------------------
    // Private helper methods
    // -----------------------------

    private async Task<ApplicationUser> GetActiveUserAsync(
        string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Active user account required.");
        }

        return user;
    }

    private async Task EnsureGuideAsync(string guideUserId)
    {
        var user = await GetActiveUserAsync(guideUserId);

        if (!await _userManager.IsInRoleAsync(
            user, AppRoles.Guide))
        {
            throw new UnauthorizedAccessException(
                "Guide permission required.");
        }
    }

    private async Task<GuideBooking> GetBookingAsync(
        int bookingId)
    {
        var booking = await _context.GuideBookings
            .Include(b => b.GuideProfile)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        return booking ?? throw new KeyNotFoundException(
            "Guide booking not found.");
    }

    private static void EnsureGuideOwnsBooking(
        GuideBooking booking,
        string guideUserId)
    {
        if (booking.GuideProfile.UserId != guideUserId)
        {
            throw new UnauthorizedAccessException(
                "You are not the assigned guide.");
        }
    }

    private static void ValidateBookingDates(
        DateTime startDate,
        DateTime endDate)
    {
        if (startDate.Kind != DateTimeKind.Utc ||
            endDate.Kind != DateTimeKind.Utc ||
            startDate.TimeOfDay != TimeSpan.Zero ||
            endDate.TimeOfDay != TimeSpan.Zero)
        {
            throw new ArgumentException(
                "Booking dates must use UTC midnight.");
        }

        if (startDate.Date < DateTime.UtcNow.Date ||
            endDate.Date < startDate.Date)
        {
            throw new ArgumentException(
                "Invalid booking date range.");
        }
    }

    private async Task<bool> IsAvailableAsync(
        int guideProfileId,
        DateTime startDate,
        DateTime endDate)
    {
        // A single available period must cover the trip
        bool hasAvailablePeriod =
            await _context.GuideAvailabilities.AnyAsync(a =>
                a.GuideProfileId == guideProfileId &&
                a.IsAvailable &&
                a.StartDate <= startDate &&
                a.EndDate >= endDate);

        // Explicit unavailable periods take precedence
        bool hasBlockedPeriod =
            await _context.GuideAvailabilities.AnyAsync(a =>
                a.GuideProfileId == guideProfileId &&
                !a.IsAvailable &&
                a.StartDate <= endDate &&
                a.EndDate >= startDate);

        return hasAvailablePeriod && !hasBlockedPeriod;
    }

    private async Task<bool> HasConfirmedOverlapAsync(
        int guideProfileId,
        DateTime startDate,
        DateTime endDate,
        int? excludeBookingId = null)
    {
        return await _context.GuideBookings.AnyAsync(b =>
            b.GuideProfileId == guideProfileId &&
            b.Status == BookingStatus.Confirmed &&
            (!excludeBookingId.HasValue ||
             b.Id != excludeBookingId.Value) &&
            b.StartDate <= endDate &&
            b.EndDate >= startDate);
    }
}
