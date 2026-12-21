using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class TourPackageDTO
{
    public int Id { get; set; }
    public int TourCompanyId { get; set; }
    public string TourCompanyName { get; set; } = string.Empty;
    public int DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public int StartingDistrictId { get; set; }
    public string StartingDistrictName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string Description { get; set; } = string.Empty;
    public PackageType PackageType { get; set; }
    public int DurationDays { get; set; }
    public int DurationNights { get; set; }
    public decimal PricePerPerson { get; set; }
    public decimal? DiscountPrice { get; set; }
    public decimal EffectivePrice { get; set; }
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
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
