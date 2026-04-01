# Implementation Plan: Owner Panel — Manage Tab Restaurant UI

**Branch**: `011-owner-manage-restaurant` | **Date**: 2026-03-31 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/011-owner-manage-restaurant/spec.md`

## Summary

Replace the empty Manage tab placeholder in `OwnerDashboard.tsx` with a fully functional restaurant management UI: a right-sidebar restaurant card list (gradient hover, auto-select first on load) + a three-section content area. Section 1 covers images (slider, Add tile via `POST /restaurants/{id}/images`, per-image delete via `DELETE /restaurants/{id}/images`), all restaurant details with CSS toggle switches (`IsPublished` immediate via dedicated publish/unpublish endpoints; all others on Save), and a tag manager (standard multi-select or custom text input; chips flex-wrap; synced on `PUT /restaurants/{id}` via extended `UpdateRestaurantDto` with `tagIds[]` + `customTags[]`). Sections 2 and 3 are empty placeholders. Backend changes: extend `RestaurantTag` entity with surrogate PK + nullable custom-tag fields, add `IImageStorageService` / `LocalImageStorageService`, two new endpoints, and tag sync in `RestaurantService.UpdateAsync`.

## Technical Context

**Language/Version**: C# 13 / .NET 9 (backend); React 19 + TypeScript (frontend)
**Primary Dependencies**: ASP.NET Core Identity, EF Core 9, Npgsql, AutoMapper, xUnit + NSubstitute (backend); React, SCSS, React Router v7 (frontend)
**Storage**: PostgreSQL (primary); MongoDB integration path kept open (Constitution V)
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution III)
**Target Platform**: Linux/Windows server + modern browser (SPA via Vite dev proxy in dev, static build in prod)
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: `GET /restaurants/mine` < 200 ms p95; image upload < 3 s for files up to 5 MB; UI tab/card switch animation < 300 ms
**Constraints**: No new npm or NuGet packages unless existing stack cannot cover the need (none required); all brand colours from SCSS tokens only; max upload file size 5 MB; allowed image types: `.jpg`, `.jpeg`, `.png`, `.webp`
**Scale/Scope**: Single owner panel screen; up to `MaxRestaurants` restaurant cards (1–7 per plan); image row up to ~20 images per restaurant

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — All backend work in ASP.NET Core + EF Core 9 + PostgreSQL; frontend in React 19 + SCSS. No new libraries. `IFormFile` and static file middleware are part of ASP.NET Core. AutoMapper already in use for DTO mapping.
- [x] **II. Layered Architecture** — `IImageStorageService` defined in Application; `LocalImageStorageService` in Infrastructure. `IRestaurantService` extended with `AddImageAsync` / `RemoveImageAsync` in Application. Two new controller actions in API (`POST` and `DELETE` on `/restaurants/{id}/images`). `Restaurant.SetTags()` method added to Domain entity. Dependency direction: API → Application → Domain; Infrastructure → Domain. No cross-layer shortcuts.
- [x] **III. Backend-Only Tests** — Unit tests for `RestaurantService.UpdateAsync` (tag sync), `RestaurantService.AddImageAsync`, `RestaurantService.RemoveImageAsync`, and `LocalImageStorageService`. Integration tests for `POST /restaurants/{id}/images`, `DELETE /restaurants/{id}/images`, and `PUT /restaurants/{id}` (with extended DTO). No frontend tests.
- [x] **IV. Clean Code** — `LocalImageStorageService` single responsibility (file I/O). `TagManager.tsx` single responsibility (tag entry). `ImageRow.tsx` single responsibility (image slider). No magic constants — file extension allowlist defined as a named constant. `RestaurantTag` constructors enforce the standard-vs-custom invariant.
- [x] **V. DB Abstraction** — `IImageStorageService` interface in Application (no `System.IO` types in Application layer). EF Core `Include` chains for tags confined to `RestaurantRepository` in Infrastructure. `Restaurant.SetTags()` in Domain takes `IEnumerable<RestaurantTag>` — no ORM types.
- [x] **VI. Calibrated UX & Design System** — Sidebar cards use `$color-surface` + CSS gradient via custom properties cycling from `$color-primary` variants. Toggle switches are CSS-only (no third-party). All colours reference `tokens.scss` tokens; no hardcoded hex. No third-party UI component libraries. Gradient hover transitions are `transform` + `opacity` — purposeful and subtle.
- [x] **VII. Dependency Discipline** — Zero new NuGet packages (file upload uses built-in `IFormFile` + `System.IO`). Zero new npm packages (multi-select is a custom SCSS component built on native `<select multiple>` or checkbox list). All existing packages sufficient.

## Project Structure

### Documentation (this feature)

```text
specs/011-owner-manage-restaurant/
├── plan.md              ← this file
├── research.md          ← Phase 0 output
├── data-model.md        ← Phase 1 output
├── quickstart.md        ← Phase 1 output
├── contracts/
│   └── manage-restaurant-api.md  ← Phase 1 output
└── tasks.md             ← Phase 2 output (NOT created by /speckit.plan)
```

### Source Code (this feature touches)

```text
backend/
├── src/
│   ├── CravePlan.Domain/
│   │   └── Entities/
│   │       ├── Restaurant.cs               ← add SetTags() method
│   │       └── RestaurantTag.cs            ← add Id (PK), nullable TagId, CustomTagTypeId, CustomValue; refactor constructors
│   ├── CravePlan.Application/
│   │   ├── Interfaces/
│   │   │   ├── IRestaurantService.cs       ← add AddImageAsync(), RemoveImageAsync()
│   │   │   └── IImageStorageService.cs     ← new: SaveAsync(), DeleteAsync()
│   │   ├── Services/
│   │   │   └── RestaurantService.cs        ← UpdateAsync() extended with tag sync; add AddImageAsync(), RemoveImageAsync()
│   │   ├── DTOs/
│   │   │   └── Restaurants/
│   │   │       ├── RestaurantDetailDto.cs  ← add Tags: IReadOnlyList<RestaurantTagDto>
│   │   │       ├── UpdateRestaurantDto.cs  ← add TagIds, CustomTags
│   │   │       ├── RestaurantTagDto.cs     ← new
│   │   │       ├── UpdateCustomTagDto.cs   ← new
│   │   │       └── RemoveImageDto.cs       ← new: { ImageUrl: string }
│   │   └── Mapping/
│   │       └── RestaurantMappingProfile.cs ← add RestaurantTag → RestaurantTagDto mapping
│   ├── CravePlan.Infrastructure/
│   │   ├── Services/
│   │   │   └── LocalImageStorageService.cs ← new
│   │   ├── Data/
│   │   │   └── Repositories/
│   │   │       └── RestaurantRepository.cs ← GetByIdAsync + GetAllAsync: add tag Include chains
│   │   └── Migrations/
│   │       └── <timestamp>_AddImageEndpointsAndRestaurantTagExtension.cs  ← new
│   └── CravePlan.Api/
│       ├── Controllers/
│       │   └── RestaurantsController.cs    ← add POST + DELETE /restaurants/{id}/images
│       └── Program.cs                      ← register IImageStorageService; enable static files (if not already)
└── tests/
    ├── CravePlan.Application.Tests/
    │   └── Services/
    │       └── RestaurantServiceTests.cs   ← add tag sync + image add/remove unit tests
    └── CravePlan.Api.Tests/
        └── Controllers/
            └── RestaurantsControllerTests.cs ← add integration tests for new endpoints

