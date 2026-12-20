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

    public DbSet<Division> Divisions { get; set; }

    public DbSet<District> Districts { get; set; }

    public DbSet<DestinationCategory> DestinationCategories { get; set; }

    public DbSet<Destination> Destinations { get; set; }

    public DbSet<DestinationMedia> DestinationMedia { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }

    public DbSet<TourPlan> TourPlans => Set<TourPlan>();

    public DbSet<ItineraryActivity> ItineraryActivities
        => Set<ItineraryActivity>();

    public DbSet<TransportRoute> TransportRoutes
        => Set<TransportRoute>();

    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();
}