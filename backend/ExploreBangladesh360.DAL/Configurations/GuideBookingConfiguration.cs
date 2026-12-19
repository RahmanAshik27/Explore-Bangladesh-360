
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideBookingConfiguration
    : IEntityTypeConfiguration<GuideBooking>
{
    public void Configure(EntityTypeBuilder<GuideBooking> builder)
    {
        // One guide can receive many bookings
        builder.HasOne(b => b.GuideProfile)
            .WithMany()
            .HasForeignKey(b => b.GuideProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        // One tourist can make many bookings
        builder.HasOne(b => b.TouristUser)
            .WithMany()
            .HasForeignKey(b => b.TouristUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Required tourist reference
        builder.Property(b => b.TouristUserId)
            .IsRequired();

        // Booking price precision
        builder.Property(b => b.TotalPrice)
            .HasPrecision(18, 2);

        // Index for guide booking searches
        builder.HasIndex(b => new
        {
            b.GuideProfileId,
            b.Status,
            b.StartDate,
            b.EndDate
        });

        // Index for tourist booking history
        builder.HasIndex(b => new
        {
            b.TouristUserId,
            b.Status
        });

        // Database constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_GuideBooking_GroupSize",
                "[GroupSize] > 0");

            t.HasCheckConstraint(
                "CK_GuideBooking_TotalPrice",
                "[TotalPrice] >= 0");

            t.HasCheckConstraint(
                "CK_GuideBooking_Dates",
                "[EndDate] >= [StartDate]");

            t.HasCheckConstraint(
                "CK_GuideBooking_Status",
                "[Status] BETWEEN 1 AND 5");
        });
    }
}
