using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class PackageMediaConfiguration
    : IEntityTypeConfiguration<PackageMedia>
{
    public void Configure(EntityTypeBuilder<PackageMedia> builder)
    {
        builder.ToTable("PackageMedia", table =>
        {
            table.HasCheckConstraint(
                "CK_PackageMedia_Type",
                "[MediaType] BETWEEN 1 AND 3");

            table.HasCheckConstraint(
                "CK_PackageMedia_Cover",
                "[IsCover] = 0 OR [MediaType] = 1");

            table.HasCheckConstraint(
                "CK_PackageMedia_Order",
                "[SortOrder] >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MediaUrl)
            .IsRequired().HasMaxLength(1000);

        builder.Property(x => x.Caption).HasMaxLength(500);
        builder.Property(x => x.AltText).HasMaxLength(250);
        builder.Property(x => x.Attribution).HasMaxLength(500);
        builder.Property(x => x.License).HasMaxLength(200);

        builder.HasIndex(x => x.TourPackageId)
            .IsUnique()
            .HasFilter("[IsCover] = 1");

        builder.HasIndex(x => new
        {
            x.TourPackageId,
            x.SortOrder
        });

        builder.HasOne(x => x.TourPackage)
            .WithMany(x => x.PackageMedia)
            .HasForeignKey(x => x.TourPackageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
