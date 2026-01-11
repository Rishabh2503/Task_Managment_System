# Task Management System API

A RESTful API built with .NET 8 for managing tasks and users with authentication, validation, and database migrations.

## Features

- User Management (Create, Read, List with Pagination)
- Task Management (Full CRUD + Status Updates)
- Filtering & Pagination on Tasks (by Status, Priority, AssignedTo)
- API Key Authentication via `X-API-KEY` header
- Input Validation with meaningful error messages
- Entity Framework Core with SQLite
- Database Migrations
- Swagger/OpenAPI Documentation
- Clean Architecture (Controllers, Services, Repositories, DTOs)

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQLite Database
- Swagger/OpenAPI

## Project Structure

```
TaskManagmentSystem/
├── Constants/          # Application constants and error messages
├── Controllers/        # API Controllers (UsersController, TasksController)
├── Data/              # Database context
├── Helpers/           # Extension methods and utilities
├── Middleware/        # API Key authentication middleware
├── Models/            # Domain entities and enums
│   └── DTOs/         # Data Transfer Objects
├── Repositories/      # Data access layer
├── Services/          # Business logic layer
└── Program.cs         # Application entry point
```

## Setup Instructions

### Prerequisites

- .NET 8 SDK installed
- Visual Studio 2022 / VS Code / Rider (optional)

### Installation Steps

1. **Clone or extract the project**

2. **Restore NuGet packages**
   ```bash
   cd TaskManagmentSystem
   dotnet restore
   ```

3. **Run database migrations**
   
   Migrations will auto-run on application startup.

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access Swagger UI**
   - Navigate to: `https://localhost:5001/swagger` (or the URL shown in console)
   - Use API Key: `your-secret-api-key-12345`

## API Endpoints

### Users

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/users` | Create a new user |
| GET | `/api/users` | List users (with pagination) |
| GET | `/api/users/{id}` | Get user by ID |

### Tasks

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/tasks` | Create a new task |
| GET | `/api/tasks` | List tasks (with filters & pagination) |
| GET | `/api/tasks/{id}` | Get task by ID |
| PUT | `/api/tasks/{id}` | Update a task |
| PATCH | `/api/tasks/{id}/status` | Update task status only |
| DELETE | `/api/tasks/{id}` | Delete a task |

### Query Parameters for GET /api/tasks

- `pageNumber` (default: 1)
- `pageSize` (default: 10, max: 100)
- `status` (TODO, IN_PROGRESS, DONE)
- `priority` (LOW, MEDIUM, HIGH)
- `assignedToId` (user ID)

## Authentication

All API endpoints require the `X-API-KEY` header:

```
X-API-KEY: your-secret-api-key-12345
```

In Swagger UI, click "Authorize" and enter the API key.

## Sample Requests

### Create User

```bash
curl -X POST https://localhost:5001/api/users \
  -H "Content-Type: application/json" \
  -H "X-API-KEY: your-secret-api-key-12345" \
  -d '{
    "name": "John Doe",
    "email": "john.doe@example.com"
  }'
```

### Create Task

```bash
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -H "X-API-KEY: your-secret-api-key-12345" \
  -d '{
    "title": "Complete project documentation",
    "description": "Write comprehensive README",
    "status": "TODO",
    "priority": "HIGH",
    "dueDate": "2024-12-31T23:59:59Z",
    "assignedToId": 1
  }'
```

### Get Tasks with Filters

```bash
curl -X GET "https://localhost:5001/api/tasks?status=TODO&priority=HIGH&pageNumber=1&pageSize=10" \
  -H "X-API-KEY: your-secret-api-key-12345"
```

### Update Task Status

```bash
curl -X PATCH https://localhost:5001/api/tasks/1/status \
  -H "Content-Type: application/json" \
  -H "X-API-KEY: your-secret-api-key-12345" \
  -d '{
    "status": "IN_PROGRESS"
  }'
```

## Validation Rules

### User
- **name**: Required, minimum 2 characters
- **email**: Required, unique, valid email format

### Task
- **title**: Required, 3-100 characters
- **description**: Optional, max 500 characters
- **status**: TODO, IN_PROGRESS, or DONE
- **priority**: LOW, MEDIUM, or HIGH
- **dueDate**: Optional
- **assignedToId**: Optional, must reference existing user

## HTTP Status Codes

- `200 OK` - Successful GET/PUT/PATCH
- `201 Created` - Successful POST
- `204 No Content` - Successful DELETE
- `400 Bad Request` - Validation errors
- `401 Unauthorized` - Missing/invalid API key
- `404 Not Found` - Resource not found
- `409 Conflict` - Duplicate email

## Database Migrations

### Create a new migration
```bash
dotnet ef migrations add MigrationName
```

### Apply migrations
```bash
dotnet ef database update
```

### Remove last migration
```bash
dotnet ef migrations remove
```

## Development

### Build the project
```bash
dotnet build
```

### Run tests (if added)
```bash
dotnet test
```

### Clean build artifacts
```bash
dotnet clean
```

## Configuration

Edit `appsettings.json` to modify:
- Database connection string
- Logging levels
- Other application settings

To change the API key, update the constant in `Constants/AppConstants.cs`:
```csharp
public const string DefaultApiKey = "your-secret-api-key-12345";
```

## Notes

- The application uses SQLite for easy setup. For production, consider PostgreSQL or SQL Server.
- Database is created automatically on first run with applied migrations.
- All timestamps are stored in UTC.
- Pagination defaults: page 1, size 10, max 100 items per page.

## Testing with Postman

Import the included `TaskManagementAPI.postman_collection.json` file for pre-configured API requests.

## License

This project is provided as-is for educational/assessment purposes.
