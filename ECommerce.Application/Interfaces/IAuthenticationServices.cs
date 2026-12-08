using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.DTOs.UserDto;

namespace ECommerce.Application.Interfaces;

public interface IAuthenticationServices
{
    Task<ResponsDTO> CreateUser(CreateUserDto userDto);

    Task<LoginResponceDto> LoginUser(LoginUserDto loginUserDto);

    Task<LoginResponceDto> RetriveToken(string refreshToken);
}
