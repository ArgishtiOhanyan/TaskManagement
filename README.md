# Task Management API

ASP.NET Core 10 REST API using Clean Architecture, Entity Framework Core, PostgreSQL, ASP.NET Core Identity, and JWT bearer authentication.

## Run locally

1. Copy `.env.example` to `.env` and set a private `POSTGRES_PASSWORD`.
2. Start PostgreSQL with `docker compose up -d`.
3. Configure the API's connection string and JWT signing key in your shell:

   ```sh
   export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=taskmanagement;Username=taskmanagement;Password=<your-postgres-password>'
   export Jwt__Key='<a-private-random-key-at-least-32-bytes-long>'
   ```

4. Start the API:

   ```sh
   dotnet run --project src/TaskManagement.Api
   ```

The API applies EF Core migrations at startup. In Development, its OpenAPI document is available at `/openapi/v1.json`. Do not commit `.env`, connection strings containing passwords, or JWT signing keys.

## Authentication

- `POST /api/auth/register` creates an account and returns a bearer token.
- `POST /api/auth/login` authenticates and returns a bearer token.
- `GET /api/auth/me` returns the authenticated user.

Passwords must contain at least eight characters, including uppercase and lowercase letters, a digit, and a symbol. Add the returned access token as `Authorization: Bearer <token>` when calling the task endpoints. Every task query and mutation is scoped to the token's user.

## Task endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| `GET` | `/api/tasks` | List the authenticated user's tasks |
| `GET` | `/api/tasks/{id}` | Get one task |
| `POST` | `/api/tasks` | Create a task |
| `PUT` | `/api/tasks/{id}` | Change a task title |
| `PATCH` | `/api/tasks/{id}/complete` | Complete a task |
| `DELETE` | `/api/tasks/{id}` | Delete a task |

Example requests for registration, authentication, and all task operations are in [TaskManagement.Api.http](src/TaskManagement.Api/TaskManagement.Api.http).
