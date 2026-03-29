# 📝 To-Do List Application

A full-stack task management web application inspired by **Microsoft To Do**, built with **ASP.NET Core**. The app enables users to manage to-do lists and tasks with features like tagging, commenting, collaborative sharing, search, and user authentication — all backed by a clean **3-tier architecture**.

---

## 🏗️ Architecture

The solution follows a **3-tier architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────────────┐
│                      Presentation Tier                              │
│                   TodoListApp.WebApp (MVC)                          │
│         Controllers · Views · Services · Handlers · Filters        │
└──────────────────────────────┬──────────────────────────────────────┘
                               │ REST API (HTTP)
┌──────────────────────────────▼──────────────────────────────────────┐
│                     Application / Logic Tier                        │
│   TodoListApp.WebApi ─── TodoListApp.Services ─── WebApi.Models     │
│     Controllers      │   Business Logic     │      DTOs / Enums     │
│     Middleware        │   Interfaces         │      Validation       │
│                       │   Mappings           │                       │
└──────────────────────────────┬──────────────────────────────────────┘
                               │ Entity Framework Core
┌──────────────────────────────▼──────────────────────────────────────┐
│                          Data Tier                                   │
│   TodoListApp.Todo.DataAccess  │  TodoListApp.Identity.DataAccess   │
│   TodoListDb: Lists, Tasks,    │  UsersDb: ASP.NET Core Identity    │
│   Tags, Comments, Collaborators│  (users, roles, tokens)            │
│   Repositories · Entities      │  Repositories · Entities           │
└─────────────────────────────────────────────────────────────────────┘
```

> Two separate databases are used: **TodoListDb** for business data (to-do lists, tasks, tags, comments) and **UsersDb** for ASP.NET Core Identity data (users, passwords, tokens).

---

## ✅ Implemented Features (User Stories)

All user stories from Epics 1–8 have been implemented. Below is the full backlog with completion status.

| Epic | US | Description | Status |
|---|---|---|:---:|
| **EP01** — To-Do Lists | US01 | View the list of my to-do lists | ✅ |
| | US02 | Add a new to-do list | ✅ |
| | US03 | Delete a to-do list | ✅ |
| | US04 | Edit a to-do list | ✅ |
| **EP02** — Tasks | US05 | View the list of tasks in a to-do list | ✅ |
| | US06 | View the task details page | ✅ |
| | US07 | Add a new to-do task | ✅ |
| | US08 | Delete a to-do task | ✅ |
| | US09 | Edit a to-do task | ✅ |
| | US10 | Highlight tasks that are overdue | ✅ |
| **EP03** — Assigned Tasks | US11 | View a list of tasks assigned to me | ✅ |
| | US12 | Filter tasks in my assigned task list | ✅ |
| | US13 | Sort tasks in my assigned task list | ✅ |
| | US14 | Change the status of a task from the list | ✅ |
| **EP04** — Search | US15 | Search for tasks by title / dates | ✅ |
| | US16 | Highlight overdue tasks on search results | ✅ |
| **EP05** — Tags | US17 | View a list of tags on the task details page | ✅ |
| | US18 | View a list of all tags | ✅ |
| | US19 | View a list of tasks tagged by a specific tag | ✅ |
| | US20 | Add a tag to a task | ✅ |
| | US21 | Remove a tag from a task | ✅ |
| **EP06** — Comments | US22 | View comments on the task details page | ✅ |
| | US23 | Add a new comment to a task | ✅ |
| | US24 | Delete a comment from a task | ✅ |
| | US25 | Edit a comment on a task | ✅ |
| **EP07** — Users | US26 | Sign up (register) | ✅ |
| | US27 | Sign in (login) | ✅ |
| | US28 | Sign out (logout) | ✅ |
| | US29 | Restore password | ✅ |
| **EP08** — Menu | US30 | Application navigation menu | ✅ |

---

## 🚀 Key Technical Highlights

### 🔐 Authentication & Authorization
- **ASP.NET Core Identity** — registration, login, logout, password recovery.
- **JWT + Refresh Token** flow — secure token-based authentication with automatic session renewal.
- **Custom `AuthDelegatingHandler`** on the frontend — intercepts every HTTP request to the API, attaches the Bearer token, and seamlessly refreshes the token on `401 Unauthorized` responses without interrupting the user's workflow.

### 🗄️ Data Access
- **Repository Pattern** — all database operations are abstracted through repository interfaces and implementations (`TodoListApp.Todo.DataAccess`, `TodoListApp.Identity.DataAccess`).
- **Entity Framework Core** — used for ORM with code-first migrations.
- **Two separate `DbContext` instances** — `TodoListDbContext` for business data and a dedicated Identity context for user management.

### ⚙️ Backend Design (WebApi + Services)
- **Service Layer** (`TodoListApp.Services`) — business logic separated from controllers, with clean interfaces (`ITodoListDatabaseService`, `ITodoTaskDatabaseService`, `ITagDatabaseService`, `IAuthService`, `IJwtService`, `IEmailService`).
- **DTO Layer** (`TodoListApp.WebApi.Models`) — dedicated project for Data Transfer Objects, enums, and validation models.
- **Object Mapping** — mapper implementations for converting between entities, DTOs, and view models.
- **Global Error Handling Middleware** — centralized exception handling in the Web API for consistent, meaningful HTTP status codes.
- **Pagination** — implemented on the API side for efficient retrieval of large datasets.
- **Structured Logging** — application-wide logging for tracking state and diagnosing errors.

### 🖥️ Frontend Design (WebApp MVC)
- **ASP.NET Core MVC** with Razor Views organized by feature: `TodoList`, `TodoTask`, `AssignedTask`, `Search`, `Auth`, `Home`.
- **WebApi Service Layer** — dedicated services (`TodoListWebApiService`, `TodoTaskWebApiService`, `AuthWebApiService`) that consume the REST API.
- **Global Exception Handling Filter** — catches and handles errors at the presentation level.
- **Pagination** — UI components for navigating paginated results.

### 🛡️ Code Quality
- **.NET built-in code analysis** enabled across all projects.
- **StyleCop** configured and enforced for consistent code style.

---

## 💻 Tech Stack

| Layer | Technologies |
|---|---|
| **Frontend** | ASP.NET Core MVC, Razor Views, HTML/CSS/JS |
| **Backend API** | ASP.NET Core Web API, C#, .NET |
| **Business Logic** | Service Layer pattern, Repository pattern |
| **Authentication** | ASP.NET Core Identity, JWT Bearer, Refresh Tokens |
| **ORM** | Entity Framework Core (Code-First) |
| **Database** | SQL Server Express LocalDB (2 databases) |
| **Code Quality** | .NET Code Analysis, StyleCop |

---

## 📁 Solution Structure

```
TodoListApp.sln
│
├── TodoListApp.WebApp/              # Presentation tier — ASP.NET Core MVC application
│   ├── Controllers/                 # MVC controllers (TodoList, TodoTask, AssignedTask, Search, Auth, Home)
│   ├── Views/                       # Razor views organized by feature
│   ├── Services/                    # REST API client services
│   ├── Handlers/                    # AuthDelegatingHandler (JWT + refresh token)
│   ├── Filters/                     # Global exception filter
│   └── Models/                      # View models
│
├── TodoListApp.WebApi/              # Application tier — ASP.NET Core Web API
│   ├── Controllers/                 # API controllers (TodoList, TodoTask, Tag, Auth)
│   ├── Middleware/                  # Global error handling middleware
│   └── Helpers/                     # Utility classes
│
├── TodoListApp.Services/            # Business logic layer
│   ├── Interfaces/                  # Service contracts (ITodoListDatabaseService, ITodoTaskDatabaseService, etc.)
│   ├── DatabaseServices/            # Service implementations
│   └── Mappings/                    # Entity ↔ DTO mapping
│
├── TodoListApp.WebApi.Models/       # Shared DTOs & models
│   ├── DTO/                         # Data Transfer Objects
│   ├── Enums/                       # Enumerations (e.g., TaskStatus)
│   └── Validation/                  # Validation attributes
│
├── TodoListApp.Todo.DataAccess/     # Data tier — TodoListDb
│   ├── Entities/                    # EF entities (TodoList, TodoTask, Tag, Comment, Collaborator)
│   ├── Repositories/                # Repository implementations
│   ├── Data/                        # DbContext
│   └── Migrations/                  # EF migrations
│
└── TodoListApp.Identity.DataAccess/ # Data tier — UsersDb (Identity)
    ├── Entities/                    # Identity-related entities
    ├── Repositories/                # Identity repositories
    ├── Data/                        # Identity DbContext
    └── Migrations/                  # EF migrations
```

---

## ⚡ Getting Started

### Prerequisites
- [.NET 6 SDK](https://dotnet.microsoft.com/download) (or the version used in the project)
- [SQL Server Express LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) or SQL Server Express
- Visual Studio 2022 / JetBrains Rider

### Running the Application

1. **Clone the repository**
   ```bash
   git clone https://github.com/Tixon9I/todo-list-app.git
   cd todo-list-app
   ```

2. **Update connection strings** in `appsettings.json` for both `TodoListApp.WebApi` and `TodoListApp.WebApp` projects.

3. **Apply migrations**
   ```bash
   dotnet ef database update --project TodoListApp.Todo.DataAccess --startup-project TodoListApp.WebApi
   dotnet ef database update --project TodoListApp.Identity.DataAccess --startup-project TodoListApp.WebApi
   ```

4. **Run the Web API** (backend)
   ```bash
   dotnet run --project TodoListApp.WebApi
   ```

5. **Run the Web App** (frontend) in a separate terminal
   ```bash
   dotnet run --project TodoListApp.WebApp
   ```

6. Open the browser and navigate to the URL shown in the Web App console output.