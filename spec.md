# TaskCo — CLAUDE.md

> Architecture and convention reference. No implementation code lives here.
> Every developer (human or AI agent) must read this before touching the codebase.
> Do not add features that appear in the Out-of-Scope section — update this document first.

---

## 1. Solution Structure

Exact folder tree. Every placeholder file must be created at the path shown.

```
TaskCo/
├── TaskCo.sln
├── CLAUDE.md
│
├── TaskCo.Domain/
│   ├── TaskCo.Domain.csproj
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Project.cs
│   │   └── TaskItem.cs
│   ├── Enums/
│   │   └── TaskPhase.cs
│   └── Interfaces/
│       ├── IUserRepository.cs
│       ├── IProjectRepository.cs
│       └── ITaskRepository.cs
│
├── TaskCo.Application/
│   ├── TaskCo.Application.csproj
│   ├── AssemblyMarker.cs
│   ├── Common/
│   │   └── ApiResponse.cs
│   ├── DTOs/
│   │   ├── Auth/
│   │   │   ├── RegisterRequest.cs
│   │   │   ├── LoginRequest.cs
│   │   │   └── AuthResponse.cs
│   │   ├── Projects/
│   │   │   ├── CreateProjectRequest.cs
│   │   │   └── ProjectResponse.cs
│   │   └── Tasks/
│   │       ├── CreateTaskRequest.cs
│   │       ├── UpdateTaskRequest.cs
│   │       ├── PatchPhaseRequest.cs
│   │       └── TaskResponse.cs
│   ├── Services/
│   │   ├── IAuthService.cs
│   │   ├── IProjectService.cs
│   │   └── ITaskService.cs
│   └── Validators/
│       ├── Auth/
│       │   ├── RegisterRequestValidator.cs
│       │   └── LoginRequestValidator.cs
│       ├── Projects/
│       │   └── CreateProjectRequestValidator.cs
│       └── Tasks/
│           ├── CreateTaskRequestValidator.cs
│           ├── UpdateTaskRequestValidator.cs
│           └── PatchPhaseRequestValidator.cs
│
├── TaskCo.Infrastructure/
│   ├── TaskCo.Infrastructure.csproj
│   ├── Data/
│   │   ├── TaskCoDbContext.cs
│   │   ├── Configurations/
│   │   │   ├── UserConfiguration.cs
│   │   │   ├── ProjectConfiguration.cs
│   │   │   └── TaskItemConfiguration.cs
│   │   └── Migrations/
│   │       └── (EF Core migration files — generated, do not hand-edit)
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   ├── ProjectRepository.cs
│   │   └── TaskRepository.cs
│   └── Services/
│       ├── AuthService.cs
│       ├── ProjectService.cs
│       ├── TaskService.cs
│       └── JwtTokenService.cs
│
├── TaskCo.WebAPI/
│   ├── TaskCo.WebAPI.csproj
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── ProjectsController.cs
│   │   └── TasksController.cs
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs
│   └── Program.cs
│
├── TaskCo.Web/
│   ├── TaskCo.Web.csproj
│   ├── Pages/
│   │   ├── Auth/
│   │   │   ├── Login.cshtml
│   │   │   ├── Login.cshtml.cs
│   │   │   ├── Register.cshtml
│   │   │   └── Register.cshtml.cs
│   │   ├── Projects/
│   │   │   ├── Index.cshtml
│   │   │   ├── Index.cshtml.cs
│   │   │   ├── Detail.cshtml
│   │   │   └── Detail.cshtml.cs
│   │   └── Tasks/
│   │       ├── Board.cshtml
│   │       └── Board.cshtml.cs
│   └── Program.cs
│
└── TaskCo.Tests/
    ├── TaskCo.Tests.csproj
    ├── Services/
    │   ├── AuthServiceTests.cs
    │   ├── ProjectServiceTests.cs
    │   └── TaskServiceTests.cs
    ├── Repositories/
    │   ├── ProjectRepositoryTests.cs
    │   └── TaskRepositoryTests.cs
    ├── Controllers/
    │   ├── AuthControllerTests.cs
    │   ├── ProjectsControllerTests.cs
    │   └── TasksControllerTests.cs
    └── Helpers/
        ├── TestDataFactory.cs
        └── TestJwtFactory.cs
```

