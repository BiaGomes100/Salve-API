# User CRUD

A complete User CRUD application built with ASP.NET Core 8 following clean architecture principles.

## Technologies Used

- **.NET 8** – Application framework
- **ASP.NET Core MVC** – Web framework with MVC views and RESTful API
- **Entity Framework Core 8** – ORM for data access
- **PostgreSQL** – Relational database
- **Npgsql** – PostgreSQL provider for EF Core
- **Serilog** – Structured logging
- **Swagger / OpenAPI** – API documentation
- **Bootstrap 5** – Frontend styling
- **Docker & Docker Compose** – Containerization

## Project Structure

```
user-crud/
├── src/
│   └── UserCrud.Api/
│       ├── Controllers/       # API and MVC controllers
│       ├── Data/              # EF Core DbContext and migrations
│       ├── DTOs/              # Data Transfer Objects
│       ├── Middleware/        # Custom middleware (exception handling)
│       ├── Models/            # Domain models
│       ├── Repositories/      # Data access layer (Repository pattern)
│       ├── Services/          # Business logic layer
│       ├── Views/             # Razor MVC views (frontend)
│       ├── wwwroot/           # Static files
│       ├── Program.cs         # Application entry point
│       └── appsettings.json   # Configuration
├── Dockerfile                 # Docker build instructions
├── docker-compose.yml         # Multi-container Docker setup
└── README.md
```

## How to Run

### With Docker (Recommended)

Requires [Docker](https://www.docker.com/) and Docker Compose.

```bash
docker-compose up --build
```

The application will be available at:
- **UI**: http://localhost:8080
- **API**: http://localhost:8080/api/users
- **Swagger**: http://localhost:8080/swagger

### Locally

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download) and [PostgreSQL](https://www.postgresql.org/).

1. Update the connection string in `src/UserCrud.Api/appsettings.Development.json` to point to your local PostgreSQL instance.

2. Apply migrations:
   ```bash
   cd src/UserCrud.Api
   dotnet ef database update
   ```

3. Run the application:
   ```bash
   dotnet run --project src/UserCrud.Api
   ```

The application will be available at http://localhost:5000.

## API Usage

### Base URL
```
http://localhost:8080/api/users
```

### Endpoints

| Method | Endpoint              | Description       |
|--------|-----------------------|-------------------|
| GET    | /api/users            | List all users    |
| GET    | /api/users/{id}       | Get user by ID    |
| POST   | /api/users            | Create a user     |
| PUT    | /api/users/{id}       | Update a user     |
| DELETE | /api/users/{id}       | Delete a user     |

### Examples

**Create a user:**
```bash
curl -X POST http://localhost:8080/api/users \
  -H "Content-Type: application/json" \
  -d '{"name": "John Doe", "email": "john@example.com"}'
```

**List all users:**
```bash
curl http://localhost:8080/api/users
```

**Get user by ID:**
```bash
curl http://localhost:8080/api/users/{id}
```

**Update a user:**
```bash
curl -X PUT http://localhost:8080/api/users/{id} \
  -H "Content-Type: application/json" \
  -d '{"name": "Jane Doe", "email": "jane@example.com"}'
```

**Delete a user:**
```bash
curl -X DELETE http://localhost:8080/api/users/{id}
```

## Architecture

The application follows clean architecture with clear separation of concerns:

- **Models** – Domain entities (User)
- **DTOs** – Data Transfer Objects for API input/output
- **Repositories** – Data access layer using Repository pattern with EF Core
- **Services** – Business logic layer orchestrating repositories
- **Controllers** – ASP.NET Core controllers for API endpoints and MVC views
- **Middleware** – Cross-cutting concerns (exception handling)

## Logging

Structured logs are written to:
- Console (all environments)
- `logs/app-{date}.log` (rolling daily log files)