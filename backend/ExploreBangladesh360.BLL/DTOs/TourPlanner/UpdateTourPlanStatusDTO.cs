using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class UpdateTourPlanStatusDTO
{
    [EnumDataType(typeof(TourPlanStatus))]
    public TourPlanStatus Status { get; set; }
}