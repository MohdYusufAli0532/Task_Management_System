# Task Management System

A full-stack Task Management application I built to demonstrate my skills with .NET Core Web API, Angular, and SQL Server. It follows a clean layered architecture on the backend and uses reactive forms on the frontend.

---

## What It Does

This is a simple but fully functional To-Do app where you can:

- View all your tasks in a clean table
- Add new tasks with a title and description
- Edit existing tasks
- Delete tasks you no longer need
- Toggle a task between **Completed** and **Pending** status

---

## Tech Stack

| Layer     | Technology                              |
|-----------|-----------------------------------------|
| Backend   | ASP.NET Core Web API (.NET 6)           |
| Frontend  | Angular 15 with Reactive Forms          |
| Database  | SQL Server (LocalDB / SQLEXPRESS)       |
| ORM       | Entity Framework Core                   |
| Styling   | Bootstrap 5                             |
| Bonus     | ASP.NET Core MVC Razor View (optional)  |

---

## Project Structure

```
Task Management System/
├── TaskManagement.Api/        # Backend Web API
│   ├── Controllers/           # API endpoints
│   ├── Models/                # Database entities
│   ├── DTOs/                  # Data transfer objects
│   ├── Services/              # Business logic layer
│   ├── Repositories/          # Data access layer
│   ├── Data/                  # EF Core DbContext
│   └── Program.cs             # App configuration & DI setup
│
├── TaskManagement.Ui/         # Angular frontend
│   └── src/app/
│       ├── components/        # task-list, task-form
│       ├── services/          # API calls via HttpClient
│       └── models/            # TypeScript interfaces
│
├── TaskManagement.Mvc/        # Bonus MVC client (Razor views)
│   ├── Controllers/
│   └── Views/Tasks/
│
└── README.md
```

---

## API Endpoints

| Method | Endpoint            | Description         |
|--------|---------------------|---------------------|
| GET    | `/api/tasks`        | Get all tasks       |
| GET    | `/api/tasks/{id}`   | Get a single task   |
| POST   | `/api/tasks`        | Create a new task   |
| PUT    | `/api/tasks/{id}`   | Update a task       |
| DELETE | `/api/tasks/{id}`   | Delete a task       |

---

## How It Works (Request Flow)

Here is what happens when you, say, create a new task from the Angular app:

1. You fill in the form and hit "Save Task"
2. Angular's `TaskService` sends a `POST` request to the API
3. The `TasksController` receives the request and passes the DTO to the `TaskService`
4. The service maps the DTO into a `TaskItem` entity and hands it to the `TaskRepository`
5. The repository uses Entity Framework to insert the record into SQL Server
6. The saved task flows back as a `TaskItemDto` response to the frontend

Each layer has a clear responsibility — Controllers handle HTTP, Services handle logic, Repositories handle data. This keeps things clean and testable.

---

## Why Each Layer Exists

- **Controllers** — Keep them thin. They just receive requests and return responses.
- **Services** — All your business rules live here. If the logic changes, you only touch one place.
- **Repositories** — Abstracts away the database. If you switch from SQL Server to PostgreSQL, only this layer changes.
- **DTOs** — Prevents exposing your database models directly to the client. Also helps with validation.
- **DbContext** — Entity Framework's way of talking to the database.

---

## How Angular Talks to the API

- The Angular app uses `HttpClientModule` to make HTTP calls
- All API calls go through `TaskService` (a single injectable service)
- `RxJS Observables` handle the async data flow
- CORS is configured on the backend to allow requests from `http://localhost:4200`

---

## How to Run

### Prerequisites

- .NET 6 SDK (or .NET 10 — both work)
- Node.js (v16+)
- Angular CLI (`npm install -g @angular/cli`)

### 1. Start the Backend API

```bash
cd TaskManagement.Api
dotnet run
```

The API will start on `https://localhost:7137`. You can check Swagger at `https://localhost:7137/swagger`.

The database gets auto-created on the first run with some sample data — no migrations needed.

### 2. Start the Angular Frontend

```bash
cd TaskManagement.Ui
npm install
ng serve --open
```

This opens the app at `http://localhost:4200`. Make sure the API is already running before you start the frontend.

### 3. Start the MVC App (Optional)

```bash
cd TaskManagement.Mvc
dotnet run
```

Navigate to the `/Tasks` page to see a server-rendered task list that pulls data from the API.

---

## Screenshots

The app shows a clean task list with toggle switches, edit/delete buttons, and a create task form with validation.

---

## Key Features Implemented

- Full async/await pattern across all layers
- Repository pattern with dependency injection
- DTO-based request/response models
- Data annotation validation on DTOs
- CORS configuration for Angular
- Seed data via EF Core's `OnModelCreating`
- Reactive forms with client-side validation in Angular
- Routing with lazy navigation between list and form views
- Bootstrap 5 for responsive UI

---

## Author

**Mohd Yusuf Ali**

Built as a demonstration of full-stack development skills with .NET and Angular.
