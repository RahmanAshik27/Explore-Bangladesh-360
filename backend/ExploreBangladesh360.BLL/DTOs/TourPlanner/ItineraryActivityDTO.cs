using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class ItineraryActivityDTO
{
    public int Id { get; set; }

    public int TourPlanId { get; set; }

    public int? DestinationId { get; set; }

    public string? DestinationName { get; set; }

    public int DayNumber { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ActivityType ActivityType { get; set; }

    public string? Location { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int? TransportRouteId { get; set; }

    public int SortOrder { get; set; }

    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }
}