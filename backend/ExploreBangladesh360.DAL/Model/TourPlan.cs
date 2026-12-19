using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class TourPlan
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    public int DestinationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int StartingDistrictId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int TravelerCount { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? BudgetLimit { get; set; }

    public TravelStyle TravelStyle { get; set; }
        = TravelStyle.Standard;

    public TransportType? PreferredTransport { get; set; }

    public TourPlanStatus Status { get; set; }
        = TourPlanStatus.Draft;

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [NotMapped]
    public int TotalDays =>
        EndDate.DayNumber - StartDate.DayNumber + 1;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [ForeignKey(nameof(DestinationId))]
    public Destination Destination { get; set; } = null!;

    [ForeignKey(nameof(StartingDistrictId))]
    public District StartingDistrict { get; set; } = null!;

    public ICollection<ItineraryActivity> ItineraryActivities { get; set; }
        = new List<ItineraryActivity>();

    public ICollection<BudgetItem> BudgetItems { get; set; }
        = new List<BudgetItem>();
}