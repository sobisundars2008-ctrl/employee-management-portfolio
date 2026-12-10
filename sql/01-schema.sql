CREATE DATABASE EmployeeDirectory;
GO
USE EmployeeDirectory;
GO

CREATE TABLE dbo.Departments
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
    Name nvarchar(80) NOT NULL,
    CONSTRAINT UQ_Departments_Name UNIQUE (Name)
);
GO

CREATE TABLE dbo.Employees
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    FirstName nvarchar(80) NOT NULL,
    LastName nvarchar(80) NOT NULL,
    Email nvarchar(254) NOT NULL,
    DepartmentId int NOT NULL,
    HireDate date NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
    CONSTRAINT UQ_Employees_Email UNIQUE (Email),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId)
        REFERENCES dbo.Departments(Id)
);
GO

CREATE INDEX IX_Employees_Department_Active_LastName
    ON dbo.Employees (DepartmentId, IsActive, LastName);
GO

INSERT INTO dbo.Departments (Name) VALUES (N'Engineering'), (N'Operations'), (N'Finance');
INSERT INTO dbo.Employees (FirstName, LastName, Email, DepartmentId, HireDate, IsActive)
VALUES
    (N'Alex', N'Morgan', N'alex.morgan@example.test', 1, '2022-04-18', 1),
    (N'Sam', N'Patel', N'sam.patel@example.test', 2, '2021-09-06', 1),
    (N'Taylor', N'Chen', N'taylor.chen@example.test', 3, '2020-01-13', 0);
GO
