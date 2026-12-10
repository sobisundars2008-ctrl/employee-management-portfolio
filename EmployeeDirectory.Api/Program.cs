using System.ComponentModel.DataAnnotations;
using EmployeeDirectory.Api.Data;
using EmployeeDirectory.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EmployeeDb")
    ?? throw new InvalidOperationException("Connection string 'EmployeeDb' is required.");

builder.Services.AddDbContext<EmployeeDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DemoData.SeedAsync(db);
}

app.MapGet("/api/departments", async (EmployeeDbContext db) =>
    Results.Ok(await db.Departments.AsNoTracking().OrderBy(d => d.Name)
        .Select(d => new DepartmentResponse(d.Id, d.Name)).ToListAsync()));

app.MapGet("/api/employees", async (
    EmployeeDbContext db,
    string? query,
    int? departmentId,
    bool? activeOnly) =>
{
    var employees = db.Employees.AsNoTracking().Include(e => e.Department).AsQueryable();

    if (!string.IsNullOrWhiteSpace(query))
    {
        var term = query.Trim();
        employees = employees.Where(e => e.FirstName.Contains(term)
            || e.LastName.Contains(term) || e.Email.Contains(term));
    }

    if (departmentId.HasValue)
        employees = employees.Where(e => e.DepartmentId == departmentId.Value);
    if (activeOnly == true)
        employees = employees.Where(e => e.IsActive);

    var result = await employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
        .Select(e => new EmployeeResponse(e.Id, e.FirstName, e.LastName, e.Email,
            e.DepartmentId, e.Department.Name, e.HireDate, e.IsActive)).ToListAsync();
    return Results.Ok(result);
});

app.MapGet("/api/employees/{id:int}", async (int id, EmployeeDbContext db) =>
{
    var employee = await db.Employees.AsNoTracking().Include(e => e.Department)
        .SingleOrDefaultAsync(e => e.Id == id);
    return employee is null ? Results.NotFound() : Results.Ok(ToResponse(employee));
});

app.MapPost("/api/employees", async (EmployeeInput input, EmployeeDbContext db) =>
{
    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    if (!await db.Departments.AnyAsync(d => d.Id == input.DepartmentId))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["departmentId"] = ["Choose an existing department."] });
    if (await db.Employees.AnyAsync(e => e.Email == input.Email.Trim()))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["email"] = ["An employee with this email already exists."] });

    var employee = new Employee
    {
        FirstName = input.FirstName.Trim(), LastName = input.LastName.Trim(),
        Email = input.Email.Trim(), DepartmentId = input.DepartmentId,
        HireDate = input.HireDate, IsActive = input.IsActive
    };
    db.Employees.Add(employee);
    await db.SaveChangesAsync();
    await db.Entry(employee).Reference(e => e.Department).LoadAsync();
    return Results.Created($"/api/employees/{employee.Id}", ToResponse(employee));
});

app.MapPut("/api/employees/{id:int}", async (int id, EmployeeInput input, EmployeeDbContext db) =>
{
    var employee = await db.Employees.Include(e => e.Department).SingleOrDefaultAsync(e => e.Id == id);
    if (employee is null) return Results.NotFound();

    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    if (!await db.Departments.AnyAsync(d => d.Id == input.DepartmentId))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["departmentId"] = ["Choose an existing department."] });
    var normalizedEmail = input.Email.Trim();
    if (await db.Employees.AnyAsync(e => e.Id != id && e.Email == normalizedEmail))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["email"] = ["An employee with this email already exists."] });

    employee.FirstName = input.FirstName.Trim();
    employee.LastName = input.LastName.Trim();
    employee.Email = normalizedEmail;
    employee.DepartmentId = input.DepartmentId;
    employee.HireDate = input.HireDate;
    employee.IsActive = input.IsActive;
    await db.SaveChangesAsync();
    await db.Entry(employee).Reference(e => e.Department).LoadAsync();
    return Results.Ok(ToResponse(employee));
});

app.MapDelete("/api/employees/{id:int}", async (int id, EmployeeDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if (employee is null) return Results.NotFound();
    db.Employees.Remove(employee);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

static EmployeeResponse ToResponse(Employee employee) => new(
    employee.Id, employee.FirstName, employee.LastName, employee.Email,
    employee.DepartmentId, employee.Department.Name, employee.HireDate, employee.IsActive);

static Dictionary<string, string[]> Validate(EmployeeInput input)
{
    var errors = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(input.FirstName) || input.FirstName.Trim().Length > 80)
        errors["firstName"] = ["First name is required and must be at most 80 characters."];
    if (string.IsNullOrWhiteSpace(input.LastName) || input.LastName.Trim().Length > 80)
        errors["lastName"] = ["Last name is required and must be at most 80 characters."];
    if (string.IsNullOrWhiteSpace(input.Email) || input.Email.Trim().Length > 254 || !new EmailAddressAttribute().IsValid(input.Email.Trim()))
        errors["email"] = ["Enter a valid email address (maximum 254 characters)."];
    if (input.DepartmentId <= 0)
        errors["departmentId"] = ["Choose a department."];
    if (input.HireDate > DateOnly.FromDateTime(DateTime.UtcNow))
        errors["hireDate"] = ["Hire date cannot be in the future."];
    return errors;
}

record EmployeeInput(string FirstName, string LastName, string Email, int DepartmentId, DateOnly HireDate, bool IsActive);
record EmployeeResponse(int Id, string FirstName, string LastName, string Email, int DepartmentId, string DepartmentName, DateOnly HireDate, bool IsActive);
record DepartmentResponse(int Id, string Name);
