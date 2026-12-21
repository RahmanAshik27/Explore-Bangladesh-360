using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class PackageBookingConfiguration
    : IEntityTypeConfiguration<PackageBooking>
{
    public void Configure(EntityTypeBuilder<PackageBooking> builder)
    {
        builder.ToTable("PackageBookings", table =>
        {
            table.HasCheckConstraint(
                "CK_PackageBooking_Travelers",
                "[TravelerCount] > 0");

            table.HasCheckConstraint(
                "CK_PackageBooking_Status",
                "[Status] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_PackageBooking_Price",
                "[UnitPrice] >= 0 AND [TotalAmount] >= 0");

            table.HasCheckConstraint(
                "CK_PackageBooking_Total",
                "[TotalAmount] = [UnitPrice] * [TravelerCount]");

            table.HasCheckConstraint(
                "CK_PackageBooking_Currency",
                "[Currency] = 'BDT'");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BookingReference)
            .IsRequired().HasMaxLength(40);

        builder.HasIndex(x => x.BookingReference).IsUnique();

        builder.Property(x => x.UserId)
            .IsRequired().HasMaxLength(450);

        builder.Property(x => x.ContactName)
            .IsRequired().HasMaxLength(150);

        builder.Property(x => x.ContactPhone)
            .IsRequired().HasMaxLength(30);

        builder.Property(x => x.ContactEmail)
            .IsRequired().HasMaxLength(256);

        builder.Property(x => x.SpecialRequests).HasMaxLength(1000);
        builder.Property(x => x.CancellationReason).HasMaxLength(1000);

        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.TotalAmount).HasPrecision(18, 2);

        builder.Property(x => x.Currency)
            .IsRequired().HasMaxLength(3);

        builder.HasIndex(x => new { x.UserId, x.Status });

        builder.HasIndex(x => new
        {
            x.PackageDepartureId,
            x.Status
        });

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TourPackage)
            .WithMany(x => x.PackageBookings)
            .HasForeignKey(x => x.TourPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PackageDeparture)
            .WithMany(x => x.PackageBookings)
            .HasForeignKey(x => new
            {
                x.PackageDepartureId,
                x.TourPackageId
            })
            .HasPrincipalKey(x => new
            {
                x.Id,
                x.TourPackageId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
