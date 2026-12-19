using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class DistrictRequestDTO
{
    [Range(1, int.MaxValue)]
    public int DivisionId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? CoverImageUrl { get; set; }
}