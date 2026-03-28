# Implementation Plan: Admin Panel UX Improvements & Registration Fields

**Branch**: `009-admin-panel-ux-register` | **Date**: 2026-03-27 | **Spec**: [spec.md](spec.md)

## Summary

Adds activate/demote counterpart actions to the existing deactivate/promote buttons in the admin panel, replaces ghost/text-only action buttons with colour-coded toggle buttons, applies consistent UX polish (hover effects, disabled styling, table truncation, vertical alignment), introduces an admin navigation icon to the header, and extends the public registration form with required FirstName/LastName and optional PhoneNumber fields — including the corresponding backend changes to the RegisterRequestDto and two new API endpoints (activate, demote).

## Technical Context

**Language/Version**: C# / .NET 9 (backend); React 19 + TypeScript (frontend)
**Primary Dependencies**: ASP.NET Core Identity, Entity Framework Core (backend); React, SCSS (frontend)
**Storage**: PostgreSQL primary; `ApplicationUser` inherits `IdentityUser` which already has `PhoneNumber` — no new column migration needed for the property, only the save path through `RegisterAsync`
**Testing**: xUnit + NSubstitute — backend unit and integration tests only (no frontend tests per Constitution Principle III)
**Target Platform**: Linux server + modern browser (Chrome/Firefox/Safari/Edge)
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: No new performance requirements; admin panel operates on small data sets (<10k records)
**Constraints**: No new third-party libraries; all colours must reference SCSS design tokens; no hardcoded hex values
**Scale/Scope**: Admin panel for internal operators; single-tenant initially

## Constitution Check

- [x] **I. Stack Consistency** — Frontend: React + SCSS only; Backend: ASP.NET Core + EF Core + PostgreSQL; only one new SCSS token (`$color-danger`) added to existing token file; no new libraries
- [x] **II. Layered Architecture** — New service methods in Application layer (`IAdminUserService`); new endpoints in API layer (`AdminController`); no cross-layer shortcuts
- [x] **III. Backend-Only Tests** — Tests planned for Application service methods (activate/demote/register) and API integration; zero frontend test tasks
- [x] **IV. Clean Code** — Each new method has single responsibility (`ActivateAsync`, `DemoteToUserAsync`); no magic strings; status/role constants
- [x] **V. DB Abstraction** — `PhoneNumber` is saved via ASP.NET Identity `UserManager` in Infrastructure; no EF types in Application/Domain; repository interfaces unchanged
- [x] **VI. Calibrated UX & Design System** — All colours via SCSS tokens; `$color-danger` added to token file; hover transitions are purposeful (opacity/translateX); no decorative-only animations; truncation and row-height constraints improve data density
- [x] **VII. Dependency Discipline** — No new packages; `$color-danger` is a SCSS variable addition, not a package

## Project Structure

### Documentation (this feature)

```text
specs/009-admin-panel-ux-register/
├── plan.md              ← this file
├── research.md          ← Phase 0 output
├── data-model.md        ← Phase 1 output
├── quickstart.md        ← Phase 1 output
├── contracts/           ← Phase 1 output
│   └── admin-api.md
└── tasks.md             ← Phase 2 output (/speckit.tasks — NOT created here)
```

### Source Code (affected paths)

```text
backend/
├── src/
│   ├── CravePlan.Api/Controllers/
│   │   └── AdminController.cs          ← add /activate and /demote endpoints
│   ├── CravePlan.Application/
│   │   ├── DTOs/Auth/
│   │   │   └── RegisterRequestDto.cs   ← add FirstName, LastName (required), PhoneNumber (optional)
│   │   ├── Interfaces/
│   │   │   └── IAdminUserService.cs    ← add ActivateAsync, DemoteToUserAsync signatures
│   │   └── Services/
│   │       └── AdminUserService.cs     ← implement ActivateAsync, DemoteToUserAsync
│   └── CravePlan.Infrastructure/Identity/
│       └── AuthService.cs             ← pass FirstName, LastName, PhoneNumber on RegisterAsync
└── tests/
    ├── CravePlan.Application.Tests/    ← unit tests for activate, demote, register service
    └── CravePlan.Api.Tests/            ← integration tests for new endpoints and register

frontend/
└── src/
    ├── services/
    │   ├── adminService.ts             ← add activateUser(), demoteToUser()
    │   └── authService.ts              ← extend RegisterPayload with firstName, lastName, phoneNumber
    ├── pages/
    │   ├── Admin/
    │   │   ├── AdminUsersPage.tsx      ← toggle Deactivate/Activate + Promote/Demote buttons
    │   │   └── AdminOwnersPage.tsx     ← disabled Cancel Plan button CSS class
    │   ├── Home/
    │   │   └── HomePage.tsx            ← add admin panel icon conditionally (role === "Administrator")
    │   └── Register/
    │       └── RegisterPage.tsx        ← add firstName, lastName, phoneNumber fields
    └── styles/
        ├── tokens.scss                 ← add `$color-danger: #C0392B`
        └── admin.scss                  ← button colours, hover transitions, disabled, table truncation
```

## Complexity Tracking

*No Constitution violations — no justifications required.*
