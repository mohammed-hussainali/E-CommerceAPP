using ECommerce.Application.Interfaces.Mapper;
using ECommerce.Domain.Entities;
using FluentValidation.Validators;

namespace ECommerce.Application.DTOs.EmployeeDtos;

public class EmployeeMapper:IEmployeeMapper
{
    public  EmployeeResponce FromModel(Employee? employee)
    {
        
    ArgumentNullException.ThrowIfNull(employee);

        EmployeeResponce responce = new EmployeeResponce
        {
            FullName = employee.FullName,
            WorkEmail = employee.WorkEmail,
            Salary= employee.Salary,
            IsActive = employee.IsActive,
            Id=employee.Id,
            UserId = employee.UserId,
           PhoneNumber = employee.PhoneNumber,
            HireDate = employee.HireDate,
            

        };



        return responce;
    }


    public  IEnumerable<EmployeeResponce> FromModels(IEnumerable<Employee> employees)
    {

        ArgumentNullException.ThrowIfNull(employees);


        return employees.Select(FromModel);

    }

}
