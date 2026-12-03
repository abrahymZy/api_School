# School Management Web API

The central ASP.NET Core Web API for the School Management & Parental Control System graduation project.

This service provides a shared HTTP interface and SQL Server data store for the desktop school-management application and the Flutter client. It separates shared data access from the user interfaces and allows both clients to exchange school information through JSON-based REST endpoints.

## Position in the system architecture

- **School Management System:** the Windows desktop application manages school records locally and synchronizes supported entities with this API.
- **Parental Control & School App:** the Flutter application maintains a local SQLite database and communicates with this API to synchronize school information for its user roles.

```text
Windows Desktop Client                Flutter Client
(C# / Windows Forms)                 (Dart / Flutter)
          |                                  |
          | HTTP + JSON                      | HTTP + JSON
          v                                  v
          +----------------------------------+
          |          School Web API          |
          |          ASP.NET Core 6          |
          |       REST Controllers           |
          +----------------+-----------------+
                           |
                         ADO.NET
                           |
                           v
                      SQL Server
                   Shared school data
```

The API is the integration layer, not a user interface. It exposes data operations to the client applications and acts as their common communication point.

## Responsibilities

The repository contains controllers and models for school entities, including:

- Users.
- Students.
- Teachers.
- Classes.
- Subjects.
- Attendance.
- Grades.
- Lectures and homework-related records.
- Database connectivity checking.

The implemented controllers provide HTTP operations for retrieving, adding, updating, and deleting records. Exact route names and supported operations vary by controller and are defined in the source code.

## Technology stack

| Area | Technology |
|---|---|
| Language | C# |
| Web framework | ASP.NET Core Web API |
| Target framework | .NET 6 |
| Database | Microsoft SQL Server |
| Data access | ADO.NET (`System.Data.SqlClient`) |
| API documentation | Swagger / Swashbuckle |
| Data exchange | JSON over HTTP |

## Repository structure

```text
api_School/
├── app_School1.sln
└── app_School1/
    ├── Controllers/
    │   ├── AttendanceController.cs
    │   ├── ClassesController.cs
    │   ├── ConnectController.cs
    │   ├── DegreesController.cs
    │   ├── LectureController.cs
    │   └── ...
    ├── Models/
    │   ├── connectionstring.cs
    │   └── ...
    ├── Program.cs
    ├── appsettings.json
    └── api_school.csproj
```

## Prerequisites

- .NET 6 SDK.
- Microsoft SQL Server.
- Visual Studio, Visual Studio Code, or another .NET-compatible editor.
- A configured database containing the tables expected by the API models and controllers.

## Configuration

The API obtains its SQL Server connection string through the connection configuration in the Models layer.

Before running the service:

1. Configure the connection string for the target SQL Server instance.
2. Ensure the database and required tables exist.
3. Keep credentials outside the repository. Prefer environment variables, user secrets, or secure deployment configuration.
4. Configure the API host, HTTPS endpoint, and environment-specific settings.

**Important deployment note:** the committed connection-string helper selects SQL Server LocalDB by default. A hosted service cannot use a developer's LocalDB instance. Set the active connection string to the actual database server before deployment. Never commit production credentials.

## Run locally

```bash
git clone https://github.com/abrahymZy/api_School.git
cd api_School/app_School1
dotnet restore
dotnet run
```

Swagger is configured for the Development environment. When running locally in Development, use the Swagger URL printed by the application to inspect available endpoints.

## API route conventions

Controllers use the `api/[controller]` route prefix. Examples visible in the current source include:

| Controller | Example route | Purpose |
|---|---|---|
| Connect | `GET /api/Connect/ConnectToDB` | Check database connectivity |
| Attendance | `GET /api/Attendance/GetAll` | Retrieve attendance records |
| Attendance | `POST /api/Attendance/Add` | Add an attendance record |
| Degrees | `GET /api/Degrees/GetAll` | Retrieve grade records |
| Degrees | `POST /api/Degrees/Add` | Add a grade record |

Other controllers expose operations for their corresponding entities. Refer to the controller source for exact HTTP methods, route templates, request models, and response formats.

## Client integration

Both clients use the same API base address, which must be configured for each environment.

- Desktop client: `Models/SyncService.cs` in the School Management System repository.
- Flutter client: `lib/service/sync_service.dart` in the parental-control-system repository.

Requests and responses use JSON. Keep model property names, identifiers, and data types compatible across the API and both clients. When changing a model or endpoint, update and test every dependent client.

## Security and production readiness

This is an academic project implementation and should be reviewed before handling real school records.

- Add authentication and role-based authorization to data endpoints.
- Enforce HTTPS and configure CORS for known client origins where applicable.
- Store secrets securely; never expose database credentials in source code.
- Validate request payloads and return consistent error responses.
- Use parameterized SQL commands and review all database operations.
- Avoid returning internal exception details to public clients.
- Add logging, backups, rate limiting, and monitoring.
- Define a synchronization conflict policy and protect against accidental bulk deletion.

## Related repositories

| Component | Repository |
|---|---|
| Desktop school administration | [School-Management-System](https://github.com/abrahymZy/School-Management-System) |
| Central Web API | [api_School](https://github.com/abrahymZy/api_School) |
| Flutter client | [parental-control-system](https://github.com/abrahymZy/parental-control-system) |

## Project context

This API is the shared data and communication layer of a three-part graduation project: a desktop school-management system, a central Web API, and a Flutter application for school stakeholders and parental follow-up.
