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
using System.Data;

namespace ExploreBangladesh360.BLL.Services;

public class PackageDepartureService : IPackageDepartureService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPackageBookingRepository _bookingRepository;
    private readonly IMapper _mapper;

    public PackageDepartureService(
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

    public async Task<List<PackageDepartureDTO>> GetAllAsync(
        int packageId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        await CompanyMarketplaceRules.EnsurePublicPackageAsync(
            _context, packageId);

        var publicPackages =
            CompanyMarketplaceRules.PublicPackages(_context);

        return await _context.PackageDepartures.AsNoTracking()
            .Where(d => d.TourPackageId == packageId
                && d.Status == DepartureStatus.Scheduled
                && d.StartDate > today
                && publicPackages.Any(p => p.Id == d.TourPackageId))
            .OrderBy(d => d.StartDate)
            .ThenBy(d => d.Id)
            .ProjectTo<PackageDepartureDTO>(
                _mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<PackageDepartureDTO> CreateAsync(
        int packageId, string userId,
        CreatePackageDepartureDTO dto)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, packageId, userId);

        PackageDepartureRules.Validate(dto, package);

        var departure = _mapper.Map<PackageDeparture>(dto);

        departure.TourPackageId = packageId;
        departure.BookingDeadline =
            PackageDepartureRules.ToUtc(dto.BookingDeadline);

        departure.Status = DepartureStatus.Scheduled;
        departure.CreatedAt = DateTime.UtcNow;

        _context.PackageDepartures.Add(departure);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(departure.Id);
    }

    public async Task<PackageDepartureDTO> UpdateAsync(
        int id, string userId, UpdatePackageDepartureDTO dto)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var departure = await _bookingRepository
            .LockDepartureAsync(id)
            ?? throw new KeyNotFoundException(
                "Departure not found.");

        var package =
            await CompanyMarketplaceRules.GetOwnedPackageAsync(
                _context, departure.TourPackageId, userId);

        if (departure.Status != DepartureStatus.Scheduled)
            throw new ConflictException(
                "Only scheduled departures can be modified.");

        if (departure.StartDate
            <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ConflictException(
                "Departure has already started.");
        }

        PackageDepartureRules.Validate(dto, package);

        bool datesChanged =
            departure.StartDate != dto.StartDate
            || departure.EndDate != dto.EndDate;

        if (datesChanged &&
            await _context.PackageBookings.AnyAsync(
                b => b.PackageDepartureId == id))
        {
            throw new ConflictException(
                "Cannot change departure dates after bookings exist.");
        }

        long confirmed =
            await _bookingRepository.CountConfirmedTravelersAsync(id);

        if (dto.TotalSeats < confirmed)
            throw new ConflictException(
                "Seats cannot be reduced below confirmed travelers.");

        _mapper.Map(dto, departure);

        departure.BookingDeadline =
            PackageDepartureRules.ToUtc(dto.BookingDeadline);

        departure.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    public async Task<PackageDepartureDTO> CancelAsync(
        int id, string userId)
    {
        await RequireCompanyAsync(userId);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var departure = await _bookingRepository
            .LockDepartureAsync(id)
            ?? throw new KeyNotFoundException(
                "Departure not found.");

        await CompanyMarketplaceRules.GetOwnedPackageAsync(
            _context, departure.TourPackageId, userId, false);

        if (departure.Status != DepartureStatus.Scheduled &&
            departure.Status != DepartureStatus.Closed)
        {
            throw new ConflictException(
                "Departure cannot be cancelled.");
        }

        if (departure.StartDate
            <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ConflictException(
                "Departure has already started.");
        }

        var bookings = await _context.PackageBookings
            .Where(b => b.PackageDepartureId == id
                && (b.Status == BookingStatus.Pending
                    || b.Status == BookingStatus.Confirmed))
            .ToListAsync();

        var now = DateTime.UtcNow;

        foreach (var booking in bookings)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = now;
            booking.CancellationReason =
                "Departure cancelled by tour company.";
            booking.UpdatedAt = now;
        }

        departure.Status = DepartureStatus.Cancelled;
        departure.UpdatedAt = now;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return await GetDetailsAsync(id);
    }

    private async Task RequireCompanyAsync(string userId)
    {
        await CompanyMarketplaceRules.RequireUserAsync(
            _userManager, userId, AppRoles.TourCompany);
    }

    private async Task<PackageDepartureDTO> GetDetailsAsync(int id)
    {
        return await _context.PackageDepartures.AsNoTracking()
            .Where(d => d.Id == id)
            .ProjectTo<PackageDepartureDTO>(
                _mapper.ConfigurationProvider)
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException(
                "Departure not found.");
    }
}
