# Task Management API

A Task Management System built with ASP.NET Core Web API, following Clean Architecture principles and Domain-Driven Design (DDD) concepts.

The system provides project and task management capabilities, with authentication, authorization, validation, auditing, and structured error handling.

## Features

### Project Management
- Create and manage projects.
- Update project details.
- Assign and change project managers.
- Manage project lifecycle and status transitions.
- Support reopening cancelled projects.
- Archive completed projects.
- Soft delete with business validation.
- Pagination and filtering.
- Retrieve project details by ID.

### Task Management
- Create and manage project tasks.
- Validate task dates against project dates.
- Manage task lifecycle and status.
- Prevent modifications when the parent project is completed or archived.
- Result-based error handling.

### Authentication & Authorization
- JWT-based authentication.
- ASP.NET Core Identity integration.
- Role-based authorization.
- Separate application and identity database contexts.
- Role seeding.

### Domain Events
- Domain Events implementation.
- Aggregate Root-based event collection.
- Event dispatching using Dependency Injection.
- Generic Domain Event Handlers.
- Project lifecycle events, including:
  - Project Created.
  - Project Activated.

### Additional Features
- Auditing support.
- Soft delete implementation.
- EF Core interceptors.
- Repository Pattern.
- Unit of Work Pattern.
- CQRS with MediatR.
- FluentValidation.
- Centralized error handling.
- ProblemDetails support.
- Standardized API responses.
- Pagination extensions.
- JSON-based data seeding.

## Architecture

The solution follows a layered architecture to maintain separation of concerns and make the application easier to maintain and extend.

```text
TaskManagement
│
├── TaskManagement.Domain
│   ├── Common
│   │   ├── BaseEntity
│   │   ├── Events
│   │   └── Results
│   ├── Entities
│   │   └── Projects
│   │       ├── Entities
│   │       └── Events
│   ├── Enums
│   └── Errors
│
├── TaskManagement.Application
│   ├── Common
│   │   └── Interfaces
│   ├── Projects
│   └── ...
│
├── TaskManagement.Infrastructure
│   ├── Persistence
│   │   ├── Context
│   │   ├── Configuration
│   │   └── Migrations
│   ├── Identity
│   ├── EventsHandler
│   └── Common
│
└── TaskManagement.Api
    ├── Controllers
    ├── Middleware
    └── ...
```

## Technologies & Tools

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- MediatR
- FluentValidation
- LINQ
- Dependency Injection
- Clean Architecture
- Domain-Driven Design (DDD)
- Repository Pattern
- Unit of Work Pattern
- CQRS
- Git & GitHub

## Database Design

The application uses separate database contexts:

- **AppDbContext:** Manages application data, including projects, tasks, and audit logs.
- **IdentityAppDbContext:** Manages authentication and identity-related data.

Entity Framework Core Migrations are used to manage database schema changes.

## Getting Started

### Prerequisites

- .NET SDK
- SQL Server
- Visual Studio or Visual Studio Code

### Installation

1. Clone the repository:

```bash
git clone https://github.com/MohamedG-1111/TaskManagement.git
```

2. Navigate to the project directory:

```bash
cd TaskManagement
```

3. Configure your database connection strings in `appsettings.json` or the appropriate configuration provider.

4. Apply Entity Framework Core migrations to both database contexts:

```bash
dotnet ef database update --context AppDbContext --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

```bash
dotnet ef database update --context IdentityAppDbContext --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

5. Run the API:

```bash
dotnet run --project TaskManagement.Api
```

## Development Approach

The project focuses on:

- Applying SOLID principles.
- Separating business logic from infrastructure concerns.
- Keeping domain entities independent of external frameworks.
- Using Result Pattern for business operation outcomes.
- Implementing domain events to decouple business operations.
- Maintaining consistent validation and error handling.
- Building maintainable and extensible backend services.

## Author

**Mohamed Gomaa**

GitHub: [MohamedG-1111](https://github.com/MohamedG-1111)

---

*This project is continuously evolving as new features and architectural improvements are introduced.*