### Dependency Graph (enforce strictly — no exceptions)

```
TaskCo.Domain          → (nothing)
TaskCo.Application     → TaskCo.Domain
TaskCo.Infrastructure  → TaskCo.Domain, TaskCo.Application
TaskCo.WebAPI          → TaskCo.Application, TaskCo.Infrastructure
TaskCo.Web             → (nothing in back-end layers — calls API over HTTP only)
TaskCo.Tests           → TaskCo.Domain, TaskCo.Application, TaskCo.Infrastructure, TaskCo.WebAPI
```

---

## 2. Naming Conventions

One rule per item. No alternatives.

### C# Identifiers

| Item | Rule | Example |
|------|------|---------|
| Namespace | `TaskCo.<Layer>.<SubFolder>` | `TaskCo.Application.Services` |
| Public class | PascalCase | `ProjectService`, `UserRepository` |
| Interface | `I` prefix + PascalCase | `IProjectService`, `ITaskRepository` |
| Private field | `_camelCase` (underscore prefix) | `_projectRepository`, `_dbContext` |
| Constructor/method parameter | camelCase | `ownerId`, `projectId`, `request` |
| Local variable | camelCase | `project`, `taskItem`, `token` |
| Constant | `static readonly` field, PascalCase, grouped in a static class | `ErrorCodes.ValidationError` |
| Async method | Must end in `Async` — no exceptions | `GetProjectAsync`, `CreateTaskAsync` |
| Enum member | PascalCase | `TaskPhase.Todo`, `TaskPhase.InProgress`, `TaskPhase.Done` |

### The TaskItem vs System.Threading.Tasks.Task Conflict

**Rule:** The domain entity is **always** named `TaskItem` — never `Task`. This is a hard naming requirement that resolves the conflict permanently without using `using` aliases or fully-qualified names.

- Use `TaskItem` everywhere: entity class, `DbSet<TaskItem>`, repository interfaces, service method parameters, DTOs.
- `System.Threading.Tasks.Task` (the async return type) is used normally by its short name `Task<T>` in async method signatures — it never conflicts because no entity named `Task` exists anywhere in this codebase.
- If a future developer creates a class named `Task`, this rule requires renaming it to `TaskItem` or another unambiguous name.

### EF Core / SQL

| Item | Rule | Example |
|------|------|---------|
| Table name | Singular, PascalCase, set explicitly via `.ToTable()` | `User`, `Project`, `TaskItem` |
| Primary key property | `Id` of type `Guid` on every entity | `public Guid Id { get; set; }` |
| Foreign key property | `{NavigationName}Id` | `OwnerId`, `ProjectId` |
| Navigation property | Singular noun matching the related entity class | `Owner` (type `User`), `Project` (type `Project`) |
| `DbSet` property | Plural PascalCase on `TaskCoDbContext` | `Users`, `Projects`, `TaskItems` |

### API / HTTP

| Item | Rule | Example |
|------|------|---------|
| Controller class | `{PluralResource}Controller` | `ProjectsController`, `TasksController` |
| Auth controller exception | Singular `AuthController` — auth is not a resource | `AuthController` |
| Action method | PascalCase verb + noun matching intent | `CreateProject`, `GetProjects`, `UpdateTask`, `PatchPhase` |
| Route template | Lowercase, plural nouns, versioned at `v1` | `api/v1/projects/{id}` |
| Request DTO suffix | `Request` | `CreateProjectRequest`, `PatchPhaseRequest` |
| Response DTO suffix | `Response` | `ProjectResponse`, `TaskResponse`, `AuthResponse` |

### Files

- One class per file — always, no exceptions.
- File name must exactly match the public class name it contains: `ProjectService.cs` contains `ProjectService`.

---

## 3. Data Model

### PK Generation Rule

