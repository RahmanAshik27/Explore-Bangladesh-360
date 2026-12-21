using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class TransportRoute
{
    [Key]
    public int Id { get; set; }

    public int FromDistrictId { get; set; }

    public int ToDistrictId { get; set; }

    public int? DestinationId { get; set; }

    [MaxLength(200)]
    public string? DeparturePoint { get; set; }

    [MaxLength(200)]
    public string? ArrivalPoint { get; set; }

    public TransportType TransportType { get; set; }

    [MaxLength(150)]
    public string? OperatorName { get; set; }

    [MaxLength(100)]
    public string? ServiceClass { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? DistanceKm { get; set; }

    public int? EstimatedDurationMinutes { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinFare { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MaxFare { get; set; }

    public FareBasis FareBasis { get; set; }
        = FareBasis.PerPerson;

    public string? ScheduleNotes { get; set; }

    public string? BookingUrl { get; set; }

    public string? SourceUrl { get; set; }

    public DateTime? LastVerifiedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [ForeignKey(nameof(FromDistrictId))]
    public District FromDistrict { get; set; } = null!;

    [ForeignKey(nameof(ToDistrictId))]
    public District ToDistrict { get; set; } = null!;

    [ForeignKey(nameof(DestinationId))]
    public Destination? Destination { get; set; }

    public ICollection<ItineraryActivity> ItineraryActivities { get; set; }
        = new List<ItineraryActivity>();
}