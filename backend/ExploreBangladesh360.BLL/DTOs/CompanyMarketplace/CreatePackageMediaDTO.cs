using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs.CompanyMarketplace;

public class CreatePackageMediaDTO
{
    [Required, Url, StringLength(1000)]
    public string MediaUrl { get; set; } = string.Empty;

    [EnumDataType(typeof(MediaType))]
    public MediaType MediaType { get; set; }

    [StringLength(500)]
    public string? Caption { get; set; }

    [StringLength(250)]
    public string? AltText { get; set; }

    [StringLength(500)]
    public string? Attribution { get; set; }

    [StringLength(200)]
    public string? License { get; set; }

    public bool IsCover { get; set; }

    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; }
}
