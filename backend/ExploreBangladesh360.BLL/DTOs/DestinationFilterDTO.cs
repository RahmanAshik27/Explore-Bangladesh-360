using ExploreBangladesh360.BLL.Common;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationFilterDTO : PaginationRequest
{
    [MaxLength(150)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int? DivisionId { get; set; }

    [Range(1, int.MaxValue)]
    public int? DistrictId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    public bool? IsFeatured { get; set; }

    public bool? IsHiddenGem { get; set; }
}