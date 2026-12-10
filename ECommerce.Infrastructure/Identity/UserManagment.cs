using System.Security.Claims;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity;

public class UserManagment(
    IRoleManagment role,
    UserManager<AppUser> userManager,
    AppDbContext context,
    IUserMapper mapper) : IUserManagment
{
    public async Task<bool> Create(CreateUserDto userDto)
    {
        if (await userManager.FindByEmailAsync(userDto.Email) is not null)
        {
            return false;
        }

        var user = new AppUser
        {
            FullName = userDto.FullName,
            Email = userDto.Email,
            UserName = userDto.Email
        };

        var result = await userManager.CreateAsync(user, userDto.PassWord);
        return result.Succeeded;
    }

    public async Task<IEnumerable<UserResponceDto>> GetAll()
    {
        IEnumerable<AppUser> All = userManager.Users;

        if (All is null || !All.Any())
            return Enumerable.Empty<UserResponceDto>();

        return mapper.FromModels(All);
    }

    public async Task<ResponsDTO< UserResponceDto>> GetByEmail(string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return new (false,$"User by {email} Not Found",null);

        return new (true,data:mapper.FromModel(user));
    }

    public async Task<ResponsDTO<UserResponceDto?>> GetByID(string id)
    {
         var user = await userManager.FindByIdAsync(id);
       if (user is null)
            return new (false,$"User by {id} Not Found",null);

        return new (true,data:mapper.FromModel(user));
    }

    public async Task<List<Claim>> GetUserClaims(string Id)
    {
        var user = await userManager.FindByIdAsync(Id);
        if (user?.Email is not { Length: > 0 } email)
        {
            return [];
        }

        var roleName = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        if (string.IsNullOrEmpty(roleName))
        {
            return [];
        }

        return
        [
            new Claim("fullName", user.FullName ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, roleName)
        ];
    }

    public async Task<bool> Login(LoginUserDto loginUser)
    {
        var user = await userManager.FindByEmailAsync(loginUser.Email);

        if (user is null)
            return false;

        string roleName = await role.GetUserRole(user.Email!);
        if (string.IsNullOrEmpty(roleName))
            return false;

        return await userManager.CheckPasswordAsync(user, loginUser.PassWord);

    }

    public async Task<int> RemoveUser(string Id)
    {
        var user = await context.Users.FindAsync(Id);

        if (user is null)
            throw new Exception("User Not Found");

        context.Users.Remove(user);

        return await context.SaveChangesAsync();

    }




}
