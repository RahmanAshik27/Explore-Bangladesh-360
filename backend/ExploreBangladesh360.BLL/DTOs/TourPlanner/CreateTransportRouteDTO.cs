using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class CreateTransportRouteDTO
{
    [Range(1, int.MaxValue)]
    public int FromDistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int ToDistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }

    [MaxLength(200)]
    public string? DeparturePoint { get; set; }

    [MaxLength(200)]
    public string? ArrivalPoint { get; set; }

    [EnumDataType(typeof(TransportType))]
    public TransportType TransportType { get; set; }

    [MaxLength(150)]
    public string? OperatorName { get; set; }

    [MaxLength(100)]
    public string? ServiceClass { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal? DistanceKm { get; set; }

    [Range(1, int.MaxValue)]
    public int? EstimatedDurationMinutes { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MinFare { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MaxFare { get; set; }

    [EnumDataType(typeof(FareBasis))]
    public FareBasis FareBasis { get; set; }
        = FareBasis.PerPerson;

    public string? ScheduleNotes { get; set; }

    [Url]
    public string? BookingUrl { get; set; }

    [Url]
    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }

    public bool IsActive { get; set; } = true;
}