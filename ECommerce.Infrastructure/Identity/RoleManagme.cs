using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity;

public class RoleManagme(UserManager<AppUser> userManager) : IRoleManagment
{
    public async Task<bool?> AddUserToRole(CreateUserDto userDto, string roleName)
    {
        var user = await userManager.FindByEmailAsync(userDto.Email);
        if (user is null)
        {
            return false;
        }

        return (await userManager.AddToRoleAsync(user, roleName)).Succeeded;
    }

    public async Task<string?> GetUserRole(string userEmail)
    {
        var user = await userManager.FindByEmailAsync(userEmail);

        return (await userManager.GetRolesAsync(user!)).FirstOrDefault();
    }
}
