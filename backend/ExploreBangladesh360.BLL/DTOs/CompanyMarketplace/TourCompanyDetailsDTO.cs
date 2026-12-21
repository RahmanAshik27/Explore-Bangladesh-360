using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class TourCompanyDetailsDTO : TourCompanyDTO
{
    public string OwnerUserId { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
    public string? TradeLicenseNumber { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? RejectionReason { get; set; }
}
