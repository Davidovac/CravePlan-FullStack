# Implementation Plan: Admin & Owner Panel Fixes and Error Handling

**Branch**: `013-panel-fixes-error-handling` | **Date**: 2026-04-02 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/013-panel-fixes-error-handling/spec.md`

## Summary

Six targeted improvements to the admin and owner management panels:
1. Phone Number field added to admin user edit form (no DB migration — inherited from IdentityUser)
2. OwnerPlan gains a Plan navigation property; OwnerPlanDto gains PlanName; admin owners page shows names instead of IDs
3. Menu image (DishImageAssignment) deletion via a slider delete button in the Photos section
4. Menu section deletion via a Remove Section button in the section content editor
5. FormattedAddress converted from a stored field to a computed property on the Address value object
6. Error handling is consistent across all admin and owner panel forms via existing toast + readErrorMessage/readManageTabError pattern

## Technical Context

**Language/Version**: C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend
**Primary Dependencies**: ASP.NET Core, EF Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)
**Storage**: PostgreSQL (primary)
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)
**Target Platform**: Linux server + browser
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)
**Performance Goals**: No degradation to existing endpoints; new delete endpoints <200ms p95
**Constraints**: No new DB migrations unless strictly required (none required for this feature)
**Scale/Scope**: Admin and owner management panel screens only

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — All changes use existing stack: ASP.NET Core + EF Core + PostgreSQL (backend), React + SCSS (frontend). No new libraries introduced.
- [x] **II. Layered Architecture** — New service methods added to Application layer; new endpoints in API layer; domain entity changes in Domain; EF Core `.Include()` confined to Infrastructure repositories.
- [x] **III. Backend-Only Tests** — Test tasks will cover backend unit tests for Address computed property, OwnerPlanDto mapping, and new service methods. No frontend tests.
- [x] **IV. Clean Code** — Each service method does one thing. No magic values (fallback string "Unknown Plan" is a named constant candidate). No dead code.
- [x] **V. DB Abstraction** — New `.Include(x => x.Plan)` queries are in Infrastructure repository implementations only. `OwnerPlan.Plan` navigation property on domain entity is a C# reference, not an EF Core type.
- [x] **VI. Calibrated UX & Design System** — Delete buttons on images follow existing ImageRow UX pattern. Remove Section button follows existing button styles. No new UI libraries. Design tokens used consistently.
- [x] **VII. Dependency Discipline** — No new packages introduced.

**Post-design re-check**: All constitution principles remain satisfied. The navigation property addition to `OwnerPlan` is a standard C# reference, not an EF Core type. Computed property on `Address` does not introduce any new dependency.

## Project Structure

### Documentation (this feature)

```text
specs/013-panel-fixes-error-handling/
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
    │   └── Entities/
    │       ├── Address.cs                          # FormattedAddress: stored → computed
    │       └── OwnerPlan.cs                        # Add Plan? navigation property
    ├── CravePlan.Application/
    │   ├── DTOs/
    │   │   ├── Admin/
    │   │   │   ├── UpdateUserDto.cs                # Add PhoneNumber?
    │   │   │   └── UserDto.cs                      # Add PhoneNumber?
    │   │   └── OwnerPlans/
    │   │       └── OwnerPlanDto.cs                 # Add PlanName
    │   ├── Interfaces/
    │   │   └── IMenuService.cs                     # Add RemoveDishImageAsync, DeleteSectionAsync
    │   ├── Mapping/
    │   │   └── PlanMappingProfile.cs               # Map OwnerPlan.Plan.Name → PlanName
    │   └── Services/
    │       ├── AdminUserService.cs                 # Pass phoneNumber through
    │       └── MenuService.cs                      # Implement new delete methods
    ├── CravePlan.Infrastructure/
    │   ├── Identity/
    │   │   └── IdentityUserService.cs              # Set user.PhoneNumber in UpdateAsync
    │   ├── Data/
    │   │   └── IUserService.cs (Domain/Interfaces) # Add phoneNumber param
    │   └── Repositories/
    │       └── OwnerPlanRepository.cs (or UoW impl) # Add .Include(x => x.Plan)
    └── CravePlan.Api/
        └── Controllers/
            └── MenusController.cs                  # Add DeleteDishImage, DeleteSection endpoints

frontend/
└── src/
    ├── types/                                      # Update OwnerPlanDto, UserDto, UpdateUserDto
    ├── services/
    │   └── menuService.ts                          # Add deleteDishImageAssignment
    └── pages/
        ├── Admin/
        │   ├── AdminUsersPage.tsx                  # Add phone number field to edit form
        │   └── AdminOwnersPage.tsx                 # Show planName instead of planId
        └── Owner/ManageTab/
            ├── RestaurantDetailsSection.tsx        # Remove formattedAddress field
            └── MenusSection/
                ├── DishImageGallery.tsx            # Add delete button per image
                ├── PhotosSectionContent.tsx        # Wire delete handler
                └── MenuItemSectionContent.tsx      # Add Remove Section button
```

## Complexity Tracking

*No Constitution Check violations — table not applicable.*