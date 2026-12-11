namespace ECommerce.Application.DTOs.EmployeeDtos;

public abstract class BaseEmployeeDto
{
     public required string FullName { get; set; }
     public required string PhoneNumber { get; set; }
     public required string WorkEmail { get; set; }
     public required decimal Salary { get; set; }
    
}
