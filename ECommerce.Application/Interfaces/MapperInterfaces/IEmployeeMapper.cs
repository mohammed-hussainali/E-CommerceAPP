using ECommerce.Application.DTOs.EmployeeDtos;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Mapper;

public interface IEmployeeMapper
{
    public EmployeeResponce FromModel(Employee? employee);

    public IEnumerable<EmployeeResponce> FromModels(IEnumerable<Employee> employees);
    
}
