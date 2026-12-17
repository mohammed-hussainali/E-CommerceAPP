using Microsoft.Extensions.DependencyInjection;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using ECommerce.Application.Mappings;
using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Validation;
using FluentValidation;
using ECommerce.Application.Interfaces.Mapper;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Application.DTOs.EmployeeDtos;

namespace ECommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, typeof(MappingConfig).Assembly);
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IEmployeeMapper, EmployeeMapper>();
        services.AddScoped<IEmployeeServices, EmployeeServices>();
        services.AddScoped<IPaymentMethode, PaymentMethodeServic>();

        services.AddScoped<IValidator<CreateUserDto>, CreateUserValidator>();
        services.AddScoped<IValidator<LoginUserDto>, LoginUserValidator>();
        
        
        return services;
    }
}
