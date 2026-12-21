using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class TourCompany
{
    public int Id { get; set; }

    public string OwnerUserId { get; set; } = string.Empty;

    public int DistrictId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? RegistrationNumber { get; set; }

    public string? TradeLicenseNumber { get; set; }

    public int? EstablishedYear { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? WebsiteUrl { get; set; }

    public string? FacebookUrl { get; set; }

    public string? LogoUrl { get; set; }

    public string? CoverImageUrl { get; set; }

    public VerificationStatus VerificationStatus { get; set; }
        = VerificationStatus.Pending;

    public DateTime? VerifiedAt { get; set; }

    public string? VerifiedByUserId { get; set; }

    public string? RejectionReason { get; set; }

    public bool IsActive { get; set; } = false;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser OwnerUser { get; set; } = null!;

    public District District { get; set; } = null!;

    public ApplicationUser? VerifiedByUser { get; set; }

    public ICollection<TourPackage> TourPackages { get; set; }
        = new List<TourPackage>();
}
