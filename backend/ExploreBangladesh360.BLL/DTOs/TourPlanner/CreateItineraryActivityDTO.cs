using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class CreateItineraryActivityDTO
{
    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }

    [Range(1, int.MaxValue)]
    public int DayNumber { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [EnumDataType(typeof(ActivityType))]
    public ActivityType ActivityType { get; set; }

    [MaxLength(250)]
    public string? Location { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    [Range(1, int.MaxValue)]
    public int? TransportRouteId { get; set; }

    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; }

    public string? Notes { get; set; }
}