using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class ItineraryActivity
{
    [Key]
    public int Id { get; set; }

    public int TourPlanId { get; set; }

    public int? DestinationId { get; set; }

    public int DayNumber { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ActivityType ActivityType { get; set; }

    [MaxLength(250)]
    public string? Location { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int? TransportRouteId { get; set; }

    public int SortOrder { get; set; }

    public string? Notes { get; set; }

    public bool IsCompleted { get; set; } = false;

    [ForeignKey(nameof(TourPlanId))]
    public TourPlan TourPlan { get; set; } = null!;

    [ForeignKey(nameof(DestinationId))]
    public Destination? Destination { get; set; }

    [ForeignKey(nameof(TransportRouteId))]
    public TransportRoute? TransportRoute { get; set; }

    public ICollection<BudgetItem> BudgetItems { get; set; }
        = new List<BudgetItem>();
}