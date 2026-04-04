# Implementation Plan: Owner Panel — Work Schedule Section

**Branch**: `014-work-schedule-ui` | **Date**: 2026-04-03 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/014-work-schedule-ui/spec.md`

## Summary

Rename the empty "Reservations" placeholder in Section 3 of the Manage tab to "Work Schedule"
and implement it fully. The section has a two-panel layout: a 7-row schedule grid on the left
(one row per day, with Open Time, Close Time, and Is Day Off fields and a vivid chromatic gradient
wash across columns) and an Announcement textarea on the right (max 40% width, full height).

Backend work: add `Announcement` string property to the `WorkSchedule` domain entity, create a new
`IWorkScheduleService` + `WorkScheduleService`, a new `IWorkScheduleRepository`, a
`GetByRestaurantIdAsync` and `UpdateAsync` method, and expose the schedule via
`GET /api/restaurants/{id}/schedule` and `PUT /api/restaurants/{id}/schedule` endpoints.
One new EF Core migration adds the `Announcement` column to `WorkSchedules`.

## Technical Context

**Language/Version**: C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend
**Primary Dependencies**: ASP.NET Core, Entity Framework Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)
**Storage**: PostgreSQL (primary); MongoDB integration path kept open
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)
**Target Platform**: Linux server + browser
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: Schedule GET/PUT < 200ms p95; no new external calls
**Constraints**: No new npm or NuGet packages; one new DB migration column (nullable varchar 500)
**Scale/Scope**: Single section in the Owner Manage tab; one new service + repository pair

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — All changes use the approved stack only: ASP.NET Core + EF Core + PostgreSQL (backend), React + SCSS (frontend). No new libraries, packages, or runtime dependencies introduced.
- [x] **II. Layered Architecture** — `WorkSchedule` entity and `IWorkScheduleRepository` interface in Domain; `IWorkScheduleService`, `WorkScheduleService`, `WorkScheduleDto`, `UpdateWorkScheduleDto` in Application; `WorkScheduleRepository` and EF configuration in Infrastructure; schedule endpoints in `RestaurantsController` in API.
- [x] **III. Backend-Only Tests** — Test tasks will cover `WorkSchedule.UpdateAnnouncement` (domain unit test), `WorkScheduleService.UpdateAsync` validation logic (application unit test), and the new controller endpoints (API integration test). No frontend tests.
- [x] **IV. Clean Code** — `WorkScheduleService.UpdateAsync` validates entry count and time ranges in a separate private helper. `WorkSchedule.UpdateAnnouncement` is a single-purpose setter. No dead code; the existing `UpdateScheduleEntryDto` is retained but not extended.
- [x] **V. DB Abstraction** — `IWorkScheduleRepository` defined in Domain; `WorkScheduleRepository` (EF Core) in Infrastructure only. `_context.WorkSchedules.Include()` appears only in `WorkScheduleRepository`. No EF Core types in Domain or Application layers.
- [x] **VI. Calibrated UX & Design System** — Three new SCSS tokens (`$color-schedule-open`, `$color-schedule-close`, `$color-schedule-off`) added to `tokens.scss`; no hardcoded hex values in component SCSS. Cell gradients use token references. Layout uses flexbox. No third-party UI libs. IsDayOff "dramatic cutoff" is a purposeful gradient terminal — not decorative.
- [x] **VII. Dependency Discipline** — Zero new NuGet or npm packages introduced.

**Post-design re-check**: All constitution principles satisfied. The three new SCSS tokens extend the design system at the token level (Principle VI). The `WorkScheduleRepository` is a trivial single-query repository consistent with all existing repositories (Principle V). The `WorkSchedule.UpdateAnnouncement` method follows the same private-setter pattern used throughout the domain layer (Principle IV).

## Project Structure

### Documentation (this feature)

```text
specs/014-work-schedule-ui/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/
│   └── api.md           # Phase 1 output
├── checklists/
│   └── requirements.md  # Spec quality checklist
└── tasks.md             # Phase 2 output (created by /speckit.tasks)
```

### Source Code (affected files)

```text
backend/
└── src/
    ├── CravePlan.Domain/
    │   ├── Entities/
    │   │   └── WorkSchedule.cs                 # Add Announcement property + UpdateAnnouncement()
    │   └── Interfaces/
    │       ├── IWorkScheduleRepository.cs      # NEW — GetByRestaurantIdAsync
    │       └── IUnitOfWork.cs                  # Add WorkSchedules property
    ├── CravePlan.Application/
    │   ├── DTOs/WorkSchedules/
    │   │   ├── WorkScheduleDto.cs              # Add Announcement property
    │   │   └── UpdateWorkScheduleDto.cs        # NEW — batch update DTO + entry request
    │   ├── Interfaces/
    │   │   └── IWorkScheduleService.cs         # NEW
    │   └── Services/
    │       └── WorkScheduleService.cs          # NEW
    ├── CravePlan.Infrastructure/
    │   ├── Data/
    │   │   ├── ApplicationDbContext.cs         # Add Announcement column config + new DbSet
    │   │   ├── Repositories/
    │   │   │   └── WorkScheduleRepository.cs  # NEW
    │   │   └── Migrations/
    │   │       └── <timestamp>_AddAnnouncementToWorkSchedule.cs  # NEW migration
    │   └── DependencyInjection.cs             # Register WorkScheduleRepository + WorkScheduleService
    └── CravePlan.Api/
        └── Controllers/
            └── RestaurantsController.cs        # Add GetSchedule + UpdateSchedule endpoints

frontend/
└── src/
    ├── styles/
    │   └── tokens.scss                         # Add 3 schedule colour tokens
    ├── types/
    │   └── index.ts                            # Update WorkScheduleDto; add UpdateWorkScheduleDto types
    ├── services/
    │   └── scheduleService.ts                  # Add updateSchedule (batch PUT); keep getSchedule
    └── pages/Owner/ManageTab/
        ├── ManageTab.tsx                       # Replace Section 3 placeholder with WorkScheduleSection
        └── WorkScheduleSection/                # NEW folder
            ├── WorkScheduleSection.tsx         # Main component (grid + announcement panel)
            └── WorkScheduleSection.module.scss # Layout + chromatic gradient styles

backend/
└── tests/
    ├── CravePlan.Domain.Tests/
    │   └── WorkScheduleTests.cs                # NEW — unit tests for UpdateAnnouncement
    └── CravePlan.Application.Tests/
        └── WorkScheduleServiceTests.cs         # NEW — unit tests for GetByRestaurantIdAsync + UpdateAsync
```

## Complexity Tracking

*No Constitution Check violations — table not applicable.*
