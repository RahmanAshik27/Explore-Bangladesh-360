using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreateTourCompanyDTO
{
    [Range(1, int.MaxValue)]
    public int DistrictId { get; set; }

    [Required, StringLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(100)]
    public string? RegistrationNumber { get; set; }

    [StringLength(100)]
    public string? TradeLicenseNumber { get; set; }

    [Range(1, 9999)]
    public int? EstablishedYear { get; set; }

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Url, StringLength(1000)]
    public string? WebsiteUrl { get; set; }

    [Url, StringLength(1000)]
    public string? FacebookUrl { get; set; }

    [Url, StringLength(1000)]
    public string? LogoUrl { get; set; }

    [Url, StringLength(1000)]
    public string? CoverImageUrl { get; set; }
}
