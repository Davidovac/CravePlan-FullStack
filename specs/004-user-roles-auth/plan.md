# Implementation Plan: CravePlan — User Roles, Customer Entity & Auth Pages

**Branch**: `004-user-roles-auth` | **Date**: 2026-03-22 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/004-user-roles-auth/spec.md`

## Summary

Introduces two-track functionality: (1) **Backend** — ASP.NET Core Identity with Customer and Administrator roles, a `Customer` domain entity with FK to the identity user, full CRUD pipeline across all layers, JWT Bearer auth issued via httpOnly cookie, and a seeded admin user at startup; (2) **Frontend** — complete the stub `LoginPage` with a working email/password form and a "Don't have an account?" link, and add a new `RegisterPage` with email, password, and password-confirmation fields. Both pages wire up to the auth API. Registered users are auto-assigned the Customer role and get a linked `Customer` record created immediately.

## Technical Context

**Language/Version**: C# .NET 9.0 (backend); React 18 + TypeScript (frontend)  
**Primary Dependencies**: ASP.NET Core Identity (EF Core), Microsoft.AspNetCore.Authentication.JwtBearer, Npgsql.EntityFrameworkCore.PostgreSQL, xUnit, NSubstitute (backend); React, SCSS (frontend — no new packages)  
**Storage**: PostgreSQL via EF Core (primary); MongoDB integration path left open per Constitution  
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)  
**Target Platform**: Linux/Windows server + browser (SPA served via ASP.NET Core SPA proxy in development; static files in production)  
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)  
**Performance Goals**: Auth endpoints must respond under 500ms p95; no high-throughput requirements for this iteration  
**Constraints**: JWT SecretKey must be ≥32 characters; passwords stored only as salted hashes (Identity default); no plain-text credentials persisted anywhere  
**Scale/Scope**: Single-tenant; initial user base is small (dev/demo); admin seeded from configuration

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — Feature uses only React + SCSS (frontend, no new npm packages) and ASP.NET Core + EF Core + PostgreSQL (backend). New NuGet packages: Identity, JwtBearer, Npgsql — all consistent with the approved stack. No alternatives introduced.
- [x] **II. Layered Architecture** — Domain: `Customer` entity + `ICustomerRepository` + `IUserService` + `ITokenService`. Application: `AuthService`, `CustomerService`, DTOs. Infrastructure: `ApplicationDbContext`, `CustomerRepository`, `IdentityUserService`, `JwtTokenService`, `IdentitySeeder`, `ApplicationUser`. API: `AuthController`, `CustomersController`. Dependency direction is strictly inward.
- [x] **III. Backend-Only Tests** — Test tasks cover unit tests for `AuthService` and `CustomerService`, integration tests for auth and customer API endpoints. No frontend test tasks.
- [x] **IV. Clean Code** — No God-objects planned. `AuthService` handles auth orchestration; `CustomerService` handles customer CRUD. `ApplicationUser` is a minimal extension of `IdentityUser` with no extra responsibilities. All service interfaces follow single-responsibility. No magic strings (role names as constants).
- [x] **V. DB Abstraction** — `ICustomerRepository` defined in Domain; `CustomerRepository` (EF Core) in Infrastructure. `ApplicationDbContext` confined to Infrastructure. EF types do not appear in Domain or Application. MongoDB integration path unaffected.
- [x] **VI. Calibrated UX & Design System** — `LoginPage` and `RegisterPage` use `$color-background` canvas, card-on-background layout with `$color-surface`, `$shadow-card`, `$radius-card`. Primary CTA uses `$color-primary`. All colours reference SCSS design tokens; no hardcoded hex values. No third-party UI libraries. Layouts are responsive.
- [x] **VII. Dependency Discipline** — 8 new NuGet packages; all are justified (Identity covers auth, JwtBearer covers token validation, Npgsql covers PostgreSQL, NSubstitute covers mocking). All version-pinned in `Directory.Packages.props`. No duplicate or unmaintained packages introduced.

## Project Structure

### Documentation (this feature)

```text
specs/004-user-roles-auth/
├── plan.md                          # This file (/speckit.plan command output)
├── research.md                      # Phase 0 output (/speckit.plan command)
├── data-model.md                    # Phase 1 output (/speckit.plan command)
├── quickstart.md                    # Phase 1 output (/speckit.plan command)
├── contracts/
│   ├── api-contracts.md             # REST API endpoint contracts
│   └── component-contracts.md      # Frontend page component contracts
└── tasks.md                         # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
backend/
├── Directory.Packages.props          # Add: Identity, JwtBearer, Npgsql, NSubstitute, MvcTesting
└── src/
    ├── CravePlan.Domain/
    │   ├── Entities/
    │   │   └── Customer.cs            # NEW — Customer entity (Id, UserId, CreatedAt)
    │   └── Interfaces/
    │       ├── ICustomerRepository.cs # NEW — CRUD repository interface
    │       ├── IUserService.cs        # NEW — user creation & role assignment abstraction
    │       └── ITokenService.cs       # NEW — JWT generation abstraction
    ├── CravePlan.Application/
    │   ├── Common/
    │   │   └── RoleNames.cs           # NEW — "Customer" and "Administrator" string constants
    │   ├── DTOs/
    │   │   ├── Auth/
    │   │   │   ├── RegisterRequestDto.cs  # NEW
    │   │   │   ├── LoginRequestDto.cs     # NEW
    │   │   │   └── AuthResultDto.cs       # NEW
    │   │   └── Customers/
    │   │       ├── CustomerDto.cs         # NEW
    │   │       └── UpdateCustomerDto.cs   # NEW (placeholder)
    │   ├── Interfaces/
    │   │   ├── IAuthService.cs            # NEW
    │   │   └── ICustomerService.cs        # NEW
    │   └── Services/
    │       ├── AuthService.cs             # NEW — orchestrates register/login via IUserService + ICustomerRepository + ITokenService
    │       └── CustomerService.cs         # NEW — delegates CRUD to ICustomerRepository
    ├── CravePlan.Infrastructure/
    │   ├── CravePlan.Infrastructure.csproj  # MODIFY — add package refs
    │   ├── Identity/
    │   │   ├── ApplicationUser.cs           # NEW — empty IdentityUser subclass
    │   │   ├── IdentityUserService.cs       # NEW — implements IUserService via UserManager/RoleManager
    │   │   ├── JwtTokenService.cs           # NEW — implements ITokenService, issues JWTs
    │   │   └── IdentitySeeder.cs            # NEW — IHostedService; seeds roles + admin user
    │   └── Data/
    │       ├── ApplicationDbContext.cs      # NEW — IdentityDbContext<ApplicationUser> + Customers DbSet
    │       ├── Migrations/                  # NEW — generated by EF tooling
    │       └── Repositories/
    │           └── CustomerRepository.cs    # NEW — implements ICustomerRepository via EF Core
    └── CravePlan.Api/
        ├── CravePlan.Api.csproj             # MODIFY — add package refs
        ├── appsettings.json                 # MODIFY — add Jwt + Seeding sections
        ├── appsettings.Development.json     # MODIFY — add ConnectionStrings + dev secrets
        ├── Program.cs                       # MODIFY — wire Identity, JWT, EF, CORS, middleware
        └── Controllers/
            ├── AuthController.cs            # NEW — POST /api/auth/register, login, logout
            └── CustomersController.cs       # NEW — GET/POST/PUT/DELETE /api/customers

