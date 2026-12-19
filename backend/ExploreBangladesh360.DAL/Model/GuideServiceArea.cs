
using System;

namespace ExploreBangladesh360.DAL.Model;

public class GuideServiceArea
{
    // Primary Key
    public int Id { get; set; }

    // Foreign Key to GuideProfile
    public int GuideProfileId { get; set; }

    public GuideProfile GuideProfile { get; set; } = null!;

    // Foreign Key to District
    public int DistrictId { get; set; }

    public District District { get; set; } = null!;

    // Record creation date
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
