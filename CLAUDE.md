# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this project is

TaskCo is a task-management platform: a Web API back-end (`TaskCo.WebAPI`) and a Razor Pages front-end (`TaskCo.Web`) in one .NET 8 solution. Full architecture, naming conventions, API surface, and out-of-scope list are in `spec.md` — read it before making any structural change.

---

## Commands

### Build
```bash
dotnet build TaskCo.sln
```

### Run the API
```bash
dotnet run --project TaskCo.WebAPI
```
API base URL: `https://localhost:7001` (check `TaskCo.WebAPI/Properties/launchSettings.json` for the actual port).

### Run the Razor Pages front-end
```bash
dotnet run --project TaskCo.Web
```

### Database migrations (always target Infrastructure, startup project WebAPI)
```bash
# Create a new migration
dotnet ef migrations add <MigrationName> --project TaskCo.Infrastructure --startup-project TaskCo.WebAPI

# Apply migrations to the database
dotnet ef database update --project TaskCo.Infrastructure --startup-project TaskCo.WebAPI
```
Connection string is in `TaskCo.WebAPI/appsettings.json` → `DefaultConnection` (defaults to `(localdb)\mssqllocaldb`).

### Run all tests
```bash
dotnet test TaskCo.Tests/TaskCo.Tests.csproj
```

### Run a single test class
```bash
dotnet test TaskCo.Tests/TaskCo.Tests.csproj --filter "FullyQualifiedName~ProjectServiceTests"
```

### Run a single test method
```bash
dotnet test TaskCo.Tests/TaskCo.Tests.csproj --filter "FullyQualifiedName~CreateProjectAsync_ValidRequest_ReturnsProjectResponse"
```

---

## Architecture overview

Six projects with a strict dependency order — each layer only references layers below it:

```
TaskCo.Domain          (entities, enums, repository interfaces — no dependencies)
    ↑
TaskCo.Application     (service interfaces, DTOs, validators, ApiResponse<T>)
    ↑
TaskCo.Infrastructure  (EF Core DbContext, repository impls, service impls, JwtTokenService)
    ↑
TaskCo.WebAPI          (controllers, ExceptionMiddleware, Program.cs DI wiring)

TaskCo.Web             (Razor Pages — talks to the API over HTTP only, no project references to backend layers)
TaskCo.Tests           (references all four backend projects)
```

### Request lifecycle

```
HTTP → JwtBearer middleware → ExceptionMiddleware → Controller
    → Controller extracts ownerId from JWT claim (ClaimTypes.NameIdentifier)
    → Service (receives ownerId as Guid param — never reads HttpContext)
    → Repository (applies WHERE OwnerId = @ownerId on every query)
    → TaskCoDbContext → SQL Server
```

### Key cross-cutting patterns

**Response envelope** — every controller response is `ApiResponse<T>` from `TaskCo.Application/Common/ApiResponse.cs`. Two shapes only: `{ "data": ... }` on success, `{ "error": { "message": "...", "code": "..." } }` on failure. Controllers never return raw objects. HTTP 200 + `data: null` is used for deletes (no 204s).

**Validation** — FluentValidation validators live in `TaskCo.Application/Validators/`. They are auto-registered via `AddValidatorsFromAssembly(typeof(AssemblyMarker).Assembly)` and fired by `AddFluentValidationAutoValidation()`. Controllers never call `.Validate()` manually. The `InvalidModelStateResponseFactory` in `Program.cs` converts validation failures to the envelope format with `code: "VALIDATION_ERROR"`.

**Owner isolation** — `IProjectRepository` and `ITaskRepository` accept `ownerId` on every query method. No query against `Projects` or `TaskItems` may omit the owner filter. When a resource exists but the caller is not the owner, return 404 (not 403) to avoid leaking existence.

**Entity naming** — the domain entity is `TaskItem` (never `Task`) to avoid conflict with `System.Threading.Tasks.Task`.

**PKs** — all `Guid` PKs are assigned by the service layer (`Guid.NewGuid()`) before calling the repository. `HasDefaultValueSql("NEWID()")` is not used.

**Lazy loading** — disabled. Navigation properties are non-virtual; use explicit `.Include()` where needed.

### Test structure

| Folder | Type | Tooling |
|--------|------|---------|
| `Tests/Services/` | Unit — mock repos with Moq | No EF Core |
| `Tests/Repositories/` | Integration — real queries | EF Core InMemory, one fresh DbContext per test method (unique DB name via `Guid.NewGuid()`) |
| `Tests/Controllers/` | Integration — full HTTP | `WebApplicationFactory<Program>`, InMemory DbContext, `TestJwtFactory` generates Bearer tokens |

Test method naming: `{MethodName}_{StateUnderTest}_{ExpectedBehaviour}`.  
Entity construction: always use `TestDataFactory` static helpers — never inline.

### NuGet versions (all pinned to net8 era)

| Package | Version |
|---------|---------|
| `Microsoft.EntityFrameworkCore.SqlServer` | 8.0.14 |
| `Microsoft.EntityFrameworkCore.InMemory` | 8.0.14 |
| `Microsoft.Extensions.Identity.Core` | 8.0.14 |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 8.0.14 |
| `Microsoft.AspNetCore.Mvc.Testing` | 8.0.14 |
| `Microsoft.IdentityModel.Tokens` | 8.19.1 |
| `System.IdentityModel.Tokens.Jwt` | 8.19.1 |
| `FluentValidation` | 11.11.0 |
| `FluentValidation.AspNetCore` | 11.3.0 |
| `Moq` | 4.20.72 |

Do not upgrade EF Core beyond 8.x without updating all related packages together.
