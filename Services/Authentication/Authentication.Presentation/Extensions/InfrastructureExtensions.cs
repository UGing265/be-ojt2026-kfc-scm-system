using Authentication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Authentication.PresentationLayer.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
    {
        // Database
        services.AddDbContext<AuthenticationContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        return services;
    }
}
