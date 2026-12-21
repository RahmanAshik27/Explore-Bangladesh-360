
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideServiceAreaConfiguration
    : IEntityTypeConfiguration<GuideServiceArea>
{
    public void Configure(EntityTypeBuilder<GuideServiceArea> builder)
    {
        // One guide can provide services in multiple districts
        builder.HasOne(sa => sa.GuideProfile)
            .WithMany()
            .HasForeignKey(sa => sa.GuideProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // One district can have multiple guides
        builder.HasOne(sa => sa.District)
            .WithMany()
            .HasForeignKey(sa => sa.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent duplicate guide-district combinations
        builder.HasIndex(sa => new
        {
            sa.GuideProfileId,
            sa.DistrictId
        }).IsUnique();
    }
}
