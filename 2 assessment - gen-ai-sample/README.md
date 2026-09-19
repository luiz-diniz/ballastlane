# Task Manager — CRUD sample

A small task management app built as a sample, not as a production system:
**.NET 10** API (Controller → Service → Repository), **Angular** frontend with
standalone components, and **SQLite** for storage.

Log in with the seeded user, then create, edit, finish and delete tasks —
deleting always asks for confirmation first.

**Demo credentials:** `demo@taskmanager.local` / `demo1234`

## Run it with Docker

```bash
docker compose up --build
```

Then open <http://localhost:8080>.

## Run it locally

Two terminals. Backend first:

```bash
dotnet run --project backend/src/TaskManager.Api
```

Then the frontend:

```bash
npm --prefix frontend start
```

The API listens on <http://localhost:5000> and the app on
<http://localhost:4200>; `ng serve` proxies `/api` to the API, so there is
nothing else to configure. The SQLite file and the demo user are created on the
first run.

Prerequisites: .NET 10 SDK and Node.js 20.19+ / 22.12+ / 24+.

## Tests

```bash
dotnet test backend/TaskManager.slnx
```

```bash
npm --prefix frontend test -- --no-watch
```

```bash
npm --prefix e2e test
```

The e2e suite starts the API and the dev server itself on its own ports, so
nothing needs to be running beforehand. It needs the Playwright browser once:
`npm --prefix e2e exec playwright install chromium`.

## What's in the box

| Path | |
| --- | --- |
| `backend/` | .NET 10 Web API + xUnit tests |
| `frontend/` | Angular app + Vitest specs |
| `e2e/` | Playwright end-to-end tests |
| `docs/` | Architecture, API reference, testing, deployment, structure mockup |
| `CLAUDE.md` | AI directives for this repository |

## Documentation

Start at [docs/README.md](docs/README.md). The
[project structure mockup](docs/project-structure.md) is the quickest way to get
oriented.

## Sample-only shortcuts

There is no authentication mechanism — `POST /api/users/login` only checks the
seeded credentials, passwords are plain text, the task owner travels as a
`userId` query string, and the schema is created with `EnsureCreated()` rather
than migrations. These are deliberate; they are listed with their production
counterparts in [docs/architecture.md](docs/architecture.md#deliberate-shortcuts).
