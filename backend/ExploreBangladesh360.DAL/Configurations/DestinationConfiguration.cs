using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class DestinationConfiguration
    : IEntityTypeConfiguration<Destination>
{
    public void Configure(EntityTypeBuilder<Destination> builder)
    {
        builder.HasIndex(d => d.Name);

        builder.HasIndex(d => new
        {
            d.DistrictId,
            d.CategoryId,
            d.IsPublished
        });

        builder.HasIndex(d => new
        {
            d.IsPublished,
            d.IsFeatured
        });

        builder.HasMany(d => d.Media)
            .WithOne(m => m.Destination)
            .HasForeignKey(m => m.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_Destination_Latitude",
                "[Latitude] BETWEEN -90 AND 90");

            t.HasCheckConstraint(
                "CK_Destination_Longitude",
                "[Longitude] BETWEEN -180 AND 180");

            t.HasCheckConstraint(
                "CK_Destination_EntryFee",
                "[EstimatedEntryFee] >= 0");

            t.HasCheckConstraint(
                "CK_Destination_VisitMinutes",
                "[RecommendedVisitMinutes] > 0");
        });
    }
}