All primary keys are **application-generated**. Every service assigns `Id = Guid.NewGuid()` before passing the entity to the repository. `HasDefaultValueSql("NEWID()")` is **not used**. Reason: keeps domain logic independent of SQL Server and makes unit tests deterministic — test code controls the Guid values.

### Navigation Properties

All three entities include navigation properties. They are **non-virtual** (lazy loading is disabled — `UseLazyLoadingProxies()` is never called). Load related data explicitly with `.Include()` only when needed. Reason: prevents accidental N+1 queries from unconfigured lazy loading.

### Entities

#### `TaskCo.Domain/Entities/User.cs`

| Property | Type | Constraint |
|----------|------|-----------|
| `Id` | `Guid` | PK |
| `Email` | `string` | Required, max 256, unique index |
| `PasswordHash` | `string` | Required, never included in any DTO |
| `CreatedAt` | `DateTime` | UTC, set by service on insert |

Navigation: `ICollection<Project> Projects`

#### `TaskCo.Domain/Entities/Project.cs`

| Property | Type | Constraint |
|----------|------|-----------|
| `Id` | `Guid` | PK |
| `OwnerId` | `Guid` | FK → `User.Id`, required |
| `Name` | `string` | Required, max 100 |
| `CreatedAt` | `DateTime` | UTC, set by service on insert |

Navigations: `User Owner`, `ICollection<TaskItem> TaskItems`

#### `TaskCo.Domain/Entities/TaskItem.cs`

| Property | Type | Constraint |
|----------|------|-----------|
| `Id` | `Guid` | PK |
| `ProjectId` | `Guid` | FK → `Project.Id`, required |
| `Title` | `string` | Required, max 200 |
| `Description` | `string?` | Optional, max 2000 |
| `Phase` | `TaskPhase` | Required, default `TaskPhase.Todo` |
| `DueDate` | `DateTime?` | Optional, UTC |
| `CreatedAt` | `DateTime` | UTC, set by service on insert |

Navigation: `Project Project`

#### `TaskCo.Domain/Enums/TaskPhase.cs`

```
Todo = 0
InProgress = 1
Done = 2
```

Stored as integer in the database (EF Core default for enums).

### EF Core Configurations (`TaskCo.Infrastructure/Data/Configurations/`)

One `IEntityTypeConfiguration<T>` class per entity. Applied in `TaskCoDbContext.OnModelCreating` via `modelBuilder.ApplyConfigurationsFromAssembly(...)`. Configurations enforce: table names, max lengths, required constraints, unique indexes, cascade delete behavior (cascade delete on Project → TaskItems; restrict delete on User if Projects exist — add a check in the service before deleting).

---

## 4. Response Envelope

### Location

`TaskCo.Application/Common/ApiResponse.cs`

Reason: Application layer owns the contract shape. WebAPI uses it; Infrastructure and Domain do not reference it.

### JSON Shape

Every API response is one of exactly two shapes — no raw object returns from controllers.

**Success:**
```json
{ "data": { ... } }
{ "data": [ ... ] }
{ "data": null }
```

**Failure:**
```json
{
  "error": {
    "message": "Human-readable description",
    "code": "MACHINE_READABLE_CODE"
  }
}
```

### C# Class Shape (`ApiResponse<T>`)

Two static factory methods, no public constructor. Properties serialized as camelCase via the global `JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase` configured in `Program.cs`.

- `ApiResponse<T>.Success(T data)` — populates `Data`, leaves `Error` null.
- `ApiResponse<T>.Fail(string message, string code)` — populates `Error`, leaves `Data` at default.
- `ApiError` is a record with `string Message` and `string Code`.

For void/delete operations: return `ApiResponse<object?>.Success(null)` with HTTP 200. No 204 responses — an empty body breaks the envelope contract.

### Error Codes (exhaustive list)

