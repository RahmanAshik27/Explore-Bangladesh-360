using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.BLL.Common;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class TourPlanFilterDTO : PaginationRequest
{
    [MaxLength(150)]
    public string? Search { get; set; }

    [EnumDataType(typeof(TourPlanStatus))]
    public TourPlanStatus? Status { get; set; }

    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }
}