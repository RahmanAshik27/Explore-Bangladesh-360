using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class BudgetItemConfiguration
    : IEntityTypeConfiguration<BudgetItem>
{
    public void Configure(EntityTypeBuilder<BudgetItem> builder)
    {
        builder.HasOne(b => b.TourPlan)
            .WithMany(t => t.BudgetItems)
            .HasForeignKey(b => b.TourPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ItineraryActivity)
            .WithMany(a => a.BudgetItems)
            .HasPrincipalKey(a => new
            {
                a.Id,
                a.TourPlanId
            })
            .HasForeignKey(b => new
            {
                b.ItineraryActivityId,
                b.TourPlanId
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new
        {
            b.TourPlanId,
            b.Category
        });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_BudgetItem_Quantity",
                "[Quantity] >= 1");

            t.HasCheckConstraint(
                "CK_BudgetItem_EstimatedUnitCost",
                "[EstimatedUnitCost] >= 0");

            t.HasCheckConstraint(
                "CK_BudgetItem_ActualTotalCost",
                "[ActualTotalCost] >= 0");

            t.HasCheckConstraint(
                "CK_BudgetItem_Category",
                "[Category] IN (1, 2, 3, 4, 5, 6, 7, 8, 9)");
        });
    }
}