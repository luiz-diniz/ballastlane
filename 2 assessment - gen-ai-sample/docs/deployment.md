# Deployment

## Docker Compose

```bash
docker compose up --build
```

- Frontend: <http://localhost:8080>
- API (direct): <http://localhost:5000>

Sign in with `demo@taskmanager.local` / `demo1234`.

Stop and keep the data:

```bash
docker compose down
```

Stop and wipe the database:

```bash
docker compose down -v
```

## What the images contain

### `backend/Dockerfile`

Multi-stage. `mcr.microsoft.com/dotnet/sdk:10.0` restores and publishes in
Release, then `mcr.microsoft.com/dotnet/aspnet:10.0` runs the result. The
project files are copied before the rest of the source so `dotnet restore` stays
cached across code changes.

The container listens on **8080** (`ASPNETCORE_HTTP_PORTS`) and writes its SQLite
file to `/data`, which compose mounts as the named volume `taskmanager-data`.
The schema and the demo user are created on startup by `DatabaseSeeder`.

### `frontend/Dockerfile`

`node:24-alpine` runs `npm ci && npm run build`, then `nginx:alpine` serves
`dist/frontend/browser`. `nginx.conf` does two things:

- `try_files $uri $uri/ /index.html` so Angular's deep links work on refresh.
- `proxy_pass http://backend:8080` for `/api/` and `/health`, which is why the
  app can use relative URLs and needs no build-time API address.

## Configuration

| Setting | Default | Where |
| --- | --- | --- |
| `ConnectionStrings__Default` | `Data Source=taskmanager.db` | `appsettings.json`, overridden to `/data/taskmanager.db` in Docker |
| `ASPNETCORE_HTTP_PORTS` | `8080` | backend image |
| `ASPNETCORE_ENVIRONMENT` | `Production` in compose | OpenAPI is only mapped in `Development` |
| `API_URL` | `http://localhost:5000` | `frontend/proxy.conf.mjs`, for `ng serve` only |

## Startup order

`frontend` waits on `backend`'s healthcheck (`GET /health`), so nginx never comes
up in front of an API that is still creating its database.

## Not covered

This is a sample deployment. It has no TLS, no reverse proxy in front of nginx,
no image tagging or registry push, and the database is a file on a local volume.
