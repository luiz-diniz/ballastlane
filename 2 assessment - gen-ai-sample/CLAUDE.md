# Task Manager — AI directives

A sample CRUD task manager: .NET 10 API (Controller → Service → Repository),
Angular standalone frontend, SQLite. Read [docs/README.md](docs/README.md) before
making changes.

## Never do these

- **Never create new code without tests.** Every new service, repository,
  controller endpoint or component ships with the matching unit test, and any
  new user-facing flow ships with an e2e test.
- **Never merge directly into `main`.** Work on a branch and open a PR.
- **Never delete or change anything outside this repository.**
- **Never change business logic without asking first.** Ask before altering how
  tasks are validated, ordered, finished or deleted, or how login works.

## Layout

| Path | What lives there |
| --- | --- |
| `backend/src/TaskManager.Api` | API: `Controllers`, `Services`, `Repositories`, `Data`, `Models`, `Dtos` |
| `backend/tests/TaskManager.Tests` | xUnit unit tests (`Unit/`) and API integration tests (`Integration/`) |
| `frontend/src/app` | Angular app: `core/` (models, services, guards), `features/`, `shared/` |
| `e2e` | Playwright suite that drives the real stack |
| `docs` | Architecture, API reference and the project-structure mockup |

## Conventions

- The backend keeps the layers strict: controllers never touch `AppDbContext`,
  services return DTOs and never entities, repositories hold the EF Core queries.
- The entity is `TaskItem`, not `Task`, so it does not clash with
  `System.Threading.Tasks.Task`.
- Angular components are standalone, use signals for local state and `inject()`
  over constructor injection.
- The frontend calls relative URLs (`/api/...`); the dev server proxy and nginx
  route them to the API.
- Elements asserted by tests carry `data-testid` attributes.

## Commands

```bash
dotnet test backend/TaskManager.slnx     # backend tests
npm --prefix frontend test -- --no-watch # frontend unit tests
npm --prefix e2e test                    # end-to-end tests
```

## Known sample-only shortcuts

These are deliberate. Do not "fix" them without asking.

- No authentication: `POST /api/users/login` just checks the seeded credentials,
  passwords are plain text, and the owner is passed as a `userId` query string.
- `EnsureCreated` instead of EF Core migrations.
- CORS is wide open.
