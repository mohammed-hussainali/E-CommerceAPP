using ECommerce.Application.DTOs.EmployeeDtos;
using ECommerce.Application.DTOs.ResponseDTOs;

namespace ECommerce.Application.Interfaces.ServicesInterfaces;

public interface IEmployeeServices
{
    Task<IEnumerable<EmployeeResponce>> GetAll();

    Task<EmployeeResponce> GetByID(int id);

    Task<ResponsDTO> UpdateAsync(int id, UpdateEmployeeDto dto);

    Task<ResponsDTO> CreateAsync(CreateEmployeeDto dto, string password);

    Task<ResponsDTO> DeleteAsync(int id);

}
