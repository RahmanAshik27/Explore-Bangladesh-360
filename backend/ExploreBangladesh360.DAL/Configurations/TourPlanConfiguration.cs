using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class TourPlanConfiguration
    : IEntityTypeConfiguration<TourPlan>
{
    public void Configure(EntityTypeBuilder<TourPlan> builder)
    {
        builder.HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Destination)
            .WithMany()
            .HasForeignKey(t => t.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.StartingDistrict)
            .WithMany()
            .HasForeignKey(t => t.StartingDistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new
        {
            t.UserId,
            t.Status
        });

        builder.HasIndex(t => new
        {
            t.DestinationId,
            t.StartDate
        });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_TourPlan_Dates",
                "[EndDate] >= [StartDate]");

            t.HasCheckConstraint(
                "CK_TourPlan_TravelerCount",
                "[TravelerCount] > 0");

            t.HasCheckConstraint(
                "CK_TourPlan_BudgetLimit",
                "[BudgetLimit] >= 0");

            t.HasCheckConstraint(
                "CK_TourPlan_TravelStyle",
                "[TravelStyle] IN (1, 2, 3)");

            t.HasCheckConstraint(
                "CK_TourPlan_Status",
                "[Status] IN (1, 2, 3, 4)");

            t.HasCheckConstraint(
                "CK_TourPlan_PreferredTransport",
                "[PreferredTransport] IN (1, 2, 3, 4, 5, 6, 7, 8)");
        });
    }
}