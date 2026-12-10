using System.Data;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.DTOs.UserDto;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using ECommerce.Infrastructure.Entity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Identity;

public class AuthenticationServices(
    IValidationServices validationServices,
    IValidator<CreateUserDto> createUserValidator,
    IValidator<LoginUserDto> loginUserValidator,
    IUserManagment userManagement,
    ITokenManagment tokenManagement,
    AppDbContext context,
    RoleManager<IdentityRole> roleManager,
    UserManager<AppUser> userManager,
   IRoleManagment roleManagment,
    ILogger<AuthenticationServices> logger) : IAuthenticationServices
{
    public async Task<ResponsDTO> CreateUser(CreateUserDto userDto)
    {
        using var registrationScope = logger.BeginScope(new Dictionary<string, object>
        {
            ["RegistrationId"] = Guid.NewGuid()
        });
        logger.LogInformation("Account registration started");

        var validationResult = await validationServices.ValidationAsync(userDto, createUserValidator);
        if (!validationResult.Success)
        {
            logger.LogInformation("Account registration rejected by validation");
            return validationResult;
        }

        var strategy = context.Database.CreateExecutionStrategy();
        var attempt = 0;
        return await strategy.ExecuteAsync(async () =>
        {
            attempt++;
            if (attempt > 1)
            {
                logger.LogWarning("Retrying account registration. Attempt {Attempt}", attempt);
            }

          
            await using var transaction = await context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            if (!await userManagement.Create(userDto))
            {
                logger.LogWarning("Identity declined account creation");
                return new ResponsDTO(success: false, message: "Could not create the account.");
            }

            var userCount = await context.Users.CountAsync();
            var roleName = userCount > 1 ? RoleConstants.UserRole : RoleConstants.AdminRole;

            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                {
                    logger.LogError("Could not initialize account role {Role}. Identity codes: {ErrorCodes}",
                        roleName, string.Join(", ", roleResult.Errors.Select(error => error.Code)));
                    return new ResponsDTO(success: false, message: "Could not initialize the registration role.");
                }
            }

            if (await roleManagment.AddUserToRole(userDto, roleName) != true)
            {
                logger.LogError("Could not assign account role {Role}", roleName);
                return new ResponsDTO(success: false, message: "Could not assign the account role.");
            }

            await transaction.CommitAsync();
            logger.LogInformation(message: "Account registration completed with role {Role}", roleName);
            return new ResponsDTO(success: true, message: "Account created successfully.");
        });
    }

    public async Task<LoginResponceDto> LoginUser(LoginUserDto loginUserDto)
    {
        var validationResult = await validationServices.ValidationAsync(loginUserDto, loginUserValidator);
        if (!validationResult.Success)
        {
            logger.LogInformation("Login rejected by validation");
            return new LoginResponceDto(message: validationResult.Message);
        }

        var strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
           
            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (!await userManagement.Login(loginUserDto))
            {
                logger.LogInformation("Login rejected because credentials were invalid");
                return new LoginResponceDto(message: "Invalid user credentials.");
            }

            var user = await userManagement.GetByEmail(loginUserDto.Email);
            var claims = await userManagement.GetUserClaims(user.Data!.ID);
            if (claims.Count == 0)
            {
                return new LoginResponceDto(message: "Invalid user credentials.");
            }

            var jwtToken = tokenManagement.GenerateToken(claims);
            var refreshToken = tokenManagement.GetRefreshToken();
            if (await tokenManagement.AddRefreshToken(user.Data.ID, refreshToken) <= 0)
            {
                logger.LogError("Could not save the login refresh token");
                return new LoginResponceDto(message: "Could not complete login.");
            }

            await transaction.CommitAsync();
            logger.LogInformation("Login completed");
            return new LoginResponceDto(success: true, token: jwtToken, refreshToken: refreshToken);
        });
    }

    public async Task<LoginResponceDto> RetriveToken(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return new LoginResponceDto(message: "Invalid token.");
        }

        var userId = await tokenManagement.GetUserIdByRefreshToken(refreshToken);
        if (string.IsNullOrEmpty(userId))
        {
            return new LoginResponceDto(message: "Invalid token.");
        }

        var claims = await userManagement.GetUserClaims(userId);
        if (claims.Count == 0)
        {
            return new LoginResponceDto(message: "Invalid token.");
        }

        var newJwtToken = tokenManagement.GenerateToken(claims);
        var newRefreshToken = tokenManagement.GetRefreshToken();
        if (await tokenManagement.UpdateRefreshToken(userId, refreshToken, newRefreshToken) == 0)
        {
            return new LoginResponceDto(message: "Invalid token.");
        }

        logger.LogInformation("Token refresh completed");
        return new LoginResponceDto(success: true, token: newJwtToken, refreshToken: newRefreshToken);
    }

    public async Task Logout(string refreshToken)
    {
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await tokenManagement.RevokeRefreshToken(refreshToken);
        }
    }

    public async Task<ResponsDTO> ChangePassword(string userId, ChangePasswordDto request)
    {
        var strategy = context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            

            await using var transaction = await context.Database.BeginTransactionAsync();
            var user = await userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new ResponsDTO(false, "Could not change the password.");
            }

            var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return new ResponsDTO(false, string.Join(", ", result.Errors.Select(error => error.Description)));
            }

            await tokenManagement.RevokeUserRefreshTokens(user.Id);
            await transaction.CommitAsync();
            logger.LogInformation("Password changed and refresh sessions revoked");
            return new ResponsDTO(true, "Password changed successfully.");
        });
    }
}
