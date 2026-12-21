using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class PackageBooking
{
    public int Id { get; set; }

    public string BookingReference { get; set; } = string.Empty;

    public int TourPackageId { get; set; }

    public int PackageDepartureId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int TravelerCount { get; set; }

    public string ContactName { get; set; } = string.Empty;

    public string ContactPhone { get; set; } = string.Empty;

    public string ContactEmail { get; set; } = string.Empty;

    public string? SpecialRequests { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = "BDT";

    public BookingStatus Status { get; set; }
        = BookingStatus.Pending;

    public DateTime BookingDate { get; set; }
        = DateTime.UtcNow;

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public TourPackage TourPackage { get; set; } = null!;

    public PackageDeparture PackageDeparture { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;
}
