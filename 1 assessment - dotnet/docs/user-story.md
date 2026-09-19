# User Story

## Context

Readers lose track of what they own, what they are halfway through and what they already finished. Notes apps and spreadsheets are shared, messy and tied to one device. The product is a **personal bookshelf**: a reader signs up, signs in from anywhere, and manages a list of books that belongs only to them.

---

## Main story

> **As** a reader,
> **I want** to keep my own list of books with their reading status,
> **so that** I always know what I own, what I am reading and what I have finished — from any device, without anyone else seeing my shelf.

---

## Story 1 — Create an account

> **As** a new reader, **I want** to create an account with my name, e-mail and password, **so that** my shelf is mine and persists between sessions.

**Acceptance criteria**

- **Given** I am on the sign-up screen, **when** I submit a name, a valid e-mail and a password of at least 8 characters, **then** my account is created and I am signed in automatically, landing on my (empty) shelf.
- **Given** an e-mail is already registered, **when** I try to sign up with it, **then** I get a clear "e-mail already in use" message and no account is created.
- **Given** I type `LUIZ@Example.com`, **when** the account is created, **then** it is stored as `luiz@example.com`, so casing never blocks a future sign-in.
- **Given** any account is created, **then** the password is stored **only** as a BCrypt hash, and no response from the API ever contains the password or the hash.

## Story 2 — Sign in and stay signed in

> **As** a registered reader, **I want** to sign in and remain signed in, **so that** I don't retype my credentials on every visit.

**Acceptance criteria**

- **Given** correct credentials, **when** I sign in, **then** I receive a token valid for 60 minutes and I am taken to my shelf, with my name shown in the header.
- **Given** a wrong password **or** an unregistered e-mail, **when** I sign in, **then** I get the **same** generic "invalid e-mail or password" message — the app never reveals whether an account exists.
- **Given** I reload the page or reopen the browser while my token is valid, **then** I am still signed in.
- **Given** my token has expired, **when** I open the app, **then** I am treated as signed out and sent to the sign-in screen.
- **Given** I am signed in, **when** I click "Sign out", **then** my token is discarded and protected pages are no longer reachable.

## Story 3 — Manage my books

> **As** a signed-in reader, **I want** to add, review, edit and remove books, **so that** my shelf reflects reality.

**Acceptance criteria**

- **Given** I am on my shelf, **when** I add a book with title, author, genre and reading status, **then** it appears in my list immediately.
- **Given** a book is on my shelf, **when** I open it for editing, **then** the form is pre-filled with its current values, and saving updates it.
- **Given** a book is on my shelf, **when** I remove it, **then** I am asked to confirm first, and it disappears after I confirm.
- **Given** I submit a book without a title or without an author, **then** the form blocks it and tells me which field is missing.
- **Given** my shelf is empty, **then** I see an invitation to add my first book instead of a blank page.

## Story 4 — Find things on a growing shelf

> **As** a reader with many books, **I want** to search and filter, **so that** I find a book without scrolling.

**Acceptance criteria**

- **Given** books on my shelf, **when** I type into the search box, **then** the list narrows by title **or** author as I type.
- **Given** books with different statuses, **when** I pick "Want to read", "Reading" or "Read", **then** only those are listed.
- **Given** a filter combination matches nothing, **then** I am told no book matches, not shown an empty page.
- **Given** I am on my shelf, **then** I see a count of total books, books in progress and books finished.

## Story 5 — My shelf is mine

> **As** a reader, **I want** my library to be private, **so that** no other user can read or change my books.

**Acceptance criteria**

- **Given** another reader's book exists, **when** I request, edit or delete it by its id, **then** I get **404 Not Found** — never that book's data, and never a 403 (a 403 would confirm the id exists).
- **Given** I am not signed in, **when** I call any book endpoint, **then** I get **401 Unauthorized**.
- **Given** my session expires while I am using the app, **when** the next request fails with 401, **then** I am signed out and redirected to sign-in rather than left on a broken screen.

## Story 6 — Try it without signing up

> **As** an evaluator, **I want** a ready-made account with data, **so that** I can judge the app in under a minute.

**Acceptance criteria**

- **Given** a fresh database, **when** the API starts, **then** migrations run and a demo reader is seeded with 6 books.
- **Given** the app is restarted, **then** the seed does not duplicate data.
- **Given** I open the sign-in screen, **then** the demo credentials (`demo@userlibrary.com` / `Demo@12345`) are visible on it.

---

## Business rules

| Rule | Where it is enforced |
|---|---|
| A book always belongs to exactly one user | `Book` entity requires a positive `userId` |
| Title is required, max 200 chars | Domain entity + DTO validation + form |
| Author is required, max 150 chars | Domain entity + DTO validation + form |
| Genre and status must be known values | `Enum.IsDefined` in the entity, `EnumDataType` on the DTO |
| E-mail is unique and stored lowercase | Domain normalises; unique index in the database |
| Password is never stored or returned in plain text | `IPasswordHasher` (BCrypt) in Infrastructure |
| Reads are always scoped by user | `IBookRepository` takes `userId` on every read |

## Out of scope

Password reset, e-mail confirmation, refresh tokens, sharing shelves, cover images, pagination, ratings and reviews.
