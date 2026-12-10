# SSRS exercise: employee roster by department

This folder provides a report build guide and its dataset query; it does not contain a compiled `.rdl` file.

1. In Report Builder or SSDT, create a report with a SQL Server data source pointing to `EmployeeDirectory`.
2. Add the query in `../sql/02-ssrs-employee-dataset.sql` as the dataset. Create an integer `DepartmentId` parameter that allows NULL (All departments) and populate its available values from `SELECT Id, Name FROM dbo.Departments ORDER BY Name`.
3. Add a tablix grouped by `DepartmentName`, with employee name, email, hire date, and active status columns. Sort by last name then first name. Add a report title and a clear no-data message.
4. Preview both the all-departments selection and a single department. Compare row totals with a direct SQL query. Check the report in PDF and Excel export formats.
5. For a production report, review data access permissions and avoid exporting personal data beyond the business need.
