using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Repositories;
using EntityFramework.Exceptions.SqlServer;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Infrastructure.Identity;

namespace ECommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDatabasseServices(configuration)
            .AddManagmentServices()
            .AddValidationServices();

        services.AddIdentityCore<AppUser>(options => AddIdentityOptions(options))
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.Configure<JWTOptions>(configuration.GetSection("JwtSettings"));
        return services;


    }

    public static IServiceCollection AddDatabasseServices(this IServiceCollection services, IConfiguration configuration)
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

        return services;
    }
    public static IServiceCollection AddManagmentServices(this IServiceCollection services)
    {
        services.AddScoped<IUserMapper, UserMapper>();
        services.AddScoped<IUserManagment, UserManagment>();
        services.AddScoped<IAuthenticationServices, AuthenticationServices>();
        services.AddScoped<ITokenManagment, TokenManagment>();
        services.AddScoped<IRoleManagment, RoleManagme>();
        services.AddScoped<IUserMapper, UserMapper>();
        services.AddScoped(typeof(IGeneralRepo<>), typeof(GeneralRepo<>));
        services.AddScoped(typeof(IIntKeyRepository<>), typeof(IntKeyRepository<>));
        services.AddScoped<IEmployeeRegistration, EmployeeRegistration>();
        services.AddScoped(typeof(IAppLogger<>), typeof(LoggerServices<>));
        return services;
    }
    public static IServiceCollection AddValidationServices(this IServiceCollection services)
    {
        services.AddScoped<IValidationServices, ValidationServices>();

        return services;
    }
    public static IdentityOptions AddIdentityOptions(this IdentityOptions options)
    {
        options.SignIn.RequireConfirmedPhoneNumber = true;
        options.SignIn.RequireConfirmedEmail = true;
        options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;

        return options;
    }
}


