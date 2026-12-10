# SSIS exercise: import employee CSV safely

This folder documents a hands-on package exercise. It is not a built `.dtsx` package; create the package in SQL Server Data Tools (SSDT) to demonstrate it live.

## Goal

Load `sample-employees.csv` into a staging table, validate it, and insert accepted employees. Preserve invalid rows for review instead of silently dropping them.

## Suggested package

1. Create a Control Flow with an Execute SQL Task for staging cleanup, a Data Flow Task, then an Execute SQL Task for validation/merge. Add precedence constraints so later steps run only after successful prior work.
2. In Data Flow, use a Flat File Source (UTF-8, comma-delimited, header row), Derived Column to trim text, and Conditional Split to route missing fields or invalid dates to a reject destination.
3. Use a Lookup against `dbo.Departments` by department name. Route unmatched departments to rejects; route matched rows to staging.
4. In the final SQL task, insert valid rows not already present by email. Capture package execution ID, source row number, rejection reason, and source values for auditability.
5. Configure SSIS logging and row counts. Test a valid row, a duplicate email, an unknown department, a blank name, and a malformed date.

## Starter SQL

Use a separate staging schema/database for a real deployment; this minimal schema is for the exercise only.

```sql
CREATE TABLE dbo.EmployeeImportStage
(
    ImportRowId int IDENTITY PRIMARY KEY,
    FirstName nvarchar(200) NULL,
    LastName nvarchar(200) NULL,
    Email nvarchar(300) NULL,
    DepartmentName nvarchar(200) NULL,
    HireDateText nvarchar(40) NULL,
    IsActiveText nvarchar(20) NULL,
    ImportStatus varchar(20) NOT NULL DEFAULT ('Pending'),
    RejectReason nvarchar(400) NULL
);

CREATE TABLE dbo.EmployeeImportReject
(
    RejectId int IDENTITY PRIMARY KEY,
    ImportRowId int NOT NULL,
    RejectedAtUtc datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    RejectReason nvarchar(400) NOT NULL,
    SourceEmail nvarchar(300) NULL
);
```

For date validation in SQL, prefer `TRY_CONVERT(date, HireDateText, 23)` and explicitly route NULL results to rejection. Protect the destination with its unique email constraint even if the package performs a duplicate check.
