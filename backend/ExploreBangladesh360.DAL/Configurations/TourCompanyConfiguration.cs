using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class TourCompanyConfiguration
    : IEntityTypeConfiguration<TourCompany>
{
    public void Configure(EntityTypeBuilder<TourCompany> builder)
    {
        builder.ToTable("TourCompanies", table =>
        {
            table.HasCheckConstraint(
                "CK_TourCompany_VerificationStatus",
                "[VerificationStatus] BETWEEN 1 AND 4");

            table.HasCheckConstraint(
                "CK_TourCompany_ActiveVerification",
                "[IsActive] = 0 OR [VerificationStatus] = 2");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OwnerUserId)
            .IsRequired().HasMaxLength(450);

        builder.Property(x => x.CompanyName)
            .IsRequired().HasMaxLength(150);

        builder.Property(x => x.Description)
            .IsRequired().HasMaxLength(2000);

        builder.Property(x => x.RegistrationNumber).HasMaxLength(100);
        builder.Property(x => x.TradeLicenseNumber).HasMaxLength(100);

        builder.Property(x => x.Email)
            .IsRequired().HasMaxLength(256);

        builder.Property(x => x.Phone)
            .IsRequired().HasMaxLength(30);

        builder.Property(x => x.Address)
            .IsRequired().HasMaxLength(500);

        builder.Property(x => x.WebsiteUrl).HasMaxLength(1000);
        builder.Property(x => x.FacebookUrl).HasMaxLength(1000);
        builder.Property(x => x.LogoUrl).HasMaxLength(1000);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(1000);
        builder.Property(x => x.RejectionReason).HasMaxLength(1000);
        builder.Property(x => x.VerifiedByUserId).HasMaxLength(450);

        builder.HasIndex(x => x.OwnerUserId);
        builder.HasIndex(x => x.CompanyName);

        builder.HasIndex(x => new
        {
            x.VerificationStatus,
            x.IsActive,
            x.DistrictId
        });

        builder.HasOne(x => x.OwnerUser)
            .WithMany()
            .HasForeignKey(x => x.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.VerifiedByUser)
            .WithMany()
            .HasForeignKey(x => x.VerifiedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.District)
            .WithMany()
            .HasForeignKey(x => x.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
