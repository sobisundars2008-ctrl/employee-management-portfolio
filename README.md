# Employee Directory — .NET + SQL Server Portfolio

A small, runnable employee-management application demonstrating ASP.NET Core, C#, SQL Server/EF Core, reporting-oriented SQL, an SSIS import design, and accessible web UI patterns. It is designed as an interview portfolio sample—not a claim about anyone's professional experience. Be prepared to explain and adapt every part you present.

## What it demonstrates

- ASP.NET Core 8 minimal API with CRUD operations, filtering, validation, and EF Core.
- SQL Server schema, constraints, indexes, seed data, and an SSRS-ready report query.
- An SSIS CSV-to-staging-to-production workflow design, including rejected-row handling.
- A keyboard-friendly HTML interface with semantic structure, labeled inputs, a live status region, and clear validation feedback.

## Run locally

Requirements: .NET 8 SDK and Docker with the SQL Server container image available.

1. Start SQL Server: `docker compose up -d sqlserver`
2. From the repository root, run: `dotnet run --project EmployeeDirectory.Api`
3. Open the URL printed by `dotnet run` (typically `http://localhost:5000`). The app creates the demo schema and sample data on first startup.
4. API docs are available at `/swagger` in Development.

The default local SQL Server credentials are for development only. Change them before exposing the container or using this sample beyond a local machine. To use another SQL Server, set `ConnectionStrings__EmployeeDb` before starting the API.

## Repository map

- `EmployeeDirectory.Api/` — API and accessible static frontend.
- `sql/` — standalone SQL Server schema and SSRS dataset query.
- `ssis/` — practical package design, sample CSV, and validation strategy.
- `ssrs/` — report setup notes and parameterized dataset.

## Try the API

```http
GET    /api/departments
GET    /api/employees?query=lee&departmentId=1&activeOnly=true
GET    /api/employees/1
POST   /api/employees
PUT    /api/employees/1
DELETE /api/employees/1
```

Example request body:

```json
{
  "firstName": "Jordan",
  "lastName": "Lee",
  "email": "jordan.lee@example.test",
  "departmentId": 1,
  "hireDate": "2024-06-15",
  "isActive": true
}
```

## Accessibility checks to demonstrate

Use the page without a mouse: tab through the search, filters, form, and actions; confirm focus remains visible and the status region announces results. Inspect label associations and table headers. Test at browser zoom and with a screen reader. This sample demonstrates foundational techniques; it is not a formal WCAG conformance claim.

## Important demo limitations

This is an interview-sized sample, not a production-ready personnel system. It intentionally omits authentication, authorization, audit logging, privacy controls, and deployment hardening. `EnsureCreated` is used for quick local setup; production applications should use reviewed EF Core migrations and an appropriate secret-management strategy. The SSIS and SSRS folders document reproducible implementation exercises; they are not compiled `.dtsx` packages or `.rdl` report files.
