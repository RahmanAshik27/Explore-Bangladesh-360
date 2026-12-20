namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class BudgetSummaryDTO
{
    public int TourPlanId { get; set; }

    public decimal? BudgetLimit { get; set; }

    public decimal TotalEstimatedBudget { get; set; }

    public decimal TotalRecordedActualCost { get; set; }

    public decimal? RemainingEstimatedBudget { get; set; }

    public int TotalItems { get; set; }

    public int RecordedExpenseCount { get; set; }

    public int UnrecordedExpenseCount { get; set; }

    public bool? IsOverBudget { get; set; }

    public string Currency { get; set; } = "BDT";
}