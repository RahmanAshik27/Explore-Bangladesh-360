using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationRequestDTO
{
    [Range(1, int.MaxValue)]
    public int DistrictId { get; set; }

    [Range(1, int.MaxValue)]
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

    [Range(typeof(decimal), "-90", "90")]
    public decimal? Latitude { get; set; }

    [Range(typeof(decimal), "-180", "180")]
    public decimal? Longitude { get; set; }

    public string? BestVisitingSeason { get; set; }

    public string? OpeningHours { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? EstimatedEntryFee { get; set; }

    [Range(1, int.MaxValue)]
    public int? RecommendedVisitMinutes { get; set; }

    public string? TravelTips { get; set; }

    public string? SafetyNotes { get; set; }

    public string? AccessibilityNotes { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsHiddenGem { get; set; }

    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }
}