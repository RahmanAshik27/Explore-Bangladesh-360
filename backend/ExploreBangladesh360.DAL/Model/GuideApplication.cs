
using System;
using System.ComponentModel.DataAnnotations;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.DAL.Model;

public class GuideApplication
{
    public int Id { get; set; }

    // The user applying to become a guide
    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    // Application information
    [Required]
    [MaxLength(2000)]
    public string Motivation { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    public VerificationStatus Status { get; set; }
        = VerificationStatus.Pending;

    // Administrative review
    [MaxLength(1000)]
    public string? ReviewNotes { get; set; }

    public string? ReviewedByUserId { get; set; }

    public DateTime? ReviewedAt { get; set; }

    // Record timestamps
    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

