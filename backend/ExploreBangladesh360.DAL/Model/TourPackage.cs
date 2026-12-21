using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class TourPackage
{
    public int Id { get; set; }

    public int TourCompanyId { get; set; }

    public int DestinationId { get; set; }

    public int StartingDistrictId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }

    public string Description { get; set; } = string.Empty;

    public PackageType PackageType { get; set; }
        = PackageType.Group;

    public int DurationDays { get; set; }

    public int DurationNights { get; set; }

    public decimal PricePerPerson { get; set; }

    public decimal? DiscountPrice { get; set; }

    public int MinTravelers { get; set; }

    public int MaxTravelers { get; set; }

    public bool IncludesTransport { get; set; }

    public bool IncludesAccommodation { get; set; }

    public bool IncludesMeals { get; set; }

    public bool IncludesGuide { get; set; }

    public string? Inclusions { get; set; }

    public string? Exclusions { get; set; }

    public string? CancellationPolicy { get; set; }

    public string? TermsAndConditions { get; set; }

    public bool IsPublished { get; set; } = false;

    public bool IsFeatured { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public TourCompany TourCompany { get; set; } = null!;

    public Destination Destination { get; set; } = null!;

    public District StartingDistrict { get; set; } = null!;

    public ICollection<PackageBooking> PackageBookings { get; set; }
        = new List<PackageBooking>();

    public ICollection<PackageItinerary> PackageItineraries { get; set; }
        = new List<PackageItinerary>();

    public ICollection<PackageMedia> PackageMedia { get; set; }
        = new List<PackageMedia>();

    public ICollection<PackageDeparture> PackageDepartures { get; set; }
        = new List<PackageDeparture>();
}
