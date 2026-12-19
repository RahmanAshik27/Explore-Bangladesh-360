using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class DestinationCategoryConfiguration
    : IEntityTypeConfiguration<DestinationCategory>
{
    public void Configure(EntityTypeBuilder<DestinationCategory> builder)
    {
        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.HasMany(c => c.Destinations)
            .WithOne(d => d.Category)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}