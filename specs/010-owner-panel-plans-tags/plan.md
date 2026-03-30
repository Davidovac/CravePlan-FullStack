# Implementation Plan: Owner Panel, Plan Subscription & Seed Data

**Branch**: `010-owner-panel-plans-tags` | **Date**: 2026-03-30 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/010-owner-panel-plans-tags/spec.md`

## Summary

Seed three Plan records, seven TagTypes, and 40 Tags via a new EF Core migration. Expose a `GetAllActive` query on Plans sorted by price ascending. Build an owner self-subscribe flow through a new `OwnerPanelController`. Add a role-gated "Owner Panel" header link and a frontend owner panel with a plan-selection gate that renders three large plan cards; once the owner subscribes, show a horizontal dashboard shell with "Manage" (default) and "Analytics" tabs whose content is left empty for future iterations.

## Technical Context

**Language/Version**: C# 13 / .NET 9 (backend); React 19 + TypeScript (frontend)
**Primary Dependencies**: ASP.NET Core Identity, EF Core 9, Npgsql, AutoMapper, xUnit + NSubstitute (backend); React, SCSS, React Router v7 (frontend)
**Storage**: PostgreSQL (primary); MongoDB integration path kept open (Constitution V)
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution III)
**Target Platform**: Linux/Windows server + modern browser (SPA served via Vite dev proxy in dev, static build in prod)
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: API response for active plans < 200 ms p95; tab-switch animation < 500 ms (per SC-006)
**Constraints**: No new npm or NuGet packages unless existing stack cannot cover the need; all brand colours from SCSS tokens only — no hardcoded hex values
**Scale/Scope**: ~3 plans, ~7 tag types, ~40 tags (static seed); single active OwnerPlan per owner enforced by DB unique partial index

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — All backend work in ASP.NET Core + EF Core + PostgreSQL; frontend in React + SCSS. No new libraries added; AutoMapper already used for DTO mapping, React Router already used for routing.
- [x] **II. Layered Architecture** — New `GetAllActive` method added to `IPlanRepository` (Domain) and implemented in `PlanRepository` (Infrastructure). New `IOwnerPanelService` interface in Application. New `OwnerPanelController` in API. Dependency direction maintained: API → Application → Domain; Infrastructure → Domain.
- [x] **III. Backend-Only Tests** — Unit tests for `PlanService.GetAllActiveAsync`, `OwnerPanelService.SubscribeAsync` business logic, and domain-level assertions. Integration tests for `GET /api/plans/active` and `POST /api/owner/panel/subscribe`. No frontend tests.
- [x] **IV. Clean Code** — Seed data expressed as structured constants. Single-responsibility for `OwnerPanelService`. No magic GUIDs; seed IDs declared as named constants in the migration. No commented-out code.
- [x] **V. DB Abstraction** — `IPlanRepository.GetAllActiveAsync()` defined in Domain; EF LINQ stays inside `PlanRepository` in Infrastructure. `OwnerPlan` entity unchanged.
- [x] **VI. Calibrated UX & Design System** — Plan cards use `$color-surface` + soft shadow. CTA "Subscribe" button uses `$color-primary`. Dashboard tabs are horizontal with warm accent on active state. All colours from `tokens.scss`; no hardcoded hex. No third-party UI libraries.
- [x] **VII. Dependency Discipline** — No new NuGet or npm packages required. All needs covered by existing stack.

## Project Structure

### Documentation (this feature)

```text
specs/010-owner-panel-plans-tags/
├── plan.md              ← this file
├── research.md          ← Phase 0 output
├── data-model.md        ← Phase 1 output
├── quickstart.md        ← Phase 1 output
├── contracts/           ← Phase 1 output
│   └── owner-panel-api.md
└── tasks.md             ← Phase 2 output (NOT created by /speckit.plan)
```

### Source Code (this feature touches)

```text
backend/
├── src/
│   ├── CravePlan.Domain/
│   │   ├── Interfaces/
│   │   │   └── IPlanRepository.cs          ← add GetAllActiveAsync()
│   │   └── Enums/
│   │       └── SubscriptionStatus.cs       ← new: Trial | Active (computed helper)
│   ├── CravePlan.Application/
│   │   ├── Interfaces/
│   │   │   └── IOwnerPanelService.cs       ← new service interface
│   │   ├── Services/
│   │   │   ├── PlanService.cs              ← add GetAllActiveAsync()
│   │   │   └── OwnerPanelService.cs        ← new: SubscribeAsync, GetStatusAsync
│   │   └── DTOs/
│   │       └── OwnerPanel/
│   │           ├── OwnerPanelStatusDto.cs  ← new
│   │           └── SubscribeToPlanDto.cs   ← new
│   ├── CravePlan.Infrastructure/
│   │   ├── Data/
│   │   │   └── Repositories/
│   │   │       └── PlanRepository.cs       ← add GetAllActiveAsync()
│   │   └── Migrations/
│   │       └── <timestamp>_SeedPlansTagsAndTagTypes.cs  ← new migration
│   └── CravePlan.Api/
│       └── Controllers/
│           └── OwnerPanelController.cs     ← new: GET /api/owner/panel, POST /api/owner/panel/subscribe
└── tests/
    ├── CravePlan.Application.Tests/
    │   └── Services/
    │       ├── PlanServiceTests.cs         ← add GetAllActive tests
    │       └── OwnerPanelServiceTests.cs   ← new
    └── CravePlan.Api.Tests/
        └── Controllers/
            └── OwnerPanelControllerTests.cs ← new integration tests

frontend/
└── src/
    ├── components/
    │   ├── Header/
    │   │   └── Header.tsx                  ← pass Owner Panel link via props (no direct change)
    │   └── icons/
    │       └── OwnerPanelIcon.tsx          ← new icon
    ├── pages/
    │   ├── Home/
    │   │   └── HomePage.tsx                ← add Owner utility control (mirrors admin)
    │   └── Owner/
    │       ├── OwnerPanelPage.tsx          ← new: gate + dashboard shell
    │       ├── OwnerPanelPage.module.scss  ← new
    │       ├── PlanSelectionScreen.tsx     ← new: 3 plan cards
    │       ├── PlanSelectionScreen.module.scss ← new
    │       ├── PlanCard.tsx                ← new: single plan card component
    │       ├── PlanCard.module.scss        ← new
    │       ├── OwnerDashboard.tsx          ← new: horizontal tab shell
    │       └── OwnerDashboard.module.scss  ← new
    ├── services/
    │   └── planService.ts                  ← add getActivePlans()
    ├── types/
    │   └── index.ts                        ← add OwnerPanelStatusDto, SubscribeToPlanDto
    └── router.tsx                          ← add /owner route with OwnerGuard
```

## Complexity Tracking

> No Constitution violations. All design choices use existing patterns. Table left blank.
