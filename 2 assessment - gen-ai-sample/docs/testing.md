# Testing

Three suites, 66 tests in total. All of them pass on a clean checkout.

| Suite | Tool | Count | Command |
| --- | --- | --- | --- |
| Backend unit + integration | xUnit | 26 | `dotnet test backend/TaskManager.slnx` |
| Frontend unit | Vitest (Angular's `unit-test` builder) | 38 | `npm --prefix frontend test -- --no-watch` |
| End-to-end | Playwright | 14 | `npm --prefix e2e test` |

## Backend (`backend/tests/TaskManager.Tests`)

### `Unit/`

- **`TaskServiceTests`** — the business rules, with a strict `Mock<ITaskRepository>`:
  mapping to DTOs, trimming, owner assignment, full overwrite on update,
  `Done` on finish, and `null`/`false` for records that do not exist.
- **`UserServiceTests`** — right password, wrong password, unknown email, and
  that the password never leaks into the response.
- **`TaskRepositoryTests`** — runs against a real in-memory SQLite connection, so
  the EF Core mapping and the ordering rule are covered for real rather than
  mocked away.
- **`DatabaseSeederTests`** — the demo user and its three tasks are created, and
  seeding twice does not duplicate anything.

### `Integration/`

`ApiFactory` boots the actual `Program` through `WebApplicationFactory` and
replaces the SQLite file with a private in-memory database that stays alive for
the whole fixture. `TasksEndpointsTests` then exercises the HTTP surface:
login (success and 401), the seeded list, a full create → read → update →
finish → delete lifecycle, validation (400), a missing task (404), and `/health`.

## Frontend (`frontend/src/**/*.spec.ts`)

Angular 21 ships Vitest with jsdom as the default runner, so there is no Karma
configuration to maintain.

- **`auth.service.spec.ts`** — login stores the user, a 401 leaves you signed
  out, logout clears storage, a stored user is restored on boot, and corrupted
  storage is ignored instead of crashing.
- **`task.service.spec.ts`** — one test per endpoint, asserting the method, URL
  and body via `HttpTestingController`.
- **`auth.guard.spec.ts`** — anonymous visitors get a `UrlTree` for `/login`, a
  signed-in user gets `true`.
- **`confirm-dialog.spec.ts`** — renders its inputs and emits both outputs.
- **`login.spec.ts`** — pre-filled credentials, navigation on success, the error
  message on 401, and no request at all when the form is invalid.
- **`task-list.spec.ts`** — rendering, the empty state, Finish only on unfinished
  tasks, and the three-step delete flow: the dialog appears and **no** request is
  sent, cancelling keeps the task, accepting sends the `DELETE` and drops the row.
- **`task-form.spec.ts`** — create posts the right body, an empty title blocks
  submission, edit loads and pre-fills the task (including the date format),
  saving an edit sends a `PUT`, and cancel navigates away without a request.
- **`app.spec.ts`** — the header appears only when signed in, and sign-out clears
  both the header and storage.

## End-to-end (`e2e/tests`)

Playwright starts the real API and the real dev server (`playwright.config.ts`)
on ports **5080** and **4280** — deliberately not the defaults, so a run never
collides with or silently reuses a dev server you already have open. The API
points at its own `taskmanager.e2e.db`, which `npm test` deletes first so every
run starts from the seed.

- **`auth.spec.ts`** — the guard redirects, wrong credentials are rejected, the
  demo user can sign in and out, and the session survives a reload.
- **`tasks.spec.ts`** — the seeded tasks are visible; create, update and finish
  all work; an empty title is refused; changes survive a reload; cancelling the
  form creates nothing.
- **`delete-task.spec.ts`** — the confirmation dialog is required, cancelling
  keeps the task (verified after a reload), and accepting removes it for good.

Each test generates a unique task title, so tests do not interfere with each
other or with leftover data.

## Adding tests

[CLAUDE.md](../CLAUDE.md) makes this a hard rule: no new code without tests. In
practice that means a new service method gets a unit test, a new endpoint gets an
integration test, a new component gets a spec, and a new user-facing flow gets an
e2e test.
