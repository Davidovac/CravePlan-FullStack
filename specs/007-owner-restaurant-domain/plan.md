# Implementation Plan: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/007-owner-restaurant-domain/spec.md`

## Summary

Extends the CravePlan domain with the full restaurant-booking model. **Backend**: introduces Owner entity (mirroring Customer pipeline), Plan/OwnerPlan subscription layer with plan-limit enforcement, and the complete Restaurant aggregate (Address as owned value object, WorkSchedule with per-day entries using `TimeOnly`, Tables with auto-generated codes and `minGuests` derivation, Menu hierarchy, and Tag/TagType with join table). Adds AutoMapper profiles in the Application layer and integrates PostGIS coordinates via `NetTopologySuite`. **Frontend**: extracts the shared Axios instance into a dedicated `axiosConfig.ts` module with a 401 interceptor that reads from `AuthContext` to clear session and redirect to login; all existing and new service files adopt this shared instance.

## Technical Context

**Language/Version**: C# .NET 9.0 (backend); React 19 + TypeScript (frontend)  
**Primary Dependencies**: ASP.NET Core Identity, EF Core 9, Npgsql 9.0.3, NetTopologySuite (PostGIS), AutoMapper 13.0.1, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)  
**Storage**: PostgreSQL 16+ with PostGIS extension (primary); MongoDB integration path kept open  
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)  
**Target Platform**: Linux/Windows server + browser (SPA via ASP.NET Core; HttpOnly cookie auth)  
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)  
**Performance Goals**: Restaurant listing (`GET /api/restaurants`) under 200ms p95 for pages of 20; no N+1 queries on nested entities  
**Constraints**: PostGIS extension must be present in dev/CI database; HttpOnly cookie carries JWT (no Bearer header); `Dictionary<string, JsonElement>` serialised as jsonb for features columns  
**Scale/Scope**: Single-tenant demo; up to ~100 restaurants, ~500 tags in initial scope

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — Backend: ASP.NET Core + EF Core + PostgreSQL; two new NuGet packages justified below (Principle VII). Frontend: React + SCSS + Axios; no new npm packages. No unapproved libraries.
- [x] **II. Layered Architecture** — Domain: new entities + repository interfaces + `IUnitOfWork` extensions. Application: new services, DTOs, AutoMapper profiles in `Mapping/`. Infrastructure: new `GenericRepository` sub-classes, `ApplicationDbContext` extensions, `UnitOfWork` additions. API: new controllers (`OwnersController`, `PlansController`, `OwnerPlansController`, `RestaurantsController`, `TablesController`, `MenusController`, `TagsController`, `TagTypesController`). Dependency direction inward only: `API → Application → Domain`; `Infrastructure → Domain`. EF Core types never leave Infrastructure.
- [x] **III. Backend-Only Tests** — Unit test classes planned for `OwnerService`, `PlanService`, `OwnerPlanService`, `RestaurantService`, `TableService`; integration test classes for all new controllers. No frontend tests.
- [x] **IV. Clean Code** — Each service handles one entity group. AutoMapper profiles separated per entity group. Table code-generation and `minGuests` derivation are single-responsibility private methods. `OwnerPlanService.GetEffectiveFeatures()` is a named, testable method. No magic constants: enum values named, derivation thresholds are named constants.
- [x] **V. DB Abstraction** — Repository interfaces for all new entities defined in `CravePlan.Domain/Interfaces/`. EF Core config (`OnModelCreating`, `OwnsOne`, PostGIS, jsonb) confined to `ApplicationDbContext` in Infrastructure. `IUnitOfWork` extended with new repository properties; concrete `UnitOfWork` updated in Infrastructure only.
- [x] **VI. Calibrated UX & Design System** — No new pages or UI components in this feature. `axiosConfig.ts` and service files are infrastructure; no visual output. UX principle not applicable to this backend-and-service-layer feature.
- [x] **VII. Dependency Discipline** — **Two new NuGet packages**:
  1. `AutoMapper` 13.0.1 — the user explicitly requested AutoMapper; the existing manual `Map()` patterns are ad-hoc reimplementations of what AutoMapper provides; no existing dependency covers a project-wide mapping strategy.
  2. `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 9.0.3 — required for the spec-mandated PostGIS `Point` type on Restaurant; `NpgsqlPoint` is insufficient for future spatial queries; this package is the standard extension of the already-present Npgsql provider (same version family).
  Both versions added to `Directory.Packages.props`. No new npm packages.

## Project Structure

### Documentation (this feature)

```text
specs/007-owner-restaurant-domain/
├── plan.md              # This file
├── research.md          # Phase 0 — 8 research decisions
├── data-model.md        # Phase 1 — entity definitions, field types, indexes
├── quickstart.md        # Phase 1 — setup and smoke test sequence
├── contracts/
│   ├── api-contracts.md        # REST endpoint contracts for all new entities
│   └── frontend-contracts.md  # axiosConfig, TypeScript types, service file contracts
└── tasks.md             # Phase 2 output (/speckit.tasks — not yet generated)
```

### Source Code (repository root)

```text
backend/
├── Directory.Packages.props           # MODIFY — add AutoMapper 13.0.1 + Npgsql.NTS 9.0.3
└── src/
    ├── CravePlan.Domain/
    │   ├── Entities/
    │   │   ├── Owner.cs               # NEW — mirrors Customer pattern
    │   │   ├── Plan.cs                # NEW
    │   │   ├── OwnerPlan.cs           # NEW — join entity with jsonb features
    │   │   ├── Restaurant.cs          # NEW — PostGIS Point, owned Address
    │   │   ├── Address.cs             # NEW — owned value object
    │   │   ├── WorkSchedule.cs        # NEW
    │   │   ├── WorkScheduleEntry.cs   # NEW — TimeOnly, DayOfWeek
    │   │   ├── Table.cs               # NEW — TablePlacement enum, code generation
    │   │   ├── Menu.cs                # NEW
    │   │   ├── MenuSection.cs         # NEW
    │   │   ├── MenuItem.cs            # NEW — owned Allergen collection
    │   │   ├── Allergen.cs            # NEW — owned value object
    │   │   ├── Tag.cs                 # NEW
    │   │   ├── TagType.cs             # NEW
    │   │   └── RestaurantTag.cs       # NEW — join entity (Restaurant ↔ Tag)
    │   ├── Enums/
    │   │   └── TablePlacement.cs      # NEW
    │   └── Interfaces/
    │       ├── IUnitOfWork.cs         # MODIFY — add new repository properties
    │       ├── IOwnerRepository.cs    # NEW
    │       ├── IPlanRepository.cs     # NEW
    │       ├── IOwnerPlanRepository.cs # NEW
    │       ├── IRestaurantRepository.cs # NEW
    │       ├── ITableRepository.cs    # NEW
    │       ├── IMenuRepository.cs     # NEW
    │       ├── ITagRepository.cs      # NEW
    │       └── ITagTypeRepository.cs  # NEW
    ├── CravePlan.Application/
    │   ├── CravePlan.Application.csproj  # MODIFY — add AutoMapper PackageReference
    │   ├── Common/
    │   │   └── RoleNames.cs           # MODIFY — add Owner = "Owner"
    │   ├── DTOs/
    │   │   ├── Owners/                # NEW — OwnerDto, UpdateOwnerDto
    │   │   ├── Plans/                 # NEW — PlanDto, CreatePlanDto, UpdatePlanDto
    │   │   ├── OwnerPlans/            # NEW — OwnerPlanDto, CreateOwnerPlanDto, ActiveOwnerPlanDto
    │   │   ├── Restaurants/           # NEW — RestaurantDto, RestaurantSummaryDto, CreateRestaurantDto, etc.
    │   │   ├── WorkSchedules/         # NEW — WorkScheduleDto, WorkScheduleEntryDto, UpdateScheduleEntryDto
    │   │   ├── Tables/                # NEW — TableDto, CreateTableDto, UpdateTableDto
    │   │   ├── Menus/                 # NEW — MenuDto, CreateMenuDto, MenuSectionDto, MenuItemDto, etc.
    │   │   └── Tags/                  # NEW — TagDto, TagTypeDto, CreateTagDto, etc.
    │   ├── Interfaces/
    │   │   ├── IOwnerService.cs       # NEW
    │   │   ├── IPlanService.cs        # NEW
    │   │   ├── IOwnerPlanService.cs   # NEW
    │   │   ├── IRestaurantService.cs  # NEW
    │   │   ├── ITableService.cs       # NEW
    │   │   ├── IMenuService.cs        # NEW
    │   │   └── ITagService.cs         # NEW
    │   ├── Mapping/
    │   │   ├── OwnerMappingProfile.cs        # NEW
    │   │   ├── PlanMappingProfile.cs         # NEW
    │   │   ├── RestaurantMappingProfile.cs   # NEW (incl. Address, Schedule, Table)
    │   │   ├── MenuMappingProfile.cs         # NEW (incl. Section, Item, Allergen)
    │   │   └── TagMappingProfile.cs          # NEW (incl. TagType)
    │   └── Services/
    │       ├── OwnerService.cs        # NEW — mirrors CustomerService
    │       ├── PlanService.cs         # NEW — admin-only CRUD
    │       ├── OwnerPlanService.cs    # NEW — activate, cancel, feature merge
    │       ├── RestaurantService.cs   # NEW — plan-limit check, publish/suspend
    │       ├── TableService.cs        # NEW — code generation, minGuests derivation
    │       ├── MenuService.cs         # NEW — plan-limit check on menu count
    │       └── TagService.cs          # NEW — tag + tagtype CRUD, restaurant association
    ├── CravePlan.Infrastructure/
    │   ├── CravePlan.Infrastructure.csproj  # MODIFY — add Npgsql.NTS PackageReference
    │   └── Data/
    │       ├── ApplicationDbContext.cs       # MODIFY — add DbSets, OnModelCreating config
    │       ├── UnitOfWork.cs                 # MODIFY — add new repository lazy properties
    │       └── Repositories/
    │           ├── OwnerRepository.cs        # NEW
    │           ├── PlanRepository.cs         # NEW
    │           ├── OwnerPlanRepository.cs    # NEW
    │           ├── RestaurantRepository.cs   # NEW
    │           ├── TableRepository.cs        # NEW
    │           ├── MenuRepository.cs         # NEW
    │           ├── TagRepository.cs          # NEW
    │           └── TagTypeRepository.cs      # NEW
    └── CravePlan.Api/
        ├── Program.cs                        # MODIFY — AddAutoMapper, UseNetTopologySuite, DI registrations, seeder call, AssertConfigurationIsValid
        └── Controllers/
            ├── OwnersController.cs           # NEW — AdminOnly
            ├── PlansController.cs            # NEW — AdminOnly
            ├── OwnerPlansController.cs       # NEW — Admin or self-read
            ├── RestaurantsController.cs      # NEW — mixed auth (public list, owner write)
            ├── ScheduleController.cs         # NEW
            ├── TablesController.cs           # NEW
            ├── MenusController.cs            # NEW
            ├── TagsController.cs             # NEW
            └── TagTypesController.cs         # NEW

