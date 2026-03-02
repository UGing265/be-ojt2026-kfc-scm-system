namespace Inventory.Presentation.Extensions;

using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Application.Services;
using Inventory.Infrastructure.Repositories;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IUomRepository, UomRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        // Services
        services.AddScoped<IUomService, UomService>();
        services.AddScoped<IProductService, ProductService>();

        // UnitOfWork registration will be added when its abstraction is public and available.
        return services;
    }
}