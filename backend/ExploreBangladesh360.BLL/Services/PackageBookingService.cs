using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class PackageBookingService : IPackageBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPackageBookingRepository _bookingRepository;
    private readonly IMapper _mapper;

    public PackageBookingService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IPackageBookingRepository bookingRepository,
        IMapper mapper)
    {
        _context = context;
        _userManager = userManager;
        _bookingRepository = bookingRepository;
        _mapper = mapper;
    }

    public async Task<PackageBookingDTO> CreateAsync(
        string userId, CreatePackageBookingDTO dto)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.Tourist);

        CompanyMarketplaceRules.Validate(dto);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var departure = await _bookingRepository
            .LockDepartureAsync(dto.PackageDepartureId)
            ?? throw new KeyNotFoundException(
                "Departure not found.");

        if (departure.TourPackageId != dto.TourPackageId)
            throw new ValidationException(
                "Selected departure does not belong to the package.");

        var package = await GetPackageAsync(dto.TourPackageId);

        PackageDepartureRules.EnsureBookable(
            departure, package, true);

        if (dto.TravelerCount < package.MinTravelers
            || dto.TravelerCount > package.MaxTravelers)
        {
            throw new ValidationException(
                "Traveler count is outside the package limits.");
        }

        long confirmed =
            await _bookingRepository.CountConfirmedTravelersAsync(
                departure.Id);

        if (confirmed + dto.TravelerCount > departure.TotalSeats)
            throw new ConflictException(
                "Insufficient seats.");

        decimal unitPrice =
            departure.PriceOverride
            ?? package.DiscountPrice
            ?? package.PricePerPerson;

        decimal totalAmount = unitPrice * dto.TravelerCount;

        if (totalAmount > 9999999999999999.99m)
            throw new ValidationException(
                "Booking total is too large.");

        var booking = new PackageBooking
        {
            BookingReference = $"PB-{Guid.NewGuid():N}",
            TourPackageId = package.Id,
            PackageDepartureId = departure.Id,
            UserId = userId,
            TravelerCount = dto.TravelerCount,
            ContactName = dto.ContactName.Trim(),
            ContactPhone = dto.ContactPhone.Trim(),
            ContactEmail = dto.ContactEmail.Trim(),
            SpecialRequests =
                CompanyMarketplaceRules.Clean(dto.SpecialRequests),

            UnitPrice = unitPrice,
            TotalAmount = totalAmount,
            Currency = "BDT",
            Status = BookingStatus.Pending,
            BookingDate = DateTime.UtcNow
        };

        _context.PackageBookings.Add(booking);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(booking.Id);
    }

    public async Task<PagedResult<PackageBookingDTO>> GetMineAsync(
        string userId, PaginationRequest request)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.Tourist);

        return await _context.PackageBookings.AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ThenBy(b => b.Id)
            .ProjectTo<PackageBookingDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(request);
    }

    public async Task<PagedResult<PackageBookingDTO>> GetCompanyAsync(
        string userId, PaginationRequest request)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);

        return await _context.PackageBookings.AsNoTracking()
            .Where(b => b.TourPackage.TourCompany.OwnerUserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ThenBy(b => b.Id)
            .ProjectTo<PackageBookingDTO>(
                _mapper.ConfigurationProvider)
            .ToPagedResultAsync(request);
    }

    public async Task<PackageBookingDTO> GetByIdAsync(
        int id, string userId)
    {
        var user = await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId);

        bool isAdmin = await _userManager.IsInRoleAsync(
            user, AppRoles.Admin);

        return await _context.PackageBookings.AsNoTracking()
            .Where(b => b.Id == id &&
                (isAdmin || b.UserId == userId
                    || b.TourPackage.TourCompany.OwnerUserId == userId))
            .ProjectTo<PackageBookingDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Booking not found.");
    }

    public async Task<PackageBookingDTO> ChangeStatusAsync(
        int id, string userId, BookingStatus status,
        UpdatePackageBookingStatusDTO dto)
    {
        var user = await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId);

        CompanyMarketplaceRules.Validate(dto);

        int? departureId = await _context.PackageBookings.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => (int?)b.PackageDepartureId)
            .FirstOrDefaultAsync();

        if (!departureId.HasValue)
            throw new KeyNotFoundException(
                "Booking not found.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var departure = await _bookingRepository
            .LockDepartureAsync(departureId.Value)
            ?? throw new KeyNotFoundException(
                "Departure not found.");

        var booking = await _context.PackageBookings
            .FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new KeyNotFoundException(
                "Booking not found.");

        var package = await GetPackageAsync(booking.TourPackageId);

        bool isCustomer = booking.UserId == userId;
        bool isCompanyOwner =
            package.TourCompany.OwnerUserId == userId;

        if (!isCustomer && !isCompanyOwner)
            throw new KeyNotFoundException(
                "Booking not found.");

        bool canManage = isCompanyOwner
            && await _userManager.IsInRoleAsync(
                user, AppRoles.TourCompany);

        var now = DateTime.UtcNow;
        var reason = CompanyMarketplaceRules.Clean(dto.Reason);

        switch (status)
        {
            case BookingStatus.Confirmed:
                if (!canManage)
                    throw new UnauthorizedAccessException(
                        "Company permission required.");

                if (booking.Status != BookingStatus.Pending)
                    throw new ConflictException(
                        "Only pending bookings can be confirmed.");

                PackageDepartureRules.EnsureBookable(
                    departure, package, false);

                if (booking.TravelerCount < package.MinTravelers
                    || booking.TravelerCount > package.MaxTravelers)
                {
                    throw new ConflictException(
                        "Traveler count is outside the current package limits.");
                }

                long confirmed =
                    await _bookingRepository
                        .CountConfirmedTravelersAsync(departure.Id);

                if (confirmed + booking.TravelerCount
                    > departure.TotalSeats)
                {
                    throw new ConflictException(
                        "Insufficient seats to confirm booking.");
                }

                booking.ConfirmedAt = now;
                break;

            case BookingStatus.Rejected:
                if (!canManage)
                    throw new UnauthorizedAccessException(
                        "Company permission required.");

                if (booking.Status != BookingStatus.Pending)
                    throw new ConflictException(
                        "Only pending bookings can be rejected.");

                booking.CancellationReason = reason;
                break;

            case BookingStatus.Cancelled:
                if (!isCustomer && !canManage)
                    throw new UnauthorizedAccessException();

                if (booking.Status != BookingStatus.Pending
                    && booking.Status != BookingStatus.Confirmed)
                {
                    throw new ConflictException(
                        "Booking cannot be cancelled.");
                }

                booking.CancelledAt = now;
                booking.CancellationReason = reason;
                break;

            case BookingStatus.Completed:
                if (!canManage)
                    throw new UnauthorizedAccessException(
                        "Company permission required.");

                if (booking.Status != BookingStatus.Confirmed)
                    throw new ConflictException(
                        "Only confirmed bookings can be completed.");

                if (DateOnly.FromDateTime(now) <= departure.EndDate)
                    throw new ConflictException(
                        "The scheduled tour has not ended.");

                booking.CompletedAt = now;
                break;

            default:
                throw new ValidationException(
                    "Invalid booking status transition.");
        }

        booking.Status = status;
        booking.UpdatedAt = now;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    private async Task<TourPackage> GetPackageAsync(int id)
    {
        return await _context.TourPackages
            .Include(p => p.Destination)
            .Include(p => p.TourCompany)
                .ThenInclude(c => c.OwnerUser)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException(
                "Package not found.");
    }

    private async Task<PackageBookingDTO> GetDetailsAsync(int id)
    {
        return await _context.PackageBookings.AsNoTracking()
            .Where(b => b.Id == id)
            .ProjectTo<PackageBookingDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Booking not found.");
    }
}
