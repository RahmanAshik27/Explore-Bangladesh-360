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
        services.AddScoped<IAuthService, AuthService>();

        services.AddAutoMapper(
            cfg => { },
            typeof(MappingProfile).Assembly);

        return services;
    }
}