using AutoMapper;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using FluentValidation;

namespace ECommerce.Infrastructure.Identity;

public class AuthenticationServices(IValidationServices validationServices,IValidator<CreateUserDto> createUserValidator, ITokenManagment tokenManagment, IUserManagment userManagment, IRoleManagme roleManagme, IAppLogger<AuthenticationServices> logger, IMapper mapper) : IAuthenticationServices
{
    public async Task<ResponsDTO> CreateUser(CreateUserDto userDto)
    {

        return default;
    }

    public Task<LoginResponceDto> LoginUser(LoginUserDto loginUserDto)
    {
        throw new NotImplementedException();
    }

    public Task<LoginResponceDto> RetriveToken(string refreshToken)
    {
        throw new NotImplementedException();
    }
}
