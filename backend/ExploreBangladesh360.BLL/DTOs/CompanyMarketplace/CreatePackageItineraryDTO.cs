using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreatePackageItineraryDTO
{
    [Range(1, int.MaxValue)]
    public int? DestinationId { get; set; }

    [Range(1, int.MaxValue)]
    public int DayNumber { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }

    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; }
}
