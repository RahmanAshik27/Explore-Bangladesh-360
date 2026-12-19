
using System;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.DAL.Model;

public class GuideProfile
{
    public int Id { get; set; }

    // One guide profile belongs to one existing user
    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    // Guide information
    [MaxLength(2000)]
    public string Bio { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    // Guide service details
    public decimal DailyRate { get; set; }

    public int MaxGroupSize { get; set; } = 1;

    // Visibility and status
    public bool IsActive { get; set; } = false;

    public bool IsPublished { get; set; } = false;

    // Record timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
