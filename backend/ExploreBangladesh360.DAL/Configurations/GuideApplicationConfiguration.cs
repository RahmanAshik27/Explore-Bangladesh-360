
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideApplicationConfiguration
    : IEntityTypeConfiguration<GuideApplication>
{
    public void Configure(EntityTypeBuilder<GuideApplication> builder)
    {
        // One-to-Many: ApplicationUser -> GuideApplication
        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Required applicant
        builder.Property(a => a.UserId)
            .IsRequired();

        // Find applications belonging to a user
        builder.HasIndex(a => a.UserId);

        // Find applications by verification status
        builder.HasIndex(a => a.Status);

        // Database constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_GuideApplication_ExperienceYears",
                "[ExperienceYears] >= 0");

            t.HasCheckConstraint(
                "CK_GuideApplication_Status",
                "[Status] BETWEEN 1 AND 4");
        });
    }
}
