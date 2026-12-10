using System.Security.Claims;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.DTOs.UserDto;

namespace ECommerce.Application.Interfaces;

public interface IUserManagment
{
    Task<bool> Create(CreateUserDto userDto);

    Task<bool> Login(LoginUserDto loginUser1);

    Task<ResponsDTO<UserResponceDto?>> GetByEmail(string email);

    Task<ResponsDTO<UserResponceDto?>> GetByID(string id);

    Task<IEnumerable<UserResponceDto>> GetAll();

    Task<int> RemoveUser(string Id);

    Task<List<Claim>> GetUserClaims(string Id);



}
