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

    // Destination Discovery - Ashik

    public DbSet<Division> Divisions { get; set; }

    public DbSet<District> Districts { get; set; }

    public DbSet<DestinationCategory> DestinationCategories { get; set; }

    public DbSet<Destination> Destinations { get; set; }

    public DbSet<DestinationMedia> DestinationMedia { get; set; }


    // Tour Guide Marketplace - Adib

    public DbSet<GuideProfile> GuideProfiles { get; set; }

    public DbSet<GuideApplication> GuideApplications { get; set; }

    public DbSet<GuideBooking> GuideBookings { get; set; }

    public DbSet<GuideServiceArea> GuideServiceAreas { get; set; }

    public DbSet<GuideLanguage> GuideLanguages { get; set; }

    public DbSet<GuideAvailability> GuideAvailabilities { get; set; }


    // Smart Tour Planner - Mostafiz

    public DbSet<TourPlan> TourPlans => Set<TourPlan>();

    public DbSet<ItineraryActivity> ItineraryActivities
        => Set<ItineraryActivity>();

    public DbSet<TransportRoute> TransportRoutes
        => Set<TransportRoute>();

    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }

    // Tour Company Marketplace - Sohid

    public DbSet<TourCompany> TourCompanies => Set<TourCompany>();

    public DbSet<TourPackage> TourPackages => Set<TourPackage>();

    public DbSet<PackageBooking> PackageBookings => Set<PackageBooking>();

    public DbSet<PackageDeparture> PackageDepartures => Set<PackageDeparture>();

    public DbSet<PackageItinerary> PackageItineraries => Set<PackageItinerary>();

    public DbSet<PackageMedia> PackageMedia => Set<PackageMedia>();

}
