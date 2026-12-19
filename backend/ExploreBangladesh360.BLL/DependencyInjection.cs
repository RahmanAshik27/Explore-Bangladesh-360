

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
        // Existing authentication service
        services.AddScoped<IAuthService, AuthService>();

        // Adib - Guide Application Service
        services.AddScoped<
            IGuideApplicationService,
            GuideApplicationService>();

        // Adib - Guide Profile Service
        services.AddScoped<
            IGuideProfileService,
            GuideProfileService>();

        // Adib - Guide Booking Service
        services.AddScoped<
            IGuideBookingService,
            GuideBookingService>();

        // Adib - Guide Availability Service
        services.AddScoped<
            IGuideAvailabilityService,
            GuideAvailabilityService>();

        // Existing AutoMapper registration
        services.AddAutoMapper(
            cfg => { },
            typeof(MappingProfile).Assembly);

        return services;
    }
}
