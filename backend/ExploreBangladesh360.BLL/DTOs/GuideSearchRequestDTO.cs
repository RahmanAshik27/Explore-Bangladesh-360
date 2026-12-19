
using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.BLL.Common;

namespace ExploreBangladesh360.BLL.DTOs;

public class GuideSearchRequestDTO : PaginationRequest
{
    // Filter guides by district
    [Range(1, int.MaxValue)]
    public int? DistrictId { get; set; }

    // Filter guides by spoken language
    [MaxLength(100)]
    public string? Language { get; set; }

    // Maximum daily guide rate
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MaxDailyRate { get; set; }

    // Required guide group capacity
    [Range(1, int.MaxValue)]
    public int? MinGroupSize { get; set; }
}
