
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class ReviewGuideApplicationDTO
{
    [MaxLength(1000)]
    public string? ReviewNotes { get; set; }
}
