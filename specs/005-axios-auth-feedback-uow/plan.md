# Implementation Plan: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow` | **Date**: 2026-03-23 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/005-axios-auth-feedback-uow/spec.md`

## Summary

Introduces four coordinated changes across the full stack: (1) **Frontend HTTP Client** — all API calls migrated to a typed axios instance with automatic credential attachment, shared base URL, and uniform error normalization replacing the custom `fetch` wrapper; (2) **Auth-Aware Header** — a React auth context added at the app root hydrates session state from a new `GET /api/auth/me` endpoint on load, allowing the Header to toggle between Login and Logout; logout terminates the server session, clears client context, and shows a toast; (3) **Toast Notification System** — a custom SCSS-styled Context-based toast provider replaces all browser `alert()` calls; register, login, and logout outcomes trigger typed success/error notifications that auto-dismiss within 5 seconds; (4) **Unit of Work + Generic Repository** — `IGenericRepository<T>` and `IUnitOfWork` introduced in Domain; `GenericRepository<T>` and `UnitOfWork` implemented in Infrastructure; all Application services updated to inject and commit through `IUnitOfWork`; per-method `SaveChangesAsync` calls removed from repositories so all writes within a request are committed atomically.

## Technical Context

**Language/Version**: C# .NET 9.0 (backend); React 19 + TypeScript (frontend)  
**Primary Dependencies**: ASP.NET Core Identity, EF Core, Npgsql, JwtBearer, xUnit, NSubstitute (backend); React, SCSS, axios (1 new npm package — see research.md) (frontend)  
**Storage**: PostgreSQL via EF Core (primary); MongoDB integration path kept open per Constitution  
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)  
**Target Platform**: Linux/Windows server + browser (SPA served via ASP.NET Core in dev; static files in production)  
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)  
**Performance Goals**: `/api/auth/me` must respond under 100ms p95 (reads from JWT claims only, no DB call); write operations commit once per request  
**Constraints**: `HttpOnly` cookie carries the JWT — frontend never reads the token directly; all frontend API errors MUST resolve to `{ errors: string[] }` shape  
**Scale/Scope**: Single-tenant; small user base (dev/demo); no concurrency edge cases beyond rapid double-logout protection

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — Frontend: React + SCSS retained; 1 new npm package (`axios`) justified in research.md under Principle VII (the need — a unified HTTP client with intercept-level credential attachment — is not fully met by the native `fetch` API without significant custom wrapper code). Backend: ASP.NET Core + EF Core + PostgreSQL only; no new NuGet packages required.
- [x] **II. Layered Architecture** — Domain: new `IGenericRepository<T>` and `IUnitOfWork` interfaces in `CravePlan.Domain/Interfaces/`. Application: `AuthService` and `CustomerService` updated to inject `IUnitOfWork`; no direct Infrastructure references. Infrastructure: `GenericRepository<T>`, `CustomerRepository` (extends generic), and `UnitOfWork` added to `CravePlan.Infrastructure/`. API: new `GET /api/auth/me` action in existing `AuthController`; DI registrations updated in `Program.cs`. Dependency direction is strictly inward.
- [x] **III. Backend-Only Tests** — Unit tests updated for `AuthService` and `CustomerService` (mock `IUnitOfWork`); integration test for new `/api/auth/me` endpoint added to `AuthControllerTests`. No frontend test tasks.
- [x] **IV. Clean Code** — `UnitOfWork` has one responsibility: coordinate repositories and commit. `GenericRepository<T>` has one responsibility: CRUD without save. `AuthContext` and `ToastContext` are purpose-scoped. No magic values; toast auto-dismiss duration defined as a named constant. No God-objects.
- [x] **V. DB Abstraction** — `IGenericRepository<T>` and `IUnitOfWork` defined in Domain; `GenericRepository<T>` and `UnitOfWork` (which holds the `ApplicationDbContext`) live in Infrastructure only. EF Core types do not appear in Domain or Application. MongoDB integration path unaffected.
- [x] **VI. Calibrated UX & Design System** — Toast notifications built as custom SCSS components using `$color-accent` (success) and `$color-primary` (error) design tokens. Logout button in Header uses `.logoutButton` style mirroring `.loginLink`. Slide-in animation is purposeful (not decorative only); dismissed automatically. No third-party UI libraries. All designs use existing tokens.
- [x] **VII. Dependency Discipline** — 1 new npm package: `axios`. Justified: the current `authService.ts` is already a manual wrapper around `fetch` handling credentials, content-type headers, 204 edge cases, and error parsing — this is ad hoc reimplementation of what axios provides declaratively via an instance. No additional library serves the same purpose in the current stack. No new NuGet packages.

## Project Structure

