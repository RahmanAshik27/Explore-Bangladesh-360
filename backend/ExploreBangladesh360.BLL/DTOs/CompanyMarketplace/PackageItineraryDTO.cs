using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class PackageItineraryDTO
{
    public int Id { get; set; }
    public int TourPackageId { get; set; }
    public int? DestinationId { get; set; }
    public string? DestinationName { get; set; }
    public int DayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public int SortOrder { get; set; }
}
