
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.DAL.Model;

public class GuideLanguage
{
    // Primary Key
    public int Id { get; set; }

    // Foreign Key to GuideProfile
    public int GuideProfileId { get; set; }

    public GuideProfile GuideProfile { get; set; } = null!;

    // Language information
    [Required]
    [MaxLength(100)]
    public string LanguageName { get; set; } = string.Empty;
}
