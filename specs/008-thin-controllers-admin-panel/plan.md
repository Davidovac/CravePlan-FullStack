# Implementation Plan: Thin Controllers, Error Middleware & Admin Panel

**Branch**: `008-thin-controllers-admin-panel` | **Date**: 2026-03-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `/specs/008-thin-controllers-admin-panel/spec.md`

## Summary

Replace all in-controller error-handling switch expressions with a global `ErrorHandlingMiddleware` that maps domain exceptions to structured HTTP ProblemDetails responses. Slim the OwnerPlan assignment contract so the client sends only `planId`; the backend resolves plan data and enforces all rules. Extend `ApplicationUser` with `FirstName`, `LastName`, and `IsDeactivated` for admin-managed soft-delete. Build a fully protected admin backend (user CRUD + invite flow, owner plan management, promote-to-owner) and a React admin panel frontend with debounced search, plan history, feature overrides, and placeholder sections for Analytics/Feedback/Reports.

## Technical Context

**Language/Version**: C# / .NET 9 (backend); React 18 + TypeScript (frontend)  
**Primary Dependencies**: ASP.NET Core 9, Entity Framework Core 9, Npgsql 9 + NetTopologySuite, AutoMapper 13.0.1, ASP.NET Core Identity, xUnit + NSubstitute (backend); React, SCSS (frontend)  
**Storage**: PostgreSQL (primary); MongoDB integration path kept open  
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)  
**Target Platform**: Linux server (backend) + browser SPA (React frontend)  
**Performance Goals**: Search debounce ≤ 400 ms; admin panel actions respond within 2 seconds  
**Constraints**: No new external packages unless strictly necessary; SCSS design tokens throughout admin panel  
**Scale/Scope**: Internal admin panel (single administrator role); ~6 controllers to refactor; ~5 new admin screens

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — Feature uses only React + SCSS (frontend) and ASP.NET Core + EF Core + PostgreSQL (backend). No new packages required; `IEmailService` stub implemented in Infrastructure using existing .NET infrastructure. AutoMapper already added.
- [x] **II. Layered Architecture** — Domain exceptions in Domain project; `ErrorHandlingMiddleware` in API; `IAdminUserService` + DTOs in Application; EF + UserManager extensions in Infrastructure; admin endpoints in API. Dependency direction flows inward only.
- [x] **III. Backend-Only Tests** — Unit tests for `AdminUserService` (invite, soft-delete, promote, search) and updated service error paths. Integration tests for admin controller endpoints and refactored existing controllers. No frontend tests.
- [x] **IV. Clean Code** — Single `ErrorHandlingMiddleware` replaces N controller switch expressions. `AdminUserService` is focused on admin user lifecycle operations only. Method complexity ≤ 10.
- [x] **V. DB Abstraction** — `IAdminUserService` and `IEmailService` defined in Application. `UserManager<ApplicationUser>` remains confined to Infrastructure (`IdentityUserService`/`IdentitySeeder`). Repository pattern unchanged.
- [x] **VI. Calibrated UX & Design System** — Admin panel uses `$color-primary`, `$color-secondary`, `$color-background`, `$color-surface`, `$color-accent`, `$color-text` design tokens. No third-party UI library. Sidebar layout with cards; subtle animations only. Responsive from the start.
- [x] **VII. Dependency Discipline** — No new NuGet packages. No new npm packages. All existing dependencies used as-is.

**Result**: All gates pass. No violations. ✅

## Project Structure

### Documentation (this feature)

```text
specs/008-thin-controllers-admin-panel/
├── plan.md              ← This file
├── research.md          ← Phase 0 output
├── data-model.md        ← Phase 1 output
├── quickstart.md        ← Phase 1 output
├── contracts/
│   ├── api-admin.md     ← Admin HTTP endpoint contracts
│   └── api-owner-plans.md ← Updated OwnerPlan assignment contract
└── tasks.md             ← Phase 2 output (/speckit.tasks)
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── CravePlan.Domain/
│   │   ├── Entities/        (no changes — exceptions are new, not entities)
│   │   └── Exceptions/      ← NEW: DomainException.cs + concrete types
│   │
│   ├── CravePlan.Application/
│   │   ├── DTOs/
│   │   │   ├── Admin/       ← NEW: UserDto, CreateUserInviteDto, UpdateUserDto,
│   │   │   │                        AdminOwnerDto, AssignPlanDto, AddFeatureOverrideDto
│   │   │   └── OwnerPlans/  ← CHANGE: CreateOwnerPlanDto slimmed to planId only
│   │   ├── Interfaces/
│   │   │   ├── IAdminUserService.cs  ← NEW
│   │   │   └── IEmailService.cs      ← NEW (stub interface)
│   │   └── Services/
│   │       └── AdminUserService.cs   ← NEW
│   │
│   ├── CravePlan.Infrastructure/
│   │   ├── Identity/
│   │   │   ├── ApplicationUser.cs    ← CHANGE: add FirstName, LastName, IsDeactivated
│   │   │   └── StubEmailService.cs   ← NEW: logs invite token in dev
│   │   └── Data/
│   │       └── Migrations/           ← NEW: migration for ApplicationUser changes
│   │
│   └── CravePlan.Api/
│       ├── Middleware/
│       │   └── ErrorHandlingMiddleware.cs  ← NEW
│       ├── Controllers/
│       │   ├── AdminController.cs          ← NEW (admin: users + owners)
│       │   └── [existing controllers]      ← CHANGE: remove all error switch expressions
│       └── Program.cs                      ← CHANGE: register middleware + AdminUserService
│
└── tests/
    ├── CravePlan.Application.Tests/
    │   ├── AdminUserServiceTests.cs    ← NEW
    │   └── [existing service tests]    ← UPDATE: adapt to exception-based error model
    └── CravePlan.Api.Tests/
        ├── AdminControllerTests.cs     ← NEW
        └── [existing controller tests] ← UPDATE: verify middleware catches exceptions

frontend/
└── src/
    ├── pages/
    │   └── Admin/
    │       ├── AdminDashboard.tsx      ← NEW: shell + sidebar navigation
    │       ├── AdminUsersPage.tsx      ← NEW: user list, search, CRUD, promote
    │       ├── AdminOwnersPage.tsx     ← NEW: owner list, plan history, assign/cancel/override
    │       └── AdminPlaceholderPage.tsx ← NEW: Analytics/Feedback/Reports stub
    ├── services/
    │   ├── adminService.ts             ← NEW: admin user + owner API calls
    │   └── ownerPlanService.ts         ← CHANGE: assignPlan sends only planId
    ├── hooks/
    │   └── useDebounce.ts              ← NEW: 300 ms debounce hook
    ├── types/
    │   └── index.ts                    ← CHANGE: add UserDto, AdminOwnerDto, slim CreateOwnerPlanDto
    └── styles/
        └── admin.scss                  ← NEW: admin panel styles using design tokens
```

**Structure Decision**: Full-stack web application layout (Option 2). Admin panel added as a protected sub-section of the existing React SPA. New `Admin/` folder under `pages/`. Backend: new exceptions in `CravePlan.Domain/Exceptions/`, new middleware in `CravePlan.Api/Middleware/`, new admin service in Application.

## Complexity Tracking

No Constitution violations to justify.
