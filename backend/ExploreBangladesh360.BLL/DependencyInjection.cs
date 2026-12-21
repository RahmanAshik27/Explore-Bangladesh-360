
using ExploreBangladesh360.BLL.Interfaces;
using ExploreBangladesh360.BLL.Mapper;
using ExploreBangladesh360.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ExploreBangladesh360.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBLL(
        this IServiceCollection services)
    {
        // Authentication
        services.AddScoped<IAuthService, AuthService>();

        // Destination Management - Ashik
        services.AddScoped<IDivisionService, DivisionService>();
        services.AddScoped<IDistrictService, DistrictService>();
        services.AddScoped<
            IDestinationCategoryService,
            DestinationCategoryService>();
        services.AddScoped<IDestinationService, DestinationService>();
        services.AddScoped<IDestinationMediaService, DestinationMediaService>();

        // Guide Marketplace - Adib
        services.AddScoped<
            IGuideApplicationService,
            GuideApplicationService>();

        services.AddScoped<
            IGuideProfileService,
            GuideProfileService>();

        services.AddScoped<
            IGuideBookingService,
            GuideBookingService>();

        services.AddScoped<
            IGuideAvailabilityService,
            GuideAvailabilityService>();

        // AutoMapper - covers both modules
        services.AddAutoMapper(
            cfg => { },
            typeof(MappingProfile).Assembly);

        // Tour Planner Services
        services.AddScoped<ITourPlanService, TourPlanService>();
        services.AddScoped<IItineraryService, ItineraryService>();
        services.AddScoped<ITransportRouteService, TransportRouteService>();
        services.AddScoped<IBudgetService, BudgetService>();

        
        // Tour Company Marketplace - Sohid
        services.AddScoped<ITourCompanyService, TourCompanyService>();
        services.AddScoped<ITourPackageService, TourPackageService>();
        services.AddScoped<IPackageItineraryService, PackageItineraryService>();
        services.AddScoped<IPackageMediaService, PackageMediaService>();
        services.AddScoped<IPackageDepartureService, PackageDepartureService>();
        services.AddScoped<IPackageBookingService, PackageBookingService>();

        services.AddScoped<
            ExploreBangladesh360.DAL.Interfaces.IPackageBookingRepository,
            ExploreBangladesh360.DAL.Repositories.PackageBookingRepository>();

        return services;
    }
}