tests/
├── CravePlan.Domain.Tests/                   # no new test classes (domain has no logic to unit test beyond entity constructors)
├── CravePlan.Application.Tests/
│   ├── OwnerServiceTests.cs                  # NEW
│   ├── PlanServiceTests.cs                   # NEW
│   ├── OwnerPlanServiceTests.cs              # NEW
│   ├── RestaurantServiceTests.cs             # NEW
│   ├── TableServiceTests.cs                  # NEW
│   └── MenuServiceTests.cs                   # NEW
└── CravePlan.Api.Tests/
    ├── OwnersControllerTests.cs              # NEW
    ├── PlansControllerTests.cs               # NEW
    ├── RestaurantsControllerTests.cs         # NEW
    └── TagsControllerTests.cs               # NEW

frontend/
└── src/
    ├── App.tsx                               # MODIFY — add <AxiosSetup /> inside AuthProvider
    ├── services/
    │   ├── axiosConfig.ts                    # NEW — shared Axios instance, auth handlers, 401 interceptor
    │   ├── authService.ts                    # MODIFY — import apiClient from ./axiosConfig
    │   ├── ownerService.ts                   # NEW
    │   ├── planService.ts                    # NEW
    │   ├── ownerPlanService.ts               # NEW
    │   ├── restaurantService.ts              # NEW
    │   ├── scheduleService.ts                # NEW
    │   ├── tableService.ts                   # NEW
    │   ├── menuService.ts                    # NEW
    │   └── tagService.ts                     # NEW
    ├── components/
    │   └── AxiosSetup.tsx                    # NEW — effect-only, wires 401 handlers
    └── types/
        └── index.ts                          # NEW (or MODIFY) — all DTO interfaces
```

**Structure Decision**: Full-stack Option 2. Backend follows existing four-project layout with clean layering. All new Application logic goes under `CravePlan.Application`; EF Core config stays in `CravePlan.Infrastructure`. Controllers added to `CravePlan.Api`. Frontend services added under `src/services/`; types consolidated in `src/types/`.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|--------------------------------------|
| Two new NuGet packages (AutoMapper, Npgsql.NTS) | AutoMapper: user-required; eliminates manual `Map()` boilerplate across 14+ entity types. Npgsql.NTS: spec-mandated PostGIS Point type. | AutoMapper: manual mapping is unscalable at this entity count. Npgsql.NTS: `NpgsqlPoint` stores coordinates as a plain pair but loses PostGIS spatial query capabilities; switching later requires a schema migration. |
| Partial unique index on OwnerPlan | Enforces "one active plan per owner" at the DB level to guard against race conditions | Application-only check is insufficient for concurrent requests; a full unique index on `(OwnerId, IsActive)` would incorrectly block multiple inactive historical records. |

