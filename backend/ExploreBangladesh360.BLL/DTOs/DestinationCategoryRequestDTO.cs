using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class DestinationCategoryRequestDTO
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
}