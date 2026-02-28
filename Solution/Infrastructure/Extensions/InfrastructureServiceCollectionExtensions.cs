using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Multitenancy;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<ITenantProvider, HttpTenantProvider>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var provider = Environment.GetEnvironmentVariable("DB_PROVIDER")
                ?? configuration["DatabaseProvider"]
                ?? "Sqlite";

            if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                var sqlServerConnection = Environment.GetEnvironmentVariable("ConnectionStrings_DefaultConnection")
                    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                    ?? configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("SQL Server connection string is missing.");

                options.UseSqlServer(sqlServerConnection);
                return;
            }

            var sqliteConnection = configuration.GetConnectionString("SqliteConnection")
                ?? "Data Source=act06.db";

            options.UseSqlite(sqliteConnection);
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IPasswordResetRequestRepository, PasswordResetRequestRepository>();
        services.AddScoped<ITokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