| Code | HTTP Status | When |
|------|-------------|------|
| `VALIDATION_ERROR` | 400 | FluentValidation failure; `message` contains the first validation failure text |
| `NOT_FOUND` | 404 | Resource does not exist or caller is not the owner |
| `UNAUTHORIZED` | 401 | Missing or invalid JWT |
| `FORBIDDEN` | 403 | Valid JWT but the caller does not own the resource |
| `CONFLICT` | 409 | Duplicate resource (e.g., email already registered) |
| `INTERNAL_ERROR` | 500 | Unhandled exception; never include stack trace in response |

### FluentValidation + Envelope Integration

FluentValidation's auto-validation hooks into `ModelState`. The default `InvalidModelStateResponseFactory` returns `ProblemDetails` (built-in ASP.NET Core behavior), which violates the envelope contract. Override it in `Program.cs`:

```
services.Configure<ApiBehaviorOptions>(options =>
    options.InvalidModelStateResponseFactory = context =>
    {
        var firstError = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault() ?? "Validation failed.";
        var result = ApiResponse<object?>.Fail(firstError, "VALIDATION_ERROR");
        return new BadRequestObjectResult(result);
    });
```

This is the single enforcement point — controllers never call `.Validate()` manually.

### Exception Middleware

`TaskCo.WebAPI/Middleware/ExceptionMiddleware.cs` is registered as the first middleware in `Program.cs`. It catches all unhandled exceptions, logs them, and writes:

```json
{ "error": { "message": "An unexpected error occurred.", "code": "INTERNAL_ERROR" } }
```

with HTTP 500. Stack traces are never sent to the client.

---

## 5. Owner Isolation Rule

**Rule name:** Owner Isolation Rule  
**Scope:** All queries against `Projects` and `TaskItems`.

### The Rule

