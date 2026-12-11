namespace ECommerce.Application.DTOs.EmployeeDtos;

public class EmployeeResponce:BaseEmployeeDto
{
     public int Id { get; set; }
     public  string UserId { get; set; }
     public DateOnly HireDate { get; set; }
     public bool IsActive { get; set; }
     
     
     
}
