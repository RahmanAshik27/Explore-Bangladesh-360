using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class TourCompanyDTO
{
    public int Id { get; set; }
    public int DistrictId { get; set; }
    public string DistrictName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? EstablishedYear { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
