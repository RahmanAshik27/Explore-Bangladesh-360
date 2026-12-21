using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class BudgetItem
{
    [Key]
    public int Id { get; set; }

    public int TourPlanId { get; set; }

    public int? ItineraryActivityId { get; set; }

    public BudgetCategory Category { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedUnitCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? ActualTotalCost { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [NotMapped]
    public decimal EstimatedTotal =>
        Quantity * EstimatedUnitCost;

    [ForeignKey(nameof(TourPlanId))]
    public TourPlan TourPlan { get; set; } = null!;

    [ForeignKey(nameof(ItineraryActivityId))]
    public ItineraryActivity? ItineraryActivity { get; set; }
}