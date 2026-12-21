
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideProfileConfiguration
    : IEntityTypeConfiguration<GuideProfile>
{
    public void Configure(EntityTypeBuilder<GuideProfile> builder)
    {
        // One-to-One: ApplicationUser -> GuideProfile
        builder.HasOne(g => g.User)
            .WithOne()
            .HasForeignKey<GuideProfile>(g => g.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Required user reference
        builder.Property(g => g.UserId)
            .IsRequired();

        // Daily rate precision
        builder.Property(g => g.DailyRate)
            .HasPrecision(18, 2);

        // Index for public guide searches
        builder.HasIndex(g => new
        {
            g.IsPublished,
            g.IsActive
        });

        // Database constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_GuideProfile_DailyRate",
                "[DailyRate] >= 0");

            t.HasCheckConstraint(
                "CK_GuideProfile_ExperienceYears",
                "[ExperienceYears] >= 0");

            t.HasCheckConstraint(
                "CK_GuideProfile_MaxGroupSize",
                "[MaxGroupSize] > 0");
        });
    }
}
