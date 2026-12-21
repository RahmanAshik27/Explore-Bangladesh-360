using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class PackageDeparture
{
    public int Id { get; set; }

    public int TourPackageId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int TotalSeats { get; set; }

    public decimal? PriceOverride { get; set; }

    public DateTime? BookingDeadline { get; set; }

    public DepartureStatus Status { get; set; }
        = DepartureStatus.Scheduled;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public TourPackage TourPackage { get; set; } = null!;

    public ICollection<PackageBooking> PackageBookings { get; set; }
        = new List<PackageBooking>();
}
