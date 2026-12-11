using System.Data;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Identity;

public class EmployeeRegistration(
    AppDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IIntKeyRepository<Employee> employeeRepository,
    ILogger<EmployeeRegistration> logger) : IEmployeeRegistration
{
    public async Task<ResponsDTO> RegisterAsync(Employee employee, string password)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        // Keep the same account ID across retries so a committed transaction can be recognized.
        var userId = Guid.NewGuid().ToString();
        using var registrationScope = logger.BeginScope(new Dictionary<string, object>
        {
            ["RegistrationId"] = userId
        });
        logger.LogInformation("Employee registration started");

        var strategy = context.Database.CreateExecutionStrategy();
        var attempts = 0;

        return await strategy.ExecuteAsync(async () =>
        {
            if (++attempts > 1)
                logger.LogWarning("Retrying employee registration. Attempt {Attempt}", attempts);

            await using var transaction =
                await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var committed = false;

            try
            {
                if (!await context.Employees.AnyAsync(entry => entry.UserId == userId))
                {
                    if (!await roleManager.RoleExistsAsync(RoleConstants.EmployeeRole))
                    {
                        var roleResult = await roleManager.CreateAsync(new IdentityRole(RoleConstants.EmployeeRole));
                        if (!roleResult.Succeeded)
                        {
                            logger.LogError("Failed to create the employee role. Identity codes: {ErrorCodes}",
                                string.Join(", ", roleResult.Errors.Select(error => error.Code)));
                            return IdentityFailure(roleResult);
                        }
                    }

                    var user = new AppUser
                    {
                        Id = userId,
                        UserName = employee.WorkEmail,
                        Email = employee.WorkEmail,
                        FullName = employee.FullName,
                        PhoneNumber = employee.PhoneNumber
                    };

                    var accountResult = await userManager.CreateAsync(user, password);
                    if (!accountResult.Succeeded)
                    {
                        logger.LogWarning("Employee account creation rejected. Identity codes: {ErrorCodes}",
                            string.Join(", ", accountResult.Errors.Select(error => error.Code)));
                        return IdentityFailure(accountResult);
                    }

                    var assignmentResult = await userManager.AddToRoleAsync(user, RoleConstants.EmployeeRole);
                    if (!assignmentResult.Succeeded)
                    {
                        logger.LogError("Failed to assign the employee role. Identity codes: {ErrorCodes}",
                            string.Join(", ", assignmentResult.Errors.Select(error => error.Code)));
                        return IdentityFailure(assignmentResult);
                    }

                    employee.Id = default;
                    employee.UserId = user.Id;
                    if (await employeeRepository.AddAsync(employee) <= 0)
                    {
                        logger.LogError("Employee registration did not save an employee record");
                        return new ResponsDTO(false, "Failed to create employee.");
                    }
                }

                await transaction.CommitAsync();
                committed = true;
                logger.LogInformation("Employee registration completed");
                return new ResponsDTO(true, "Employee and user account created successfully.");
            }
            finally
            {
                if (!committed)
                    context.ChangeTracker.Clear();
            }
        });
    }

    private static ResponsDTO IdentityFailure(IdentityResult result)
    {
        return new ResponsDTO(false, string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
