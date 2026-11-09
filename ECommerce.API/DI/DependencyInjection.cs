using ECommerce.API.Middleware;
using ECommerce.Application;
using ECommerce.Infrastructure;


namespace ECommerce.API.DI
{
    public static class DependencyInjection
    {
        
        public static IServiceCollection AddApiServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddControllers();

            services.AddProblemDetails(options => {

                options.CustomizeProblemDetails = (context) =>
                {
                    context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                    context.ProblemDetails.Extensions.Add("requestID", context.HttpContext.TraceIdentifier);
                };

            });
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddInfrastructureServices(configuration);
            services.AddApplicationServices();

           services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            return services;
        }
    }
}
