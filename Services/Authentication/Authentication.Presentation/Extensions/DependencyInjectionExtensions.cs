using Authentication.Infrastructure.Data;
using System.Infrastructure.Repositories;

namespace PresentationLayer.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Repositories

        // Services

        // IUnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
