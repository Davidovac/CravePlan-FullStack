# Implementation Plan: Owner Panel — Tables Section

**Branch**: `015-owner-panel-tables` | **Date**: 2026-04-04 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/015-owner-panel-tables/spec.md`

## Summary

Add Section 4 "Tables" to the Owner Panel Manage tab. The section has a two-panel layout: a
creation/edit form on the left (placement dropdown, tables count, seats-count dropdown, smoking
checkbox, regular-times toggle with conditional time inputs, Save button) and an accordion table
groups view on the right (one expandable group per placement, showing batch cards with table count,
seats, time descriptor, and smoking status; exclusive open — one expanded at a time).

Backend work: create `ITableService` + `TableService` with batch-create, batch-update (reconcile
count), and list-by-restaurant operations; add `GetByRestaurantIdAsync` to `ITableRepository`;
expose via `GET /api/restaurants/{id}/tables` and `PUT /api/restaurants/{id}/tables` endpoints in
`RestaurantsController`; add backend DTOs (`TableDto`, `CreateTableBatchDto`, `UpdateTableBatchDto`).
No new EF Core migration is required — the `Tables` table already exists.

Frontend work: create a new `tableService.ts` (`getTables`, `saveTables`); add a new
`TablesSection` component under `ManageTab/TablesSection/` with two sub-components
(`TableForm` and `TableGroupsAccordion`); add one new SCSS token for the accordion background;
wire the section into `ManageTab.tsx` as Section 4.

## Technical Context

**Language/Version**: C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend
**Primary Dependencies**: ASP.NET Core, Entity Framework Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)
**Storage**: PostgreSQL (primary); MongoDB integration path kept open
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)
**Target Platform**: Linux server + browser
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: Tables GET/PUT < 200ms p95; accordion expand/collapse animation ≤ 350 ms
**Constraints**: No new npm or NuGet packages; no new EF Core migrations (Tables table already exists)
**Scale/Scope**: Single section in the Owner Manage tab; one new service/repository method pair, two new endpoints

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — All changes use the approved stack only: ASP.NET Core + EF Core + PostgreSQL (backend), React + SCSS (frontend). No new libraries, packages, or runtime dependencies introduced.
- [x] **II. Layered Architecture** — `ITableService` in Application/Interfaces; `TableService` in Application/Services; `GetByRestaurantIdAsync`, `GetByRestaurantAndPlacementAsync` in Domain/Interfaces (ITableRepository); `TableRepository` implementation in Infrastructure; table endpoints in `RestaurantsController` in API.
- [x] **III. Backend-Only Tests** — Test tasks will cover `Table.Update` domain unit test (edge cases for MinGuests derivation), `TableService` create/reconcile logic (application unit tests), and the new controller endpoints (API integration tests). No frontend tests.
- [x] **IV. Clean Code** — `TableService.SaveBatchAsync` delegates code-generation to a private `GenerateCode` helper; count reconciliation (add/delete) is a private `ReconcileCountAsync` method. No magic numbers — the seats-option parse logic uses named constants. No dead code.
- [x] **V. DB Abstraction** — `ITableRepository` defined in Domain with no EF Core types; `TableRepository` (EF Core) lives in Infrastructure only. `_context.Tables` never appears outside Infrastructure.
- [x] **VI. Calibrated UX & Design System** — One new SCSS token `$color-table-group-bg` added to `tokens.scss`. All component SCSS references tokens; no hardcoded hex values. Accordion animation is purposeful (communicates collapsible content). No third-party UI libs.
- [x] **VII. Dependency Discipline** — Zero new NuGet or npm packages introduced.

**Post-design re-check**: All constitution principles satisfied. The new SCSS token extends the design system at the token level (Principle VI). `TableRepository.GetByRestaurantIdAsync` is a standard repository query (Principle V). `TableService.ReconcileCountAsync` satisfies single-responsibility (Principle IV).

## Project Structure

### Documentation (this feature)

```text
specs/015-owner-panel-tables/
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
    │   └── Interfaces/
    │       └── ITableRepository.cs             # Add GetByRestaurantIdAsync + GetByRestaurantAndPlacementAsync
    ├── CravePlan.Application/
    │   ├── DTOs/Tables/
    │   │   ├── TableDto.cs                     # NEW — per-table read DTO
    │   │   ├── CreateTableBatchDto.cs          # NEW — batch create request
    │   │   └── UpdateTableBatchDto.cs          # NEW — batch update request (includes id per record)
    │   ├── Interfaces/
    │   │   └── ITableService.cs                # NEW
    │   ├── Services/
    │   │   └── TableService.cs                 # NEW
    │   └── MappingProfiles/
    │       └── RestaurantMappingProfile.cs     # Add Table → TableDto mapping
    ├── CravePlan.Infrastructure/
    │   ├── Data/
    │   │   └── Repositories/
    │   │       └── TableRepository.cs          # Add GetByRestaurantIdAsync + GetByRestaurantAndPlacementAsync
    │   └── DependencyInjection.cs              # Register ITableService → TableService
    └── CravePlan.Api/
        └── Controllers/
            └── RestaurantsController.cs        # Add GetTables + SaveTables endpoints

backend/
└── tests/
    ├── CravePlan.Domain.Tests/
    │   └── TableTests.cs                       # NEW — Update() edge cases, MinGuests derivation
    ├── CravePlan.Application.Tests/
    │   └── TableServiceTests.cs               # NEW — batch create, reconcile count, placement change
    └── CravePlan.Api.Tests/
        └── TablesControllerTests.cs           # NEW — GET/PUT endpoint integration tests

frontend/
└── src/
    ├── styles/
    │   └── tokens.scss                         # Add $color-table-group-bg token
    ├── types/
    │   └── index.ts                            # Confirm TableDto, CreateTableDto, UpdateTableDto shapes
    ├── services/
    │   └── tableService.ts                     # NEW — getTables(restaurantId), saveTables(restaurantId, dto)
    └── pages/Owner/ManageTab/
        ├── ManageTab.tsx                       # Add Section 4 <TablesSection> block
        ├── ManageTab.module.scss               # Add tablesSection style if needed
        └── TablesSection/
            ├── TablesSection.tsx               # NEW — two-panel container
            ├── TablesSection.module.scss       # NEW — layout, panel borders, heading styles
            ├── TableForm/
            │   ├── TableForm.tsx               # NEW — form with all 6 controls
            │   └── TableForm.module.scss       # NEW — form styling including label/heading nuances
            └── TableGroupsAccordion/
                ├── TableGroupsAccordion.tsx    # NEW — accordion list + empty state
                ├── TableGroupsAccordion.module.scss  # NEW — group container, cards, animation
                └── TableBatchCard.tsx          # NEW — single card component
```

**Structure Decision**: Option 2 (full-stack web application). Mirrors the parallel `WorkScheduleSection` pattern introduced in spec-014.

## Complexity Tracking

*No Constitution Check violations to justify. All principles satisfied (see above).*
