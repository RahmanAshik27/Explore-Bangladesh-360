using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class TransportRouteConfiguration
    : IEntityTypeConfiguration<TransportRoute>
{
    public void Configure(EntityTypeBuilder<TransportRoute> builder)
    {
        builder.HasOne(r => r.FromDistrict)
            .WithMany()
            .HasForeignKey(r => r.FromDistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ToDistrict)
            .WithMany()
            .HasForeignKey(r => r.ToDistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Destination)
            .WithMany()
            .HasForeignKey(r => r.DestinationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new
        {
            r.FromDistrictId,
            r.ToDistrictId,
            r.TransportType,
            r.IsActive
        });

        builder.HasIndex(r => new
        {
            r.DestinationId,
            r.IsActive
        });

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_TransportRoute_Distance",
                "[DistanceKm] > 0");

            t.HasCheckConstraint(
                "CK_TransportRoute_Duration",
                "[EstimatedDurationMinutes] > 0");

            t.HasCheckConstraint(
                "CK_TransportRoute_MinFare",
                "[MinFare] >= 0");

            t.HasCheckConstraint(
                "CK_TransportRoute_MaxFare",
                "[MaxFare] >= 0");

            t.HasCheckConstraint(
                "CK_TransportRoute_FareRange",
                "[MaxFare] >= [MinFare]");

            t.HasCheckConstraint(
                "CK_TransportRoute_TransportType",
                "[TransportType] IN (1, 2, 3, 4, 5, 6, 7, 8)");

            t.HasCheckConstraint(
                "CK_TransportRoute_FareBasis",
                "[FareBasis] IN (1, 2)");
        });
    }
}