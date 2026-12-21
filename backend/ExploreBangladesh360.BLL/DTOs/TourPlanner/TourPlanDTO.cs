using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class TourPlanDTO
{
    public int Id { get; set; }

    public int DestinationId { get; set; }

    public string DestinationName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int StartingDistrictId { get; set; }

    public string StartingDistrictName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int TotalDays { get; set; }

    public int TravelerCount { get; set; }

    public decimal? BudgetLimit { get; set; }

    public TravelStyle TravelStyle { get; set; }

    public TransportType? PreferredTransport { get; set; }

    public TourPlanStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}