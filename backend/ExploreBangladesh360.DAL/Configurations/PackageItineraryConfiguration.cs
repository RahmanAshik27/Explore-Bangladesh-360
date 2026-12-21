using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class PackageItineraryConfiguration
    : IEntityTypeConfiguration<PackageItinerary>
{
    public void Configure(EntityTypeBuilder<PackageItinerary> builder)
    {
        builder.ToTable("PackageItineraries", table =>
        {
            table.HasCheckConstraint(
                "CK_PackageItinerary_Day",
                "[DayNumber] >= 1");

            table.HasCheckConstraint(
                "CK_PackageItinerary_Order",
                "[SortOrder] >= 0");

            table.HasCheckConstraint(
                "CK_PackageItinerary_Time",
                "[StartTime] IS NULL OR [EndTime] IS NULL OR [EndTime] >= [StartTime]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired().HasMaxLength(200);

        builder.Property(x => x.Description).HasMaxLength(2000);

        builder.HasIndex(x => new
        {
            x.TourPackageId,
            x.DayNumber,
            x.SortOrder
        });

        builder.HasOne(x => x.TourPackage)
            .WithMany(x => x.PackageItineraries)
            .HasForeignKey(x => x.TourPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Destination)
            .WithMany()
            .HasForeignKey(x => x.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
