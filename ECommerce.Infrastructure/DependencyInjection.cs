using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Repositories;
using EntityFramework.Exceptions.SqlServer;

namespace ECommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? configuration["DefaultConnection:ConnectionString"]
            ?? "";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure();
            }).UseExceptionProcessor(),
            ServiceLifetime.Scoped
        );

        services.AddScoped(typeof(IGeneralRepo<>), typeof(GeneralRepo<>));
        services.AddScoped(typeof(IAppLogger<>), typeof(LoggerServices<>));

        return services;

        
    }
}
