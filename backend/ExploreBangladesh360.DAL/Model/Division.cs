using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.DAL.Model;

public class Division
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NameBn { get; set; }

    public string? Description { get; set; }

    public ICollection<District> Districts { get; set; }
        = new List<District>();
}