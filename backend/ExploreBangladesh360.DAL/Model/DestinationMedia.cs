using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class DestinationMedia
{
    [Key]
    public int Id { get; set; }

    public int DestinationId { get; set; }

    [Required]
    public string MediaUrl { get; set; } = string.Empty;

    public MediaType MediaType { get; set; } = MediaType.Image;

    public string? Caption { get; set; }

    public string? AltText { get; set; }

    public string? Attribution { get; set; }

    public string? License { get; set; }

    public bool IsCover { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(DestinationId))]
    public Destination Destination { get; set; } = null!;
}