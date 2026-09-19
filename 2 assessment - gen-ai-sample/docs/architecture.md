# Architecture

## Overview

Three pieces: an Angular single-page app, a .NET 10 Web API and a SQLite file.
The browser only ever talks to the frontend origin — `/api` calls are forwarded
to the API by the Angular dev server in development and by nginx in Docker, so
no environment-specific base URL is compiled into the bundle.

```text
Angular SPA ──/api──► nginx | ng serve proxy ──► .NET API ──EF Core──► SQLite
```

## Backend layers

The API follows **Controller → Service → Repository** and each layer has one job.

### Controller (`Controllers/`)

HTTP only: binds the request, calls a service, maps the result to a status code.
`[ApiController]` gives automatic 400s for invalid models, so there is no manual
validation code. Controllers never see an entity or `AppDbContext`.

- `TasksController` — `GET/POST/PUT/PATCH/DELETE /api/tasks`
- `UsersController` — `POST /api/users/login`, `GET /api/users/{id}`

### Service (`Services/`)

The business rules, and the only place that maps between entities and DTOs.

- `TaskService` trims the title/description, stamps the owner on create,
  overwrites every field on update, forces `Done` on finish, and reports whether
  a delete actually hit a row.
- `UserService` trims the email, compares the password and returns a
  `UserResponse` that never carries the password.

Services return `null` when a record does not exist, which the controllers turn
into a `404`. No exceptions are used for flow control.

### Repository (`Repositories/`)

All EF Core queries live here.

- `TaskRepository.GetAllAsync` filters by owner and orders by due date, pushing
  tasks with no due date to the end.
- Reads that do not feed an update use `AsNoTracking()`.

### Data (`Data/`)

- `AppDbContext` maps both entities: required fields, lengths, a unique index on
  `User.Email`, cascade delete from user to tasks, and the status enum stored as
  an integer.
- `DatabaseSeeder` runs `EnsureCreated()` and inserts the demo user with three
  sample tasks. It returns early if any user exists, so it is safe on every
  startup.

## Data model

```text
User                        TaskItem
────                        ────────
Id        int  PK           Id          int  PK
Name      string(120)       Title       string(200)
Email     string(200) UQ    Description string(2000)
Password  string(200)       Status      int  (0 Pending, 1 InProgress, 2 Done)
Tasks     TaskItem[]  ──1:N─► DueDate   DateTime?
                            UserId      int  FK → User.Id  (cascade delete)
```

The entity is called `TaskItem` rather than `Task` so it does not collide with
`System.Threading.Tasks.Task` in a codebase that is `async` throughout.

## Frontend

See [frontend.md](frontend.md). In short: standalone components, lazy-loaded
routes, signals for component state, and a route guard that bounces anonymous
visitors to `/login`.

## Deliberate shortcuts

This is a sample, so a few things are simpler than they would be in production.
They are listed here — and in [CLAUDE.md](../CLAUDE.md) — so nobody mistakes
them for oversights.

| Shortcut | Why | What production would need |
| --- | --- | --- |
| No authentication, one seeded user | The brief asked for it | Hashed passwords, tokens/cookies, per-request identity |
| `userId` in the query string | No identity to derive it from | Read the owner from the authenticated principal |
| Passwords stored in plain text | Nothing to protect in a sample | Argon2/bcrypt hashing |
| `EnsureCreated()` instead of migrations | One-file database, no schema history | `dotnet ef migrations` |
| CORS allows any origin | Keeps local setup frictionless | Allow-list the real frontend origin |
| Task endpoints do not check ownership | Only one user exists | Scope every query to the caller |
