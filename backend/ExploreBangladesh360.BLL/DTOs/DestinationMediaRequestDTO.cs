using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationMediaRequestDTO
{
    [Required]
    [Url]
    public string MediaUrl { get; set; } = string.Empty;

    [EnumDataType(typeof(MediaType))]
    public MediaType MediaType { get; set; } = MediaType.Image;

    public string? Caption { get; set; }

    public string? AltText { get; set; }

    public string? Attribution { get; set; }

    public string? License { get; set; }

    public bool IsCover { get; set; }

    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; }
}