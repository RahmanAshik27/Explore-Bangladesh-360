using ExploreBangladesh360.DAL.EF;
using ExploreBangladesh360.DAL.Interfaces;
using ExploreBangladesh360.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExploreBangladesh360.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDAL(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        return services;
    }
}