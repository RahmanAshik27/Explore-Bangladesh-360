
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class CreateGuideApplicationDTO
{
    [Required]
    [MaxLength(2000)]
    public string Motivation { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int ExperienceYears { get; set; }
}
