
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class UpdateGuideProfileDTO
{
    [Required]
    [MaxLength(2000)]
    public string Bio { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int ExperienceYears { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal DailyRate { get; set; }

    [Range(1, int.MaxValue)]
    public int MaxGroupSize { get; set; }

    public List<string>? Languages { get; set; }

    public List<int>? DistrictIds { get; set; }
}
