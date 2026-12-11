using ECommerce.Application.DTOs.EmployeeDtos;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Mapper;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class EmployeeServices(
    IIntKeyRepository<Employee> empRepo,
    IEmployeeMapper mapper,
    IEmployeeRegistration registration,
    ILogger<EmployeeServices> logger) : IEmployeeServices
{
    public Task<ResponsDTO> CreateAsync(CreateEmployeeDto dto, string password)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var employee = new Employee
        {
            FullName = dto.FullName,
            WorkEmail = dto.WorkEmail,
            PhoneNumber = dto.PhoneNumber,
            Salary = dto.Salary,
            HireDate = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        return registration.RegisterAsync(employee, password);
    }

    public async Task<ResponsDTO> DeleteAsync(int id)
    {
        var deleted = await empRepo.DeleteAsync(id);
        if (deleted)
            logger.LogInformation("Employee {EmployeeId} deleted", id);
        else
            logger.LogWarning("Employee delete did not save any changes for ID {EmployeeId}", id);

        return new ResponsDTO(deleted, deleted ? "Employee deleted successfully" : "Employee not found");
    }

    public async Task<IEnumerable<EmployeeResponce>> GetAll()
    {
        logger.LogDebug("Retrieving employees");
        var employees = await empRepo.GetAllAsync();
        return mapper.FromModels(employees);
    }

    public async Task<EmployeeResponce> GetByID(int id)
    {
        logger.LogDebug("Retrieving employee {EmployeeId}", id);
        var employee = await FindEmployeeAsync(id);
        return mapper.FromModel(employee);
    }

    public async Task<ResponsDTO> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var employee = await FindEmployeeAsync(id);
        employee.FullName = dto.FullName;
        employee.WorkEmail = dto.WorkEmail;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.Salary = dto.Salary;

        await empRepo.UpdateAsync(employee);
        logger.LogInformation("Employee {EmployeeId} updated", id);
        return new ResponsDTO(true, "Employee updated successfully");
    }

    private async Task<Employee> FindEmployeeAsync(int id)
    {
        return await empRepo.GetByIdAsync(id)
            ?? throw new ItemNotFoundEx($"Employee with ID {id} not found");
    }
}
