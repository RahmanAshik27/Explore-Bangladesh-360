using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class DivisionConfiguration : IEntityTypeConfiguration<Division>
{
    public void Configure(EntityTypeBuilder<Division> builder)
    {
        builder.HasIndex(d => d.Name)
            .IsUnique();

        builder.HasMany(d => d.Districts)
            .WithOne(d => d.Division)
            .HasForeignKey(d => d.DivisionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}