# Task Management CRUD Application

Act as a Full Stack Developer, and your task is to write a CRUD application for a task management system. This is just a sample project, not a production-ready application, so make it as simple as possible.
At the end of it, create a simple mockup showing the project structure and save it on the docs folder of the project

## Project Stack and Structure

- You should build this application using **.NET 10**, **Angular**, and **SQLite**.
- You can build the project using a **Controller -> Service -> Repository** structure.

## Models

- **Task** has a title, description, status, and due_date.
- **User** has a name, email, password, and tasks.

## Must-Haves

- Unit tests for the backend and frontend.
- End-to-end tests.
- Use standalone components on the frontend.
- The deployment should be prepared for Docker.
- You should not create an authentication mechanism; just create a default user with an email and password.
- Database implementation and integration should be simple.
- Document everything that you build.

## AI Directives

Consider adding the following to the project AI directives as things you should never do:

- Create new code without tests.
- Merge directly into `main` without opening a PR.
- Never delete or change anything outside this repository.
- Never change business logic without asking first.

## Use Cases

- Users can log in.
- Users can create, delete, update, and finish tasks.
- Users should be prompted to confirm whether they really want to delete a task after clicking the delete button.

