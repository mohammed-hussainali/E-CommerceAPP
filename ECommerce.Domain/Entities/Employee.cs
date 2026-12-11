using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class Employee
{
    [Key]
    public int Id { get; set; }
    public  string UserId { get; set; }
    public required string FullName { get; set; }
    public required string WorkEmail { get; set; }
    public required string PhoneNumber { get; set; }
    public DateOnly HireDate { get; set; }
    public DateOnly? EmploymentEndDate { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; } = true;
}
