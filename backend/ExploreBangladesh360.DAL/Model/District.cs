using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExploreBangladesh360.DAL.Model;

public class District
{
    // Primary Key
    [Key]
    public int Id { get; set; }

    public int DivisionId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public string? CoverImageUrl { get; set; }

    [ForeignKey(nameof(DivisionId))]
    public Division Division { get; set; } = null!;

    public ICollection<Destination> Destinations { get; set; }
    = new List<Destination>();

}