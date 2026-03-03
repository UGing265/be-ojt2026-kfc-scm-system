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
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        // Services
        services.AddScoped<IUomService, UomService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();

        // UnitOfWork registration will be added when its abstraction is public and available.
        return services;
    }
}