frontend/
└── src/
    ├── router.tsx                   # MODIFY — add /register route
    ├── services/
    │   └── authService.ts           # NEW — fetch wrappers for auth API (credentials: include)
    └── pages/
        ├── Login/
        │   ├── LoginPage.tsx        # MODIFY — complete with form, validation, API call, link
        │   └── LoginPage.module.scss  # NEW — card layout, form styles, token references
        └── Register/
            ├── RegisterPage.tsx     # NEW — form with email/password/confirmPassword, API call
            └── RegisterPage.module.scss  # NEW — same visual style as LoginPage

tests/
├── CravePlan.Domain.Tests/
│   └── (no tests required for this feature — no domain logic beyond entity constraints)
├── CravePlan.Application.Tests/
│   ├── AuthServiceTests.cs         # NEW — unit tests for RegisterAsync, LoginAsync
│   └── CustomerServiceTests.cs     # NEW — unit tests for GetAll, GetById, Update, Delete
└── CravePlan.Api.Tests/
    ├── AuthControllerTests.cs       # NEW — integration tests for register + login endpoints
    └── CustomersControllerTests.cs  # NEW — integration tests for CRUD + authorization
```

**Structure Decision**: Option 2 (Web application) — single backend solution + React SPA frontend. All new files added within the existing `backend/` and `frontend/` trees; no new top-level directories.
