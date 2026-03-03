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
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Services
        services.AddScoped<IUomService, UomService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICategoryService, CategoryService>();
        // UnitOfWork 
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        return services;
    }
}