using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class CreateTourPlanDTO
{
    [Range(1, int.MaxValue)]
    public int DestinationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int StartingDistrictId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    [Range(1, int.MaxValue)]
    public int TravelerCount { get; set; } = 1;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? BudgetLimit { get; set; }

    [EnumDataType(typeof(TravelStyle))]
    public TravelStyle TravelStyle { get; set; }
        = TravelStyle.Standard;

    [EnumDataType(typeof(TransportType))]
    public TransportType? PreferredTransport { get; set; }
}