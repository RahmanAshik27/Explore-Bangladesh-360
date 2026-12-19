
using ExploreBangladesh360.DAL.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExploreBangladesh360.DAL.EF;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Existing models - Ashik's foundation
    public DbSet<Division> Divisions { get; set; }

    public DbSet<District> Districts { get; set; }

    public DbSet<DestinationCategory> DestinationCategories { get; set; }

    public DbSet<Destination> Destinations { get; set; }

    public DbSet<DestinationMedia> DestinationMedia { get; set; }


    // Tour Guide Marketplace - Adib's module

    public DbSet<GuideProfile> GuideProfiles { get; set; }

    public DbSet<GuideApplication> GuideApplications { get; set; }

    public DbSet<GuideBooking> GuideBookings { get; set; }

    public DbSet<GuideServiceArea> GuideServiceAreas { get; set; }

    public DbSet<GuideLanguage> GuideLanguages { get; set; }

    public DbSet<GuideAvailability> GuideAvailabilities { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
