# User Library

A personal bookshelf. Each user signs up, logs in and manages **their own** books — nobody can see or touch another reader's shelf.

> **User story:** As a reader, I want to keep track of the books I own, what I'm reading and what I've finished, so my shelf is private and available anywhere I log in.

## Stack

| Layer | Tech |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API, Clean Architecture |
| Data | PostgreSQL 17 + EF Core (migrations, code-first) |
| Auth | JWT Bearer, BCrypt password hashing |
| Frontend | Angular 20 (standalone components, signals, lazy routes) |
| Tests | xUnit, NSubstitute, SQLite in-memory, `WebApplicationFactory` |

```
backend/
  UserLibrary.Domain           entities + repository interfaces (no dependencies)
  UserLibrary.Application      DTOs, services, business rules
  UserLibrary.Infrastructure   EF Core, repositories, JWT, BCrypt, seed
  UserLibrary.Api              controllers, auth, middleware
  *.Tests                      one test project per layer
frontend/                      Angular SPA
```

## Prerequisites

.NET 10 SDK · Node 20+ · Docker

## Running it

**1. Database**

```bash
docker compose up -d
```

**2. JWT signing key**

`appsettings.Development.json` is gitignored (no secrets in the repo), so create it at `backend/UserLibrary.Api/`:

```json
{
  "Jwt": {
    "SecretKey": "development-only-signing-key-do-not-use-in-production-0123456789"
  }
}
```

**3. Backend** — migrations and demo data are applied automatically on startup.

```bash
cd backend/UserLibrary.Api && dotnet run --launch-profile http
```

API at `http://localhost:5094` · Swagger at `http://localhost:5094/swagger`

**4. Frontend**

```bash
cd frontend && npm install && npm start
```

App at `http://localhost:4200`

## Demo account

```
demo@userlibrary.com
Demo@12345
```

Comes seeded with 6 books.

## Tests

```bash
cd backend && dotnet test UserLibrary.slnx
```

127 tests across all four layers. **Stop the running API first** — it locks the build output.

## Endpoints

| | Route | Auth |
|---|---|---|
| `POST` | `/api/users` | anonymous |
| `POST` | `/api/auth/login` | anonymous |
| `GET` | `/api/users/me` | JWT |
| `GET` | `/api/books` | JWT |
| `GET` | `/api/books/{id}` | JWT |
| `POST` | `/api/books` | JWT |
| `PUT` | `/api/books/{id}` | JWT |
| `DELETE` | `/api/books/{id}` | JWT |

Every book query is scoped by the authenticated user, so a book belonging to someone else returns **404, not 403** — a 403 would leak that the id exists.

## Configuration

| Setting | Default |
|---|---|
| `ConnectionStrings:Postgres` | matches `docker-compose.yml` |
| `Jwt:SecretKey` | empty — must be supplied |
| `Jwt:ExpirationMinutes` | `60` |
| `Cors:AllowedOrigins` | `http://localhost:4200` |

The frontend API URL lives in `frontend/src/environments/environment.ts`.
