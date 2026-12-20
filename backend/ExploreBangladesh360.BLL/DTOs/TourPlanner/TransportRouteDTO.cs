using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class TransportRouteDTO
{
    public int Id { get; set; }

    public int FromDistrictId { get; set; }

    public string FromDistrictName { get; set; } = string.Empty;

    public int ToDistrictId { get; set; }

    public string ToDistrictName { get; set; } = string.Empty;

    public int? DestinationId { get; set; }

    public string? DestinationName { get; set; }

    public string? DeparturePoint { get; set; }

    public string? ArrivalPoint { get; set; }

    public TransportType TransportType { get; set; }

    public string? OperatorName { get; set; }

    public string? ServiceClass { get; set; }

    public decimal? DistanceKm { get; set; }

    public int? EstimatedDurationMinutes { get; set; }

    public decimal? MinFare { get; set; }

    public decimal? MaxFare { get; set; }

    public FareBasis FareBasis { get; set; }

    public string? ScheduleNotes { get; set; }

    public string? BookingUrl { get; set; }

    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}