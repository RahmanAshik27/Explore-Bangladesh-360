
using System;
using ExploreBangladesh360.DAL.Enums;

namespace ExploreBangladesh360.BLL.DTOs;

public class GuideApplicationResponseDTO
{
    public int Id { get; set; }

    public string Motivation { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    public VerificationStatus Status { get; set; }

    public string? ReviewNotes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }
}