### Documentation (this feature)

```text
specs/005-axios-auth-feedback-uow/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/
│   ├── api-contracts.md        # REST endpoint contracts (new /api/auth/me)
│   └── component-contracts.md  # Frontend context/hook/component contracts
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
backend/
├── Directory.Packages.props            # no changes (no new NuGet packages)
└── src/
    ├── CravePlan.Domain/
    │   └── Interfaces/
    │       ├── IGenericRepository.cs   # NEW — generic CRUD contract (no commit)
    │       ├── IUnitOfWork.cs          # NEW — coordinator: .Customers + .CommitAsync()
    │       └── ICustomerRepository.cs  # MODIFY — extend IGenericRepository<Customer>; keep GetByUserIdAsync
    ├── CravePlan.Application/
    │   └── Services/
    │       ├── AuthService.cs          # MODIFY — inject IUnitOfWork; use _unitOfWork.Customers; call CommitAsync
    │       └── CustomerService.cs      # MODIFY — inject IUnitOfWork; use _unitOfWork.Customers; call CommitAsync
    ├── CravePlan.Infrastructure/
    │   └── Data/
    │       ├── UnitOfWork.cs           # NEW — wraps ApplicationDbContext; implements IUnitOfWork
    │       └── Repositories/
    │           ├── GenericRepository.cs    # NEW — implements IGenericRepository<T> via EF Core (no SaveChanges)
    │           └── CustomerRepository.cs  # MODIFY — extend GenericRepository<Customer>; remove SaveChangesAsync calls
    └── CravePlan.Api/
        ├── Controllers/
        │   └── AuthController.cs       # MODIFY — add GET /api/auth/me (Authorize; reads claims)
        └── Program.cs                  # MODIFY — replace AddScoped<ICustomerRepository...> with IUnitOfWork/UnitOfWork

frontend/
├── package.json                        # MODIFY — add axios dependency
└── src/
    ├── App.tsx                         # MODIFY — wrap RouterProvider in AuthProvider + ToastProvider
    ├── services/
    │   └── authService.ts              # MODIFY — replace fetch wrapper with axios instance; add getCurrentUser()
    ├── contexts/
    │   ├── AuthContext.tsx             # NEW — AuthProvider; fetches /api/auth/me on mount; exposes user + helpers
    │   └── ToastContext.tsx            # NEW — ToastProvider; addToast(); manages notification queue
    ├── components/
    │   ├── Header/
    │   │   ├── Header.tsx              # MODIFY — remove loginHref prop; read from AuthContext; toggle Login/Logout
    │   │   └── Header.module.scss      # MODIFY — add .logoutButton style (mirrors .loginLink)
    │   └── Toast/
    │       ├── ToastItem.tsx           # NEW — single notification: icon, message, auto-dismiss progress bar
    │       ├── ToastItem.module.scss   # NEW — slide-in animation, $color-accent/$color-primary variants
    │       └── ToastContainer.tsx      # NEW — renders the active toast queue; fixed position overlay
    └── pages/
        ├── Home/
        │   └── HomePage.tsx            # MODIFY — remove loginHref prop from <Header>
        ├── Login/
        │   └── LoginPage.tsx           # MODIFY — call setUser() from AuthContext on success; add success toast
        └── Register/
            └── RegisterPage.tsx        # MODIFY — replace alert() with toast; redirect after toast appears

tests/
└── backend/
    ├── CravePlan.Application.Tests/
    │   ├── AuthServiceTests.cs         # MODIFY — mock IUnitOfWork; setup .Customers sub-mock
    │   └── CustomerServiceTests.cs     # MODIFY — mock IUnitOfWork; setup .Customers sub-mock
    └── CravePlan.Api.Tests/
        └── AuthControllerTests.cs      # MODIFY — add test for GET /api/auth/me (authenticated + unauthenticated)
```

**Structure Decision**: Option 2 (Web application) — single backend solution + React SPA frontend. New frontend contexts live in a new `src/contexts/` directory; new Toast component in `src/components/Toast/`. All other changes are in-place modifications within the existing tree.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|--------------------------------------|
| `axios` npm package (Principle I gray area) | Unified HTTP instance with `withCredentials`, JSON serialization, and interceptor-level error normalization configured once | Continuing to extend the bespoke `fetch` wrapper means re-implementing interceptor behaviour ad-hoc; every future API call requires manual per-call credential and error configuration |

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|--------------------------------------|
| `axios` npm package (Principle I gray area) | Unified HTTP instance with `withCredentials`, JSON serialization, and interceptor-level error normalization configured once | Continuing to extend the bespoke `fetch` wrapper means re-implementing interceptor behaviour ad-hoc; every future API call requires manual per-call credential and error configuration |
