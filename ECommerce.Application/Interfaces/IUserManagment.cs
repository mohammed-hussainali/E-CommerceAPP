using System.Security.Claims;
using ECommerce.Application.DTOs.UserDto;

namespace ECommerce.Application.Interfaces;

public interface IUserManagment
{
    Task<bool> Create(CreateUserDto userDto);

    Task<bool> Login(LoginUserDto loginUser1);

    Task<UserResponceDto> GetByEmail(string email);

    Task<UserResponceDto> GetByID(string id);

    Task<IEnumerable<UserResponceDto>> GetAll();

    Task<int> RemoveUser(string Id);

    Task<List<Claim>> GetUserClaims(string Id);



}
