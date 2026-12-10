-- SSRS dataset query. Create @DepartmentId as an optional integer report parameter.
SELECT
    d.Name AS DepartmentName,
    e.Id AS EmployeeId,
    e.FirstName,
    e.LastName,
    e.Email,
    e.HireDate,
    e.IsActive
FROM dbo.Employees AS e
INNER JOIN dbo.Departments AS d ON d.Id = e.DepartmentId
WHERE (@DepartmentId IS NULL OR e.DepartmentId = @DepartmentId)
ORDER BY d.Name, e.LastName, e.FirstName;