frontend/
└── src/
    ├── types/
    │   └── index.ts                        ← add RestaurantTagDto, UpdateCustomTagDto; update RestaurantDetailDto, UpdateRestaurantDto
    ├── services/
    │   └── restaurantService.ts            ← add unpublishRestaurant(), uploadRestaurantImage(), deleteRestaurantImage()
    └── pages/
        └── Owner/
            ├── OwnerDashboard.tsx          ← replace manage placeholder with <ManageTab />
            └── ManageTab/
                ├── ManageTab.tsx
                ├── ManageTab.module.scss
                ├── RestaurantSidebarCard.tsx
                ├── RestaurantSidebarCard.module.scss
                ├── RestaurantDetailsSection.tsx
                ├── RestaurantDetailsSection.module.scss
                ├── ImageRow.tsx
                ├── ImageRow.module.scss
                ├── ToggleSwitch.tsx
                ├── ToggleSwitch.module.scss
                ├── TagManager.tsx
                ├── TagManager.module.scss
                ├── TagChip.tsx
                └── TagChip.module.scss
```

**Structure Decision**: Full-stack web application. Backend uses the established four-project layered architecture (Domain / Application / Infrastructure / API). Frontend new components live under `pages/Owner/ManageTab/` as a self-contained sub-feature folder, consistent with the `PlanCard`, `PlanSelectionScreen`, and `OwnerDashboard` precedent.

## Complexity Tracking

> No Constitution violations. All design choices use existing patterns. Table left blank.
