using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class DestinationMediaConfiguration
    : IEntityTypeConfiguration<DestinationMedia>
{
    public void Configure(EntityTypeBuilder<DestinationMedia> builder)
    {
        builder.HasIndex(m => m.DestinationId)
            .IsUnique()
            .HasFilter("[IsCover] = 1");

        builder.HasIndex(m => new
        {
            m.DestinationId,
            m.SortOrder
        });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_DestinationMedia_SortOrder",
                "[SortOrder] >= 0");

            t.HasCheckConstraint(
                "CK_DestinationMedia_MediaType",
                "[MediaType] IN (1, 2, 3)");

            t.HasCheckConstraint(
                "CK_DestinationMedia_CoverImage",
                "[IsCover] = 0 OR [MediaType] = 1");
        });
    }
}