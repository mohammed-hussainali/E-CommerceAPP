using System.Runtime.Intrinsics.Arm;
using ECommerce.Application.DTOs.UserDto;

namespace ECommerce.Application.Interfaces;

public interface IRoleManagment
{
    Task<string?> GetUserRole(string userEmai);
    
    Task<bool?> AddUserToRole(CreateUserDto  user,string roleName);
    
    
    
    
}
