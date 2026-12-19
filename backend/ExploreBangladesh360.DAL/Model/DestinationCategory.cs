using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.DAL.Model;

public class DestinationCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Destination> Destinations { get; set; }
    = new List<Destination>();
}