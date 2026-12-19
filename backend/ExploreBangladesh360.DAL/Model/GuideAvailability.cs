
using System;

namespace ExploreBangladesh360.DAL.Model;

public class GuideAvailability
{
    // Primary Key
    public int Id { get; set; }

    // Foreign Key to GuideProfile
    public int GuideProfileId { get; set; }

    public GuideProfile GuideProfile { get; set; } = null!;

    // Availability date range
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Guide availability status
    public bool IsAvailable { get; set; } = true;

    // Record timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
