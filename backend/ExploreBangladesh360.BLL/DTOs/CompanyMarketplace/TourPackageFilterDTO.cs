using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class TourPackageFilterDTO : PaginationRequest
{
    [StringLength(200)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }

    [Range(1, int.MaxValue)]
    public int? StartingDistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CompanyId { get; set; }

    [EnumDataType(typeof(PackageType))]
    public PackageType? PackageType { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MaxPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int? DurationDays { get; set; }

    public bool? IncludesTransport { get; set; }
    public bool? IncludesAccommodation { get; set; }
    public bool? IncludesMeals { get; set; }
    public bool? IncludesGuide { get; set; }
    public bool? IsFeatured { get; set; }
}
