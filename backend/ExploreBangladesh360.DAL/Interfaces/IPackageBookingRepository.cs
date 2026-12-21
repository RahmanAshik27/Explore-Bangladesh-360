using ExploreBangladesh360.DAL.Model;

namespace ExploreBangladesh360.DAL.Interfaces;

public interface IPackageBookingRepository
{
    Task<PackageDeparture?> LockDepartureAsync(int departureId);

    Task<long> CountConfirmedTravelersAsync(int departureId);
}
