# Leave Management

A small leave-request system: an ASP.NET Core Web API backend with an Angular frontend. Employees submit leave requests, and managers see pending requests for the next 30 days and approve or reject them.

## Tech stack

- **Backend:** ASP.NET Core (.NET 9), Entity Framework Core with SQL Server, FluentValidation, JWT bearer authentication, Swagger
- **Frontend:** Angular 15 (standalone components)

## Project structure

```
LeaveManagement.Web/            ASP.NET Core Web API
  Application/                  Services (JWT), request models, validators
  Controllers/                  Auth and Leave endpoints
  Domain/Entities/              Employee, LeaveRequest
  Infrastructure/Persistence/   EF Core DbContext and demo-data seeder
  Migrations/                   EF Core migrations
leave-management-frontend/
  leave-management/             Angular app
```

## Running the backend

Requirements: .NET 9 SDK and SQL Server LocalDB (or change the connection string in `appsettings.json`).

```
cd LeaveManagement.Web
dotnet run
```

On startup the app applies the EF Core migrations and, if the database is empty, creates two demo accounts. Swagger is available at `https://localhost:50680/swagger` in Development.

| Email | Password | Role |
|---|---|---|
| manager@test.com | Manager@123 | Manager |
| employee@test.com | Employee@123 | Employee |

Passwords are stored as salted PBKDF2 hashes using ASP.NET Core Identity's `PasswordHasher`, never in plain text.

## Running the frontend

Requirements: Node.js and the Angular CLI.

```
cd leave-management-frontend/leave-management
npm install
ng serve
```

Then open `http://localhost:4200`.

## API endpoints

| Method | Route | Description |
|---|---|---|
| POST | /api/auth/login | Log in, returns a JWT and the user's role |
| GET | /api/leave | List all leave requests |
| POST | /api/leave | Create a leave request |
| PUT | /api/leave/{id} | Update a leave request |
| DELETE | /api/leave/{id} | Delete a leave request |
| GET | /api/leave/pending | Pending requests starting in the next 30 days |
| PUT | /api/leave/{id}/approve | Approve a request |
| PUT | /api/leave/{id}/reject | Reject a request |

## Configuration

The JWT signing key in `appsettings.json` is a development placeholder. For any real deployment, override `Jwt:Key` with a long random secret using user secrets or an environment variable.
