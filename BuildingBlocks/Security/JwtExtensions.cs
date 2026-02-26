using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Security
{
    public static class JwtExtensions
    {
        public static IServiceCollection AddJwtAuthenticationFromEnv(this IServiceCollection services, IConfiguration configuration)
        {
            var authority = configuration["Jwt:Authority"] ?? configuration["Jwt__Authority"];
            var audience = configuration["Jwt:Audience"] ?? configuration["Jwt__Audience"];
            var requireHttps = bool.TryParse(configuration["Jwt:RequireHttpsMetadata"] ?? configuration["Jwt__RequireHttpsMetadata"], out var https) && https;

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = authority;
                    options.Audience = audience;
                    options.RequireHttpsMetadata = requireHttps;
                    options.SaveToken = true;
                });

            services.AddAuthorization();
            return services;
        }
    }
}
