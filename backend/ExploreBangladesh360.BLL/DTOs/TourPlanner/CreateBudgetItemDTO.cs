using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class CreateBudgetItemDTO
{
    [Range(1, int.MaxValue)]
    public int? ItineraryActivityId { get; set; }

    [EnumDataType(typeof(BudgetCategory))]
    public BudgetCategory Category { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal EstimatedUnitCost { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? ActualTotalCost { get; set; }

    public string? Notes { get; set; }
}