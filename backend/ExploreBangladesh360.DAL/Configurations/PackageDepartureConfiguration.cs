using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class PackageDepartureConfiguration
    : IEntityTypeConfiguration<PackageDeparture>
{
    public void Configure(EntityTypeBuilder<PackageDeparture> builder)
    {
        builder.ToTable("PackageDepartures", table =>
        {
            table.HasCheckConstraint(
                "CK_PackageDeparture_Dates",
                "[EndDate] >= [StartDate]");

            table.HasCheckConstraint(
                "CK_PackageDeparture_Seats",
                "[TotalSeats] > 0");

            table.HasCheckConstraint(
                "CK_PackageDeparture_Price",
                "[PriceOverride] IS NULL OR [PriceOverride] >= 0");

            table.HasCheckConstraint(
                "CK_PackageDeparture_Status",
                "[Status] BETWEEN 1 AND 4");

            table.HasCheckConstraint(
                "CK_PackageDeparture_Deadline",
                "[BookingDeadline] IS NULL OR [BookingDeadline] < CAST([StartDate] AS datetime2)");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.Id,
            x.TourPackageId
        });

        builder.Property(x => x.PriceOverride).HasPrecision(18, 2);

        builder.HasIndex(x => new
        {
            x.TourPackageId,
            x.StartDate,
            x.Status
        });

        builder.HasOne(x => x.TourPackage)
            .WithMany(x => x.PackageDepartures)
            .HasForeignKey(x => x.TourPackageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
