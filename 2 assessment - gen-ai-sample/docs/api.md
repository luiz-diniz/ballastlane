# API reference

Base URL: `http://localhost:5000` when running the API directly, or `/api` via
the frontend (dev proxy and nginx both forward it).

In development the OpenAPI document is served at `/openapi/v1.json`.

## Types

`status` is an integer:

| Value | Meaning |
| --- | --- |
| `0` | Pending |
| `1` | In progress |
| `2` | Done |

`dueDate` is an ISO-8601 date-time or `null`.

## `GET /health`

Liveness probe used by Docker and the e2e suite.

```json
{ "status": "ok" }
```

## `POST /api/users/login`

Validates the credentials of the seeded user. No token or cookie is issued — the
frontend just keeps the returned `id`.

Request:

```json
{ "email": "demo@taskmanager.local", "password": "demo1234" }
```

`200 OK`:

```json
{ "id": 1, "name": "Demo User", "email": "demo@taskmanager.local" }
```

`401 Unauthorized` when the email is unknown or the password does not match:

```json
{ "message": "Invalid email or password." }
```

`400 Bad Request` when the email is missing or malformed.

## `GET /api/users/{id}`

`200 OK` with the same `UserResponse` shape, `404 Not Found` otherwise. The
password is never returned.

## `GET /api/tasks?userId={id}`

Lists the tasks of one user, ordered by due date with undated tasks last.

`200 OK`:

```json
[
  {
    "id": 2,
    "title": "Plan the sprint",
    "description": "Break the next milestone into small tasks.",
    "status": 1,
    "dueDate": "2026-09-21T00:00:00",
    "userId": 1
  }
]
```

An unknown `userId` returns an empty array, not a 404.

## `GET /api/tasks/{id}`

`200 OK` with a single task, or `404 Not Found`.

## `POST /api/tasks?userId={id}`

Creates a task for that user.

```json
{
  "title": "Buy groceries",
  "description": "Milk, bread and coffee",
  "status": 0,
  "dueDate": "2026-12-24T00:00:00"
}
```

`201 Created` with a `Location` header pointing at the new task, and the created
task as the body. `title` is required and capped at 200 characters;
`description` is optional and capped at 2000. Both are trimmed.

`400 Bad Request` when validation fails.

## `PUT /api/tasks/{id}`

Replaces **every** field — send the whole task, not a patch.

```json
{
  "title": "Buy groceries",
  "description": "Milk, bread, coffee and eggs",
  "status": 1,
  "dueDate": "2026-12-24T00:00:00"
}
```

`200 OK` with the updated task, `404 Not Found` if the id does not exist.

## `PATCH /api/tasks/{id}/finish`

Marks the task as done. No body required.

`200 OK` with the updated task (`status: 2`), or `404 Not Found`.

This is a separate endpoint so "finish" stays a single intent-revealing call
rather than a full update from the client.

## `DELETE /api/tasks/{id}`

`204 No Content` on success, `404 Not Found` if it was already gone.

The confirmation step lives in the UI — the API deletes immediately.

## Example session

```bash
curl -s -X POST http://localhost:5000/api/users/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"demo@taskmanager.local","password":"demo1234"}'

curl -s 'http://localhost:5000/api/tasks?userId=1'

curl -s -X POST 'http://localhost:5000/api/tasks?userId=1' \
  -H 'Content-Type: application/json' \
  -d '{"title":"Write the docs","description":"","status":0,"dueDate":null}'

curl -s -X PATCH http://localhost:5000/api/tasks/4/finish

curl -s -X DELETE http://localhost:5000/api/tasks/4 -o /dev/null -w '%{http_code}\n'
```
