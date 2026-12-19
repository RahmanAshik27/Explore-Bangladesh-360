
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideAvailabilityConfiguration
    : IEntityTypeConfiguration<GuideAvailability>
{
    public void Configure(EntityTypeBuilder<GuideAvailability> builder)
    {
        // One guide can have multiple availability periods
        builder.HasOne(a => a.GuideProfile)
            .WithMany()
            .HasForeignKey(a => a.GuideProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // Helps search availability for a guide
        builder.HasIndex(a => new
        {
            a.GuideProfileId,
            a.StartDate,
            a.EndDate
        });

        // Availability date validation
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_GuideAvailability_Dates",
                "[EndDate] >= [StartDate]");
        });
    }
}

