using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class TourPackageConfiguration
    : IEntityTypeConfiguration<TourPackage>
{
    public void Configure(EntityTypeBuilder<TourPackage> builder)
    {
        builder.ToTable("TourPackages", table =>
        {
            table.HasCheckConstraint(
                "CK_TourPackage_Duration",
                "[DurationDays] >= 1 AND [DurationNights] >= 0 AND [DurationNights] <= [DurationDays]");

            table.HasCheckConstraint(
                "CK_TourPackage_Price",
                "[PricePerPerson] >= 0");

            table.HasCheckConstraint(
                "CK_TourPackage_Discount",
                "[DiscountPrice] IS NULL OR ([DiscountPrice] >= 0 AND [DiscountPrice] <= [PricePerPerson])");

            table.HasCheckConstraint(
                "CK_TourPackage_Travelers",
                "[MinTravelers] >= 1 AND [MaxTravelers] >= [MinTravelers]");

            table.HasCheckConstraint(
                "CK_TourPackage_Type",
                "[PackageType] BETWEEN 1 AND 6");

            table.HasCheckConstraint(
                "CK_TourPackage_Publication",
                "[IsPublished] = 0 OR [IsActive] = 1");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired().HasMaxLength(200);

        builder.Property(x => x.ShortDescription).HasMaxLength(500);

        builder.Property(x => x.Description)
            .IsRequired().HasMaxLength(5000);

        builder.Property(x => x.Inclusions).HasMaxLength(2000);
        builder.Property(x => x.Exclusions).HasMaxLength(2000);
        builder.Property(x => x.CancellationPolicy).HasMaxLength(2000);
        builder.Property(x => x.TermsAndConditions).HasMaxLength(3000);

        builder.Property(x => x.PricePerPerson).HasPrecision(18, 2);
        builder.Property(x => x.DiscountPrice).HasPrecision(18, 2);

        builder.HasIndex(x => x.Title);

        builder.HasIndex(x => new
        {
            x.IsPublished,
            x.IsActive,
            x.DestinationId
        });

        builder.HasOne(x => x.TourCompany)
            .WithMany(x => x.TourPackages)
            .HasForeignKey(x => x.TourCompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Destination)
            .WithMany()
            .HasForeignKey(x => x.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StartingDistrict)
            .WithMany()
            .HasForeignKey(x => x.StartingDistrictId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
