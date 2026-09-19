# Project structure mockup

A visual of how the repository is laid out and how a request travels through it.
The rendered diagram lives in [project-structure.svg](project-structure.svg).

![Project structure](project-structure.svg)

## Folder tree

```text
todo-gen-ai-sample/
├── CLAUDE.md                     AI directives (the "never do this" list)
├── README.md                     Quick start
├── docker-compose.yml            backend + frontend + SQLite volume
│
├── backend/                      .NET 10 Web API
│   ├── TaskManager.slnx
│   ├── Dockerfile
│   ├── src/TaskManager.Api/
│   │   ├── Program.cs            DI wiring, CORS, seeding, /health
│   │   ├── Controllers/          TasksController, UsersController
│   │   ├── Services/             ITaskService/TaskService, IUserService/UserService
│   │   ├── Repositories/         ITaskRepository/TaskRepository, IUserRepository/UserRepository
│   │   ├── Data/                 AppDbContext, DatabaseSeeder
│   │   ├── Models/               TaskItem, User, TaskItemStatus
│   │   ├── Dtos/                 TaskDtos, UserDtos
│   │   └── appsettings.json      SQLite connection string
│   └── tests/TaskManager.Tests/
│       ├── Unit/                 TaskService, UserService, TaskRepository, DatabaseSeeder
│       └── Integration/          ApiFactory + TasksEndpointsTests
│
├── frontend/                     Angular (standalone components)
│   ├── Dockerfile
│   ├── nginx.conf                serves the bundle and proxies /api
│   ├── proxy.conf.mjs            ng serve → API proxy
│   └── src/app/
│       ├── app.ts|html|css       shell: header + <router-outlet>
│       ├── app.routes.ts         /login, /tasks, /tasks/new, /tasks/:id/edit
│       ├── app.config.ts         router + HttpClient providers
│       ├── core/
│       │   ├── models/           task.model.ts, user.model.ts
│       │   ├── services/         auth.service.ts, task.service.ts
│       │   └── guards/           auth.guard.ts
│       ├── features/
│       │   ├── login/            LoginComponent
│       │   └── tasks/
│       │       ├── task-list/    TaskListComponent
│       │       └── task-form/    TaskFormComponent (create + edit)
│       └── shared/
│           └── confirm-dialog/   ConfirmDialogComponent
│
├── e2e/                          Playwright
│   ├── playwright.config.ts      boots the API and the dev server
│   └── tests/                    auth, tasks, delete-task
│
└── docs/                         this folder
```

Every `*.ts` under `frontend/src/app` has a sibling `*.spec.ts`, and every class
under `backend/src` is covered from `backend/tests`.

## Request flow

```text
Browser
  │  click "Delete" → confirm dialog → confirm
  ▼
TaskListComponent ──► TaskService (Angular) ──► DELETE /api/tasks/42
                                                      │
                          nginx (Docker) / ng serve proxy (dev)
                                                      ▼
                                              TasksController
                                                      │
                                                 ITaskService
                                                      │
                                               ITaskRepository
                                                      │
                                              AppDbContext (EF Core)
                                                      ▼
                                                 taskmanager.db
```

## Layers at a glance

| Layer | Rule |
| --- | --- |
| Controller | HTTP only: model binding, status codes. Never touches `AppDbContext`. |
| Service | Business rules. Takes and returns DTOs, never entities. |
| Repository | EF Core queries. Knows nothing about HTTP. |
| `AppDbContext` | Mapping and the SQLite connection. |
