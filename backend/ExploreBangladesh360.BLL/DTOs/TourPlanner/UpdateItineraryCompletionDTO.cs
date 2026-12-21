using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs.TourPlanner;

public class UpdateItineraryCompletionDTO
{
    [Required]
    public bool? IsCompleted { get; set; }
}