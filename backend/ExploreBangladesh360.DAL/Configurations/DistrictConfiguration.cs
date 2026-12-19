using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.HasIndex(d => new { d.DivisionId, d.Name })
            .IsUnique();

        builder.HasMany(d => d.Destinations)
            .WithOne(d => d.District)
            .HasForeignKey(d => d.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}