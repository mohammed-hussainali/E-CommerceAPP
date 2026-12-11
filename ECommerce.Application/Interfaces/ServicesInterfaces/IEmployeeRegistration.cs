using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.ServicesInterfaces;

public interface IEmployeeRegistration
{
    Task<ResponsDTO> RegisterAsync(Employee employee, string password);
}
