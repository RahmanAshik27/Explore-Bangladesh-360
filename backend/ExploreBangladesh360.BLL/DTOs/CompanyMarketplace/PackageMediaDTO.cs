using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class PackageMediaDTO
{
    public int Id { get; set; }
    public int TourPackageId { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public MediaType MediaType { get; set; }
    public string? Caption { get; set; }
    public string? AltText { get; set; }
    public string? Attribution { get; set; }
    public string? License { get; set; }
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}
