using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreatePackageBookingDTO
{
    [Range(1, int.MaxValue)]
    public int TourPackageId { get; set; }

    [Range(1, int.MaxValue)]
    public int PackageDepartureId { get; set; }

    [Range(1, int.MaxValue)]
    public int TravelerCount { get; set; }

    [Required, StringLength(150)]
    public string ContactName { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string ContactPhone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string ContactEmail { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? SpecialRequests { get; set; }
}
