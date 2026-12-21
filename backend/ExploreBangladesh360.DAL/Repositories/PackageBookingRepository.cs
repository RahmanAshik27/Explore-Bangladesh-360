using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.DAL.Repositories;

public class PackageBookingRepository : IPackageBookingRepository
{
    private readonly ApplicationDbContext _context;

    public PackageBookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PackageDeparture?> LockDepartureAsync(
        int departureId)
    {
        if (_context.Database.CurrentTransaction == null)
            throw new InvalidOperationException(
                "A database transaction is required.");

        return await _context.PackageDepartures
            .FromSqlInterpolated(
                $@"SELECT * FROM [PackageDepartures]
                   WITH (UPDLOCK, HOLDLOCK)
                   WHERE [Id] = {departureId}")
            .SingleOrDefaultAsync();
    }

    public async Task<long> CountConfirmedTravelersAsync(
        int departureId)
    {
        return await _context.PackageBookings
            .Where(b => b.PackageDepartureId == departureId
                && b.Status == BookingStatus.Confirmed)
            .SumAsync(b => (long?)b.TravelerCount) ?? 0L;
    }
}
