namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationDTO : DestinationListDTO
{
    public string Description { get; set; } = string.Empty;

    public string? History { get; set; }

    public string? Address { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? BestVisitingSeason { get; set; }

    public string? OpeningHours { get; set; }

    public string? TravelTips { get; set; }

    public string? SafetyNotes { get; set; }

    public string? AccessibilityNotes { get; set; }

    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}