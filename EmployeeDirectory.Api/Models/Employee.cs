namespace EmployeeDirectory.Api.Models;

public sealed class Employee
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }
}
