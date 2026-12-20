using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class BudgetItemDTO
{
    public int Id { get; set; }

    public int TourPlanId { get; set; }

    public int? ItineraryActivityId { get; set; }

    public string? ItineraryActivityTitle { get; set; }

    public BudgetCategory Category { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal EstimatedUnitCost { get; set; }

    public decimal EstimatedTotal { get; set; }

    public decimal? ActualTotalCost { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}