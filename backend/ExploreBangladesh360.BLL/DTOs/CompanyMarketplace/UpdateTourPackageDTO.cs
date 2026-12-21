using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class UpdateTourPackageDTO
{
    [Range(1, int.MaxValue)]
    public int DestinationId { get; set; }

    [Range(1, int.MaxValue)]
    public int StartingDistrictId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    [Required, StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [EnumDataType(typeof(PackageType))]
    public PackageType PackageType { get; set; }

    [Range(1, int.MaxValue)]
    public int DurationDays { get; set; }

    [Range(0, int.MaxValue)]
    public int DurationNights { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal PricePerPerson { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? DiscountPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int MinTravelers { get; set; }

    [Range(1, int.MaxValue)]
    public int MaxTravelers { get; set; }

    public bool IncludesTransport { get; set; }
    public bool IncludesAccommodation { get; set; }
    public bool IncludesMeals { get; set; }
    public bool IncludesGuide { get; set; }

    [StringLength(2000)]
    public string? Inclusions { get; set; }

    [StringLength(2000)]
    public string? Exclusions { get; set; }

    [StringLength(2000)]
    public string? CancellationPolicy { get; set; }

    [StringLength(3000)]
    public string? TermsAndConditions { get; set; }
}
