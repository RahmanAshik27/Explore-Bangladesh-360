using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class ItineraryActivityConfiguration
    : IEntityTypeConfiguration<ItineraryActivity>
{
    public void Configure(EntityTypeBuilder<ItineraryActivity> builder)
    {
        builder.HasOne(a => a.TourPlan)
            .WithMany(t => t.ItineraryActivities)
            .HasForeignKey(a => a.TourPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Destination)
            .WithMany()
            .HasForeignKey(a => a.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.TransportRoute)
            .WithMany(t => t.ItineraryActivities)
            .HasForeignKey(a => a.TransportRouteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new
        {
            a.TourPlanId,
            a.DayNumber,
            a.SortOrder
        });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_ItineraryActivity_DayNumber",
                "[DayNumber] >= 1");

            t.HasCheckConstraint(
                "CK_ItineraryActivity_SortOrder",
                "[SortOrder] >= 0");

            t.HasCheckConstraint(
                "CK_ItineraryActivity_Time",
                "[EndTime] >= [StartTime]");

            t.HasCheckConstraint(
                "CK_ItineraryActivity_ActivityType",
                "[ActivityType] IN (1, 2, 3, 4, 5, 6, 7, 8)");
        });
    }
}