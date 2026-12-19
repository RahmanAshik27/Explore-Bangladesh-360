
using ExploreBangladesh360.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExploreBangladesh360.DAL.Configurations;

public class GuideLanguageConfiguration
    : IEntityTypeConfiguration<GuideLanguage>
{
    public void Configure(EntityTypeBuilder<GuideLanguage> builder)
    {
        // One guide can speak multiple languages
        builder.HasOne(gl => gl.GuideProfile)
            .WithMany()
            .HasForeignKey(gl => gl.GuideProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // Language name is required
        builder.Property(gl => gl.LanguageName)
            .IsRequired()
            .HasMaxLength(100);

        // Prevent duplicate languages for the same guide
        builder.HasIndex(gl => new
        {
            gl.GuideProfileId,
            gl.LanguageName
        }).IsUnique();
    }
}
