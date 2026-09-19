# Frontend

Angular with standalone components only — there is no `NgModule` anywhere.
Bootstrapping happens in `src/main.ts` via `bootstrapApplication(App, appConfig)`.

## Providers (`app.config.ts`)

- `provideRouter(routes, withComponentInputBinding())` — the input binding is
  what lets `TaskFormComponent` receive the `:id` route param as a signal input.
- `provideHttpClient()`
- `provideBrowserGlobalErrorListeners()`

## Routes (`app.routes.ts`)

| Path | Component | Guard |
| --- | --- | --- |
| `/` | redirects to `/tasks` | — |
| `/login` | `LoginComponent` | — |
| `/tasks` | `TaskListComponent` | `authGuard` |
| `/tasks/new` | `TaskFormComponent` | `authGuard` |
| `/tasks/:id/edit` | `TaskFormComponent` | `authGuard` |
| `**` | redirects to `/tasks` | — |

Every component is lazy-loaded with `loadComponent`, so each screen is its own
chunk.

## Components

### `App` (shell)

Renders the header with the signed-in user's name and a sign-out button, then
the `<router-outlet />`. The header is hidden while nobody is signed in.

### `LoginComponent`

Reactive form pre-filled with the seeded demo credentials, so the sample is one
click away from being usable. Shows an inline error on `401` and navigates to
`/tasks` on success.

### `TaskListComponent`

Loads the tasks on init and keeps them in a `signal<Task[]>`.

- **Finish** — only rendered for tasks that are not done; calls
  `PATCH /finish` and swaps the updated task into the list.
- **Edit** — a `routerLink` to `/tasks/:id/edit`.
- **Delete** — does *not* delete. It sets `pendingDeletion`, which renders
  `ConfirmDialogComponent`. The `DELETE` request is only sent from
  `confirmDelete()`, after the user accepts.

Done tasks get a struck-through title, and the status badge is colour-coded.

### `TaskFormComponent`

One component for both create and edit; `isEdit()` is a computed signal over the
`id` input. In edit mode it loads the task on init and fills the form, slicing
the ISO date down to `yyyy-MM-dd` for the native date input. On submit it maps
the form back to a `TaskPayload` and calls create or update accordingly.

### `ConfirmDialogComponent`

Presentational only: `title`, `message`, `confirmLabel` and `cancelLabel` inputs,
`confirmed` and `cancelled` outputs. It owns no logic, which is why the delete
flow is testable in isolation.

## Services

### `AuthService`

Holds the current user in a signal, exposes `currentUser` (read-only) and
`isLoggedIn` (computed), and mirrors the user into `localStorage` under
`taskmanager.user` so a reload keeps you signed in. Corrupted storage is
discarded rather than thrown.

### `TaskService`

One method per endpoint (`list`, `getById`, `create`, `update`, `finish`,
`remove`). All URLs are relative, so the same bundle works behind the dev proxy
and behind nginx.

## Guard

`authGuard` returns `true` when a user is present, otherwise a `UrlTree` for
`/login` — a redirect rather than a bare `false`, so the user lands somewhere
useful.

## Styling

Plain CSS. A handful of custom properties in `src/styles.css`
(`--surface`, `--border`, `--muted`, `--accent`, `--danger`) are reused by the
component stylesheets, which are otherwise scoped per component.

## Test hooks

Elements that tests assert on carry `data-testid` attributes — `email`,
`password`, `login-submit`, `new-task`, `task-title`, `task-status`,
`finish-task`, `edit-task`, `delete-task`, `confirm-dialog`, `confirm-accept`,
`confirm-cancel`, `save-task`, `cancel-task`, and so on. Keep them when
refactoring templates; both the Vitest and Playwright suites depend on them.