1. Every `IProjectRepository` and `ITaskRepository` method that returns data **must** accept `Guid ownerId` as a parameter.
2. No EF Core LINQ query against `Projects` or `TaskItems` may omit a `WHERE` clause that filters to the owner:
   - For `Project` entities: `.Where(p => p.OwnerId == ownerId)`
   - For `TaskItem` entities (which don't have `OwnerId` directly): `.Where(t => t.Project.OwnerId == ownerId)`
3. The `ownerId` is always extracted from the JWT claim inside the **controller** using `User.FindFirstValue(ClaimTypes.NameIdentifier)`. It is then parsed to `Guid` and passed down.
4. **Services** receive `ownerId` as a plain `Guid` parameter. Services never reference `IHttpContextAccessor` or `HttpContext`. Services are pure business logic.
5. **Request DTOs** never contain an `OwnerId` field. If a caller sends one, it is ignored by the model binder (the DTO simply does not have the property).

### Enforcement Points (in order)

```
HTTP Request
    → JwtBearer middleware validates token
    → Controller extracts ownerId from claim
    → Controller passes ownerId to service method parameter
    → Service passes ownerId to repository method parameter
    → Repository applies WHERE OwnerId = @ownerId in every query
```

### NOT FOUND vs FORBIDDEN

When a resource exists but the caller is not the owner, return `404 NOT_FOUND` (not `403 FORBIDDEN`). Reason: confirming that a resource exists at a given ID is itself an information leak. The repository returns `null` for both "does not exist" and "exists but wrong owner" — the service and controller treat both as not found.

---

## 6. API Surface

Exactly these 11 endpoints. No others. If a new endpoint is needed, update CLAUDE.md first.

| Method | Route | Auth | Action Method | Controller |
|--------|-------|------|---------------|------------|
| `POST` | `/api/v1/auth/register` | None | `Register` | `AuthController` |
| `POST` | `/api/v1/auth/login` | None | `Login` | `AuthController` |
| `POST` | `/api/v1/projects` | Bearer | `CreateProject` | `ProjectsController` |
| `GET` | `/api/v1/projects` | Bearer | `GetProjects` | `ProjectsController` |
| `GET` | `/api/v1/projects/{id}` | Bearer | `GetProject` | `ProjectsController` |
| `DELETE` | `/api/v1/projects/{id}` | Bearer | `DeleteProject` | `ProjectsController` |
| `POST` | `/api/v1/projects/{projectId}/tasks` | Bearer | `CreateTask` | `ProjectsController` |
| `GET` | `/api/v1/projects/{projectId}/tasks` | Bearer | `GetTasks` | `ProjectsController` |
| `GET` | `/api/v1/tasks/{id}` | Bearer | `GetTask` | `TasksController` |
| `PUT` | `/api/v1/tasks/{id}` | Bearer | `UpdateTask` | `TasksController` |
| `PATCH` | `/api/v1/tasks/{id}/phase` | Bearer | `PatchPhase` | `TasksController` |

Note: task creation and task listing are nested under `ProjectsController` because the route nests under `/projects/{projectId}/`. `TasksController` handles only direct task access by `id`.

---

## 7. FluentValidation Strategy

### Registration

In `Program.cs` (WebAPI):
```
services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
services.AddFluentValidationAutoValidation();
```

`ApplicationAssemblyMarker` is an empty class in `TaskCo.Application/AssemblyMarker.cs` used solely for assembly scanning.

### Validator Location

All validators in `TaskCo.Application/Validators/` mirroring the DTO subfolder structure. One validator class per request DTO.

### Example Validator Rules (names and rules only — no code)

**`RegisterRequestValidator`** (`TaskCo.Application/Validators/Auth/RegisterRequestValidator.cs`):
- `Email`: not empty, must be a valid email address format, max 256 characters
- `Password`: not empty, minimum 8 characters, maximum 100 characters

**`CreateProjectRequestValidator`** (`TaskCo.Application/Validators/Projects/CreateProjectRequestValidator.cs`):
- `Name`: not empty, not whitespace-only, max 100 characters

**`CreateTaskRequestValidator`** (`TaskCo.Application/Validators/Tasks/CreateTaskRequestValidator.cs`):
- `Title`: not empty, not whitespace-only, max 200 characters
- `Description`: optional; when provided, max 2000 characters
- `Phase`: must be a valid `TaskPhase` enum value
- `DueDate`: optional; when provided, must be a future UTC date

**`UpdateTaskRequestValidator`** (`TaskCo.Application/Validators/Tasks/UpdateTaskRequestValidator.cs`):
- Same rules as `CreateTaskRequestValidator` (full update — all fields required)

**`PatchPhaseRequestValidator`** (`TaskCo.Application/Validators/Tasks/PatchPhaseRequestValidator.cs`):
- `Phase`: required, must be a valid `TaskPhase` enum value

**`LoginRequestValidator`** (`TaskCo.Application/Validators/Auth/LoginRequestValidator.cs`):
- `Email`: not empty, valid email format
- `Password`: not empty

### On Failure

Auto-validation intercepts before the controller action runs. `InvalidModelStateResponseFactory` (see §4) converts the first validation error to `400 { "error": { "message": "...", "code": "VALIDATION_ERROR" } }`.

---

## 8. Build Order

Bottom-up. Never reference a layer before it is built. Each step lists exact files and dotnet CLI commands.

---

### Step 1 — Solution Scaffold

**Files created:**
- `TaskCo.sln`
- `TaskCo.Domain/TaskCo.Domain.csproj`
- `TaskCo.Application/TaskCo.Application.csproj`
- `TaskCo.Infrastructure/TaskCo.Infrastructure.csproj`
- `TaskCo.WebAPI/TaskCo.WebAPI.csproj` + `Program.cs`
- `TaskCo.Web/TaskCo.Web.csproj` + `Program.cs`
- `TaskCo.Tests/TaskCo.Tests.csproj`

**Commands:**
```bash
dotnet new sln -n TaskCo
dotnet new classlib -n TaskCo.Domain --framework net8.0
dotnet new classlib -n TaskCo.Application --framework net8.0
dotnet new classlib -n TaskCo.Infrastructure --framework net8.0
dotnet new webapi -n TaskCo.WebAPI --framework net8.0
dotnet new web -n TaskCo.Web --framework net8.0
dotnet new xunit -n TaskCo.Tests --framework net8.0

dotnet sln add TaskCo.Domain/TaskCo.Domain.csproj
dotnet sln add TaskCo.Application/TaskCo.Application.csproj
dotnet sln add TaskCo.Infrastructure/TaskCo.Infrastructure.csproj
dotnet sln add TaskCo.WebAPI/TaskCo.WebAPI.csproj
dotnet sln add TaskCo.Web/TaskCo.Web.csproj
dotnet sln add TaskCo.Tests/TaskCo.Tests.csproj

# Project references
dotnet add TaskCo.Application reference TaskCo.Domain
dotnet add TaskCo.Infrastructure reference TaskCo.Domain
dotnet add TaskCo.Infrastructure reference TaskCo.Application
dotnet add TaskCo.WebAPI reference TaskCo.Application
dotnet add TaskCo.WebAPI reference TaskCo.Infrastructure
dotnet add TaskCo.Tests reference TaskCo.Domain
dotnet add TaskCo.Tests reference TaskCo.Application
dotnet add TaskCo.Tests reference TaskCo.Infrastructure
dotnet add TaskCo.Tests reference TaskCo.WebAPI

# NuGet packages — Infrastructure
dotnet add TaskCo.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add TaskCo.Infrastructure package Microsoft.EntityFrameworkCore.Tools
dotnet add TaskCo.Infrastructure package Microsoft.AspNetCore.Identity.Core
dotnet add TaskCo.Infrastructure package Microsoft.IdentityModel.Tokens
dotnet add TaskCo.Infrastructure package System.IdentityModel.Tokens.Jwt

# NuGet packages — Application
dotnet add TaskCo.Application package FluentValidation

# NuGet packages — WebAPI
dotnet add TaskCo.WebAPI package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add TaskCo.WebAPI package FluentValidation.AspNetCore

# NuGet packages — Tests
dotnet add TaskCo.Tests package Moq
dotnet add TaskCo.Tests package Microsoft.EntityFrameworkCore.InMemory
dotnet add TaskCo.Tests package Microsoft.AspNetCore.Mvc.Testing
```

---

### Step 2 — Domain Layer

**Files created:**
- `TaskCo.Domain/Entities/User.cs`
- `TaskCo.Domain/Entities/Project.cs`
- `TaskCo.Domain/Entities/TaskItem.cs`
- `TaskCo.Domain/Enums/TaskPhase.cs`
- `TaskCo.Domain/Interfaces/IUserRepository.cs`
- `TaskCo.Domain/Interfaces/IProjectRepository.cs`
- `TaskCo.Domain/Interfaces/ITaskRepository.cs`

Repository interfaces define all data access signatures. `IProjectRepository` and `ITaskRepository` include `ownerId` on every query method (Owner Isolation Rule).

---

### Step 3 — Application Layer

**Files created:**
- `TaskCo.Application/AssemblyMarker.cs`
- `TaskCo.Application/Common/ApiResponse.cs`
- `TaskCo.Application/DTOs/Auth/RegisterRequest.cs`
- `TaskCo.Application/DTOs/Auth/LoginRequest.cs`
- `TaskCo.Application/DTOs/Auth/AuthResponse.cs`
- `TaskCo.Application/DTOs/Projects/CreateProjectRequest.cs`
- `TaskCo.Application/DTOs/Projects/ProjectResponse.cs`
- `TaskCo.Application/DTOs/Tasks/CreateTaskRequest.cs`
- `TaskCo.Application/DTOs/Tasks/UpdateTaskRequest.cs`
- `TaskCo.Application/DTOs/Tasks/PatchPhaseRequest.cs`
- `TaskCo.Application/DTOs/Tasks/TaskResponse.cs`
- `TaskCo.Application/Services/IAuthService.cs`
- `TaskCo.Application/Services/IProjectService.cs`
- `TaskCo.Application/Services/ITaskService.cs`
- `TaskCo.Application/Validators/Auth/RegisterRequestValidator.cs`
- `TaskCo.Application/Validators/Auth/LoginRequestValidator.cs`
- `TaskCo.Application/Validators/Projects/CreateProjectRequestValidator.cs`
- `TaskCo.Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- `TaskCo.Application/Validators/Tasks/UpdateTaskRequestValidator.cs`
- `TaskCo.Application/Validators/Tasks/PatchPhaseRequestValidator.cs`

---

### Step 4 — Infrastructure Layer

**Files created:**
- `TaskCo.Infrastructure/Data/TaskCoDbContext.cs`
- `TaskCo.Infrastructure/Data/Configurations/UserConfiguration.cs`
- `TaskCo.Infrastructure/Data/Configurations/ProjectConfiguration.cs`
- `TaskCo.Infrastructure/Data/Configurations/TaskItemConfiguration.cs`
- `TaskCo.Infrastructure/Repositories/UserRepository.cs`
- `TaskCo.Infrastructure/Repositories/ProjectRepository.cs`
- `TaskCo.Infrastructure/Repositories/TaskRepository.cs`
- `TaskCo.Infrastructure/Services/JwtTokenService.cs`

**After creating DbContext, add and apply the initial migration:**
```bash
dotnet ef migrations add InitialCreate --project TaskCo.Infrastructure --startup-project TaskCo.WebAPI
dotnet ef database update --project TaskCo.Infrastructure --startup-project TaskCo.WebAPI
```

---

### Step 5 — Auth Endpoints (end-to-end working)

**Files created:**
- `TaskCo.WebAPI/Controllers/AuthController.cs`
- `TaskCo.Infrastructure/Services/AuthService.cs`
- `TaskCo.WebAPI/Middleware/ExceptionMiddleware.cs`
- `TaskCo.WebAPI/Program.cs` (fully wired: DI, JWT, FluentValidation, middleware, CORS)

Verify: `POST /api/v1/auth/register` and `POST /api/v1/auth/login` return the correct envelope. JWT is returned in `AuthResponse.Token`.

---

### Step 6 — Project Endpoints (end-to-end working)

**Files created:**
- `TaskCo.WebAPI/Controllers/ProjectsController.cs` (create, list, get, delete — no task actions yet)
- `TaskCo.Infrastructure/Services/ProjectService.cs`

Verify: all four project endpoints work with a valid Bearer token. Owner isolation enforced (another user's token cannot see or delete your project).

---

### Step 7 — Task Endpoints (end-to-end working)

**Files created:**
- `TaskCo.WebAPI/Controllers/TasksController.cs` (get, update, patch phase)
- Add task creation and task listing actions to `TaskCo.WebAPI/Controllers/ProjectsController.cs`
- `TaskCo.Infrastructure/Services/TaskService.cs`

Verify: all five task endpoints work. `?phase=InProgress` filter works on the list endpoint.

---

### Step 8 — Razor Pages Front-End

**Files created:**
- `TaskCo.Web/Pages/Auth/Login.cshtml` + `Login.cshtml.cs`
- `TaskCo.Web/Pages/Auth/Register.cshtml` + `Register.cshtml.cs`
- `TaskCo.Web/Pages/Projects/Index.cshtml` + `Index.cshtml.cs`
- `TaskCo.Web/Pages/Projects/Detail.cshtml` + `Detail.cshtml.cs`
- `TaskCo.Web/Pages/Tasks/Board.cshtml` + `Board.cshtml.cs`
- `TaskCo.Web/Program.cs` (wires `HttpClient` pointed at the WebAPI base URL; stores JWT in session)

`TaskCo.Web` calls the API over HTTP via typed `HttpClient`. It does not reference any back-end C# layer directly.

---

### Step 9 — Test Project

**Files created:**
- `TaskCo.Tests/Services/AuthServiceTests.cs`
- `TaskCo.Tests/Services/ProjectServiceTests.cs`
- `TaskCo.Tests/Services/TaskServiceTests.cs`
- `TaskCo.Tests/Repositories/ProjectRepositoryTests.cs`
- `TaskCo.Tests/Repositories/TaskRepositoryTests.cs`
- `TaskCo.Tests/Controllers/AuthControllerTests.cs`
- `TaskCo.Tests/Controllers/ProjectsControllerTests.cs`
- `TaskCo.Tests/Controllers/TasksControllerTests.cs`
- `TaskCo.Tests/Helpers/TestDataFactory.cs`
- `TaskCo.Tests/Helpers/TestJwtFactory.cs`

---

## 9. Testing Strategy

### Project References

`TaskCo.Tests` references: `TaskCo.Domain`, `TaskCo.Application`, `TaskCo.Infrastructure`, `TaskCo.WebAPI`.

### Test Class Naming

`{ClassUnderTest}Tests` — e.g., `ProjectServiceTests`, `TaskRepositoryTests`, `ProjectsControllerTests`.

### Test Method Naming

Exact pattern: `{MethodName}_{StateUnderTest}_{ExpectedBehaviour}`

Examples:
- `CreateProjectAsync_WhenNameIsEmpty_ThrowsValidationException`
- `GetProjectAsync_WhenCallerIsNotOwner_ReturnsNull`
- `GetTasks_WithPhaseFilter_ReturnsOnlyMatchingTasks`
- `Register_WithDuplicateEmail_Returns409Conflict`

### What We Test

**1. Service layer — unit tests (`TaskCo.Tests/Services/`)**

- Mock all repository dependencies with **Moq** (`Mock<IProjectRepository>`)
- Test: business logic, owner isolation enforcement in services, correct DTO mapping, error conditions
- No EF Core or database involved

**2. Repository layer — integration tests (`TaskCo.Tests/Repositories/`)**

- Use `Microsoft.EntityFrameworkCore.InMemory` provider
- **Scope: one fresh `TaskCoDbContext` instance per test method** — created with a unique in-memory database name (`Guid.NewGuid().ToString()`) so no data leaks between tests
- Test: actual LINQ queries, that the `WHERE OwnerId = @ownerId` filter works correctly, that `.Include()` loads navigation properties

**3. API controllers — integration tests (`TaskCo.Tests/Controllers/`)**

- Use `WebApplicationFactory<Program>` from `Microsoft.AspNetCore.Mvc.Testing`
- `Program.cs` must end with `public partial class Program {}` to be visible to `WebApplicationFactory`
- Override services in `WithWebHostBuilder`: replace SQL Server DbContext with in-memory, inject test JWT signing key
- `TestJwtFactory` (`TaskCo.Tests/Helpers/TestJwtFactory.cs`) generates valid JWT tokens signed with the test key, allowing tests to simulate authenticated requests
- Test: HTTP status codes, response envelope shape, authorization enforcement, owner isolation at the HTTP layer

### What We Do NOT Test

- DTOs (plain records with no logic)
- FluentValidation validators in isolation
- Razor Pages
- `Program.cs` wiring

### TestDataFactory

`TaskCo.Tests/Helpers/TestDataFactory.cs` is a `static` class with factory methods that produce valid, populated entity and DTO instances. Tests call `TestDataFactory.CreateUser()`, `TestDataFactory.CreateProject(ownerId)`, etc. No test may repeat entity construction inline — always use the factory. This ensures all tests use structurally valid objects and that construction changes propagate automatically.

---

## 10. Out of Scope

The following features are explicitly excluded from this codebase. Do not plan, scaffold, or implement any of these. If a future session adds them without updating CLAUDE.md first, that is a scope violation.

- Admin dashboard or any role-based access control (RBAC)
- Email or SMS notifications of any kind
- File or image attachments
- Real-time updates (SignalR, WebSockets, SSE)
- Comments or activity feeds on tasks or projects
- Sub-tasks or task dependency graphs
- OAuth / social login (Google, GitHub, Microsoft, etc.)
- Soft delete (no `IsDeleted` flag anywhere in the schema)
- Audit log or change history
- Pagination (planned for a future iteration — do not add `page`/`pageSize` parameters now)
- Search or full-text filtering beyond the `?phase=` query parameter
- Recurring tasks or scheduling
- Task assignment to other users (each task belongs to a project which belongs to exactly one owner)
- Export (CSV, PDF, or any other format)
