using EmployeeDirectory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Api.Data;

public static class DemoData
{
    public static async Task SeedAsync(EmployeeDbContext db)
    {
        if (await db.Departments.AnyAsync()) return;

        var engineering = new Department { Name = "Engineering" };
        var operations = new Department { Name = "Operations" };
        var finance = new Department { Name = "Finance" };
        db.Departments.AddRange(engineering, operations, finance);
        await db.SaveChangesAsync();

        db.Employees.AddRange(
            new Employee { FirstName = "Alex", LastName = "Morgan", Email = "alex.morgan@example.test", DepartmentId = engineering.Id, HireDate = new DateOnly(2022, 4, 18), IsActive = true },
            new Employee { FirstName = "Sam", LastName = "Patel", Email = "sam.patel@example.test", DepartmentId = operations.Id, HireDate = new DateOnly(2021, 9, 6), IsActive = true },
            new Employee { FirstName = "Taylor", LastName = "Chen", Email = "taylor.chen@example.test", DepartmentId = finance.Id, HireDate = new DateOnly(2020, 1, 13), IsActive = false });
        await db.SaveChangesAsync();
    }
}
