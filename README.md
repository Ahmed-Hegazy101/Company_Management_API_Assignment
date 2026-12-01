# Company Management System API (.NET 8 - Database First)

ASP.NET Core Web API built with .NET 8 and Entity Framework Core using a **Database First** approach against SQL Server (`CompanyManagementSystemDB`).

## Tech Stack
- .NET 8 Web API
- Entity Framework Core (Database First via `Scaffold-DbContext`)
- SQL Server (`AHMED-HEGAZY\MSSQLSERVER`)
- JWT Bearer Authentication & Role-Based Authorization (`Admin`, `User`)
- BCrypt.Net-Next for password hashing
- Swagger / OpenAPI

## Database & Setup
1. Run `CompanyManagementSystemDB.sql` in SQL Server Management Studio (SSMS) to create the database, tables, constraints, and sample data.
2. Update `ConnectionStrings:cs` and `Jwt` settings in `appsettings.json` if needed.
3. Run the API project (`dotnet run` or via Visual Studio) and open `/swagger`.

## Authorization Rules
- **Unauthenticated**: Access to `POST /api/Auth/login` only (`401` on protected endpoints).
- **User**: Read-only access (`GET` endpoints for Departments and Employees); `403` on `Admin`-only write/delete actions.
- **Admin**: Full access (`GET`, `POST`, `PUT`, `DELETE`) on Departments and Employees.

## Endpoints
- **Auth**: `POST /api/Auth/login`
- **Departments**: `GET /api/Departments`, `GET /api/Departments/{id}`, `POST /api/Departments`, `PUT /api/Departments/{id}`, `DELETE /api/Departments/{id}`
- **Employees**: `GET /api/Employees`, `GET /api/Employees/{id}`, `GET /api/Employees/department/{departmentId}`, `POST /api/Employees`, `PUT /api/Employees/{id}`, `DELETE /api/Employees/{id}`
