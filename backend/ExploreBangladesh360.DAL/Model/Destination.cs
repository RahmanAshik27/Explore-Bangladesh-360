using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploreBangladesh360.DAL.Model;

public class Destination
{
    [Key]
    public int Id { get; set; }

    public int DistrictId { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? NameBn { get; set; }

    [Required]
    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? History { get; set; }

    public string? Address { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Longitude { get; set; }

    public string? BestVisitingSeason { get; set; }

    public string? OpeningHours { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedEntryFee { get; set; }

    public int? RecommendedVisitMinutes { get; set; }

    public string? TravelTips { get; set; }

    public string? SafetyNotes { get; set; }

    public string? AccessibilityNotes { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsHiddenGem { get; set; }

    public bool IsPublished { get; set; } = false;

    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(DistrictId))]
    public District District { get; set; } = null!;

    [ForeignKey(nameof(CategoryId))]
    public DestinationCategory Category { get; set; } = null!;

    public ICollection<DestinationMedia> Media { get; set; }
    = new List<DestinationMedia>();

}