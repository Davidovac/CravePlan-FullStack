# Tasks: Thin Controllers, Error Middleware & Admin Panel

**Input**: Design documents from `/specs/008-thin-controllers-admin-panel/`
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅, quickstart.md ✅

**Tests**: Backend unit and integration tests are **required** for all backend work per Constitution Principle III. No frontend test tasks are created.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no incomplete dependencies)
- **[Story]**: Which user story this task belongs to (US1–US5)
- Exact file paths are included in every task description

---

## Phase 1: Setup

**Purpose**: Verify repository hygiene before any feature work begins (FR-005).

- [X] T001 Verify .gitignore covers `**/bin/` and `**/obj/` patterns for all nested .NET build outputs; add entries if missing from `.gitignore` at repository root

**Checkpoint**: Repository builds cleanly from a fresh checkout with no tracked build artifacts.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure required before ANY user story can be implemented. All five user stories depend on the domain exception types. ApplicationUser extension blocks admin user management (US3) and the invite flow (US3/US4).

**⚠️ CRITICAL**: No user story work begins until this phase is complete.

- [X] T002 Create abstract `DomainException` base class and four concrete exception types (`NotFoundException`, `ForbiddenException`, `ConflictException`, `BusinessRuleViolationException`) — each accepting a single `string message` — in `backend/src/CravePlan.Domain/Exceptions/`
- [X] T003 Extend `ApplicationUser` with `string FirstName`, `string LastName`, and `bool IsDeactivated` (default `false`) in `backend/src/CravePlan.Infrastructure/Identity/ApplicationUser.cs`
- [ ] T004 Generate EF Core migration `AddAdminUserFields` (adds three columns to `AspNetUsers`) and apply to local database from `backend/src/CravePlan.Infrastructure/`
- [X] T005 [P] Create `IEmailService` interface with `SendInviteAsync(string email, string firstName, string inviteUrl): Task` in `backend/src/CravePlan.Application/Interfaces/IEmailService.cs`
- [X] T006 Create `StubEmailService : IEmailService` that logs the invite URL to `ILogger` in development in `backend/src/CravePlan.Infrastructure/Identity/StubEmailService.cs`; register as `IEmailService` scoped in `backend/src/CravePlan.Api/Program.cs`

**Checkpoint**: Foundation ready — `dotnet build` passes, migration applied, all four exception types usable from any project layer.

---

## Phase 3: User Story 1 — Error-Handling Middleware & Thin Controllers (Priority: P1) 🎯 MVP

**Goal**: Replace all in-controller error switch expressions with a single `ErrorHandlingMiddleware` that maps domain exceptions to structured RFC 7807 ProblemDetails responses. Services return results directly; exceptions propagate to the middleware.

**Independent Test**: Trigger a known business error (e.g., assign a plan with a non-existent `planId`) and verify: correct HTTP status code, structured `ProblemDetails` body, no switch expression present in the calling controller.

### Backend Tests for User Story 1 (REQUIRED)

- [X] T007 [P] [US1] Write `ErrorHandlingMiddlewareTests` covering all four `DomainException` mappings and the generic 500 fallback in `backend/tests/CravePlan.Api.Tests/ErrorHandlingMiddlewareTests.cs`
- [ ] T008 [P] [US1] Update `CustomerServiceTests` and `AuthServiceTests` to assert thrown exceptions (`NotFoundException`, `ConflictException`) instead of deconstructed error tuples in `backend/tests/CravePlan.Application.Tests/`

### Implementation for User Story 1

- [X] T009 [P] [US1] Create `ErrorHandlingMiddleware` implementing the exception-to-ProblemDetails mapping table (NotFoundException→404, ForbiddenException→403, ConflictException→409, BusinessRuleViolationException→422, other→500 with server-only logging) in `backend/src/CravePlan.Api/Middleware/ErrorHandlingMiddleware.cs`
- [X] T010 [US1] Register `ErrorHandlingMiddleware` in `Program.cs` as the first middleware before `UseAuthentication`; verify request pipeline order in `backend/src/CravePlan.Api/Program.cs`
- [X] T011 [P] [US1] Refactor `CustomerService` — replace all `return (null, CustomerError.XYZ)` statements with `throw new NotFoundException(...)` or `throw new ConflictException(...)`; change method signatures from `Task<(T?, ErrorEnum?)>` to `Task<T>` in `backend/src/CravePlan.Application/Services/CustomerService.cs`
- [X] T012 [P] [US1] Refactor `OwnerService` — replace error tuple returns with domain exceptions; update `IOwnerService` interface signatures in `backend/src/CravePlan.Application/Services/OwnerService.cs` and `backend/src/CravePlan.Application/Interfaces/IOwnerService.cs`
- [X] T013 [P] [US1] Refactor `RestaurantService` — replace error tuple returns with `NotFoundException`, `ForbiddenException`, and `BusinessRuleViolationException`; update `IRestaurantService` interface signatures in `backend/src/CravePlan.Application/Services/RestaurantService.cs` and `backend/src/CravePlan.Application/Interfaces/IRestaurantService.cs`
- [X] T014 [P] [US1] Refactor `OwnerPlanService` — replace error tuple returns with domain exceptions; update `IOwnerPlanService` interface signatures in `backend/src/CravePlan.Application/Services/OwnerPlanService.cs` and `backend/src/CravePlan.Application/Interfaces/IOwnerPlanService.cs`
- [X] T015 [P] [US1] Remove all error switch expressions from `CustomersController` — replace with direct `return Ok(result)` / `return Created(...)` after service call in `backend/src/CravePlan.Api/Controllers/CustomersController.cs`
- [X] T016 [P] [US1] Remove all error switch expressions from `OwnersController`; return directly from service call in `backend/src/CravePlan.Api/Controllers/OwnersController.cs`
- [X] T017 [P] [US1] Remove all error switch expressions from `RestaurantsController` and any remaining controllers (`AuthController`, `PlansController`, etc.) in `backend/src/CravePlan.Api/Controllers/`

**Checkpoint**: All controllers contain zero switch expressions. Every error path is exercised via the middleware. `dotnet test` on `CravePlan.Api.Tests` passes.

---

## Phase 4: User Story 2 — OwnerPlan Assignment with planId Only (Priority: P1)

**Goal**: The client sends only `{ planId }` when assigning a plan to an owner. The backend resolves plan details, sets server-controlled timestamps (`StartedAt`, `AutoRenew`), and enforces assignment rules.

**Independent Test**: POST to `/api/owners/{ownerId}/plans` with `{ "planId": "<guid>" }` — verify the created `OwnerPlanDto` has `startedAt ≈ UTC now`; verify sending extra fields (e.g., `startedAt: "2020-01-01"`) has zero effect on the response.

### Backend Tests for User Story 2 (REQUIRED)

- [X] T018 [P] [US2] Write `OwnerPlanServiceTests` for planId-only assignment: verify plan is fetched from storage, `StartedAt` is set by service (`≈ UtcNow`), `AutoRenew` defaults to `true`, and active-plan conflict throws `ConflictException` in `backend/tests/CravePlan.Application.Tests/OwnerPlanServiceTests.cs`
- [ ] T019 [P] [US2] Write integration test for `POST /api/owners/{ownerId}/plans` accepting only `{ planId }`, returning 201 with `OwnerPlanDto`, and returning 404/409 on invalid planId/duplicate active plan in `backend/tests/CravePlan.Api.Tests/OwnersControllerTests.cs`

### Implementation for User Story 2

- [X] T020 [US2] Create `AssignPlanDto { Guid PlanId }` in `backend/src/CravePlan.Application/DTOs/OwnerPlans/AssignPlanDto.cs`; remove or archive `CreateOwnerPlanDto`
- [X] T021 [US2] Update `OwnerPlanService.CreateAsync` to accept `AssignPlanDto`: resolve full `Plan` from repository (throw `NotFoundException` if missing), set `StartedAt = DateTime.UtcNow`, `AutoRenew = true`, copy limits and features from the resolved plan in `backend/src/CravePlan.Application/Services/OwnerPlanService.cs`
- [X] T022 [US2] Update `OwnersController` POST plan endpoint to bind `AssignPlanDto`; resolve `OwnerId` from authenticated user claim (not from body) in `backend/src/CravePlan.Api/Controllers/OwnersController.cs`
- [X] T023 [P] [US2] Update `ownerPlanService.assignPlan` to POST only `{ planId: string }` to `/owners/${ownerId}/plans` in `frontend/src/services/ownerPlanService.ts`
- [X] T024 [P] [US2] Add `AssignPlanDto { planId: string }` TypeScript type to `frontend/src/types/index.ts`; remove `CreateOwnerPlanDto` (or alias to `AssignPlanDto` for any callers)

**Checkpoint**: Client contract contains exactly one field (`planId`). Existing plan-assignment flows work end-to-end, with server-controlled timestamps verified by the integration test.

---

## Phase 5: User Story 3 — Admin: User Management (Priority: P1)

**Goal**: Admin can search, create (invite flow), update, deactivate, and promote users from a protected Users section of the admin panel. All actions produce toast feedback.

**Independent Test**: Navigate to `/admin/users`, type a partial email — results filter within 400 ms. Click "Create User", fill form — check console for invite URL log. Click "Promote to Owner" — the user gains the Owner role and a confirmation toast appears.

### Backend Tests for User Story 3 (REQUIRED)

- [X] T025 [P] [US3] Write `AdminUserServiceTests` covering: search returns only matching users, `CreateInviteAsync` creates account and calls `IEmailService`, `UpdateAsync` throws `NotFoundException` for missing user, `DeactivateAsync` throws `BusinessRuleViolationException` for owner with active resources, `PromoteToOwnerAsync` throws `ConflictException` for already-owner in `backend/tests/CravePlan.Application.Tests/AdminUserServiceTests.cs`
- [ ] T026 [P] [US3] Write `AdminControllerTests` integration tests for all admin user endpoints (auth guard, 200/201/409/422 responses) in `backend/tests/CravePlan.Api.Tests/AdminControllerTests.cs`

### Implementation for User Story 3

- [X] T027 [P] [US3] Create admin request/response DTOs: `UserDto`, `CreateUserInviteDto`, `UpdateUserDto`, `UserSearchQueryDto` in `backend/src/CravePlan.Application/DTOs/Admin/` (see data-model.md §4 for field definitions)
- [X] T028 [US3] Create `IAdminUserService` interface with `GetAllAsync`, `GetByIdAsync`, `CreateInviteAsync`, `UpdateAsync`, `DeactivateAsync`, `PromoteToOwnerAsync` signatures in `backend/src/CravePlan.Application/Interfaces/IAdminUserService.cs`
- [X] T029 [US3] Implement `AdminUserService.GetAllAsync` with case-insensitive LIKE/contains filter on `FirstName`, `LastName`, `Email`; implement `GetByIdAsync` throwing `NotFoundException` when user not found in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T030 [US3] Implement `AdminUserService.CreateInviteAsync`: create `ApplicationUser`, generate password-reset token via `UserManager`, construct invite URL, call `IEmailService.SendInviteAsync`; throw `ConflictException` if email exists in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T031 [US3] Implement `AdminUserService.UpdateAsync` (update `FirstName`, `LastName`, `Email`) in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T032 [US3] Implement `AdminUserService.DeactivateAsync`: set `IsDeactivated = true`; guard against deactivating an Owner with ≥ 1 active restaurant or active `OwnerPlan` (throw `BusinessRuleViolationException` with descriptive message) in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T033 [US3] Implement `AdminUserService.PromoteToOwnerAsync`: assign `Owner` role via `UserManager`, create `Owner` record, throw `ConflictException` if already an Owner in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T034 [US3] Add `IsDeactivated` login guard in `IdentityUserService` (or equivalent auth service): throw `ForbiddenException("Account has been deactivated.")` before issuing token if `IsDeactivated = true` in `backend/src/CravePlan.Infrastructure/Identity/`
- [X] T035 [US3] Create `AdminController` with all user endpoints: `GET /api/admin/users`, `GET /api/admin/users/{id}`, `POST /api/admin/users`, `PUT /api/admin/users/{id}`, `POST /api/admin/users/{id}/deactivate`, `POST /api/admin/users/{id}/promote-owner`; apply `[Authorize(Policy = "AdminOnly")]` to the entire controller in `backend/src/CravePlan.Api/Controllers/AdminController.cs`
- [X] T036 [US3] Register `IAdminUserService → AdminUserService` (scoped) and define `AdminOnly` authorization policy (require `Administrator` role) in `backend/src/CravePlan.Api/Program.cs`
- [X] T037 [P] [US3] Create `useDebounce<T>(value: T, delay: number): T` hook in `frontend/src/hooks/useDebounce.ts`
- [X] T038 [P] [US3] Add `UserDto`, `CreateUserInviteDto`, `UpdateUserDto` TypeScript interfaces to `frontend/src/types/index.ts`
- [X] T039 [P] [US3] Create `adminService.ts` with user functions: `getUsers(query?)`, `getUserById(id)`, `createUser(dto)`, `updateUser(id, dto)`, `deactivateUser(id)`, `promoteToOwner(id)` — all using `apiClient` in `frontend/src/services/adminService.ts`
- [X] T040 [US3] Build `AdminUsersPage`: debounced search input (300 ms, `useDebounce`), user list table with columns (name, email, roles, deactivated), Create/Edit modal forms, Deactivate confirmation dialog, Promote to Owner button; call `ToastContext.showToast` on every action success and error in `frontend/src/pages/Admin/AdminUsersPage.tsx`

**Checkpoint**: Full user management lifecycle works end-to-end. Toast feedback visible on every action. Deactivated user cannot log in.

---

## Phase 6: User Story 4 — Admin: Owner Management (Priority: P2)

**Goal**: Admin can view all owners with plan history, assign a plan by `planId`, add feature overrides (validated against plan key space), and cancel an active plan.

**Independent Test**: Navigate to `/admin/owners`, select an owner, assign plan → 201 toast. Add feature override with valid key → success toast. Try override with invalid key → error toast. Cancel plan → success toast.

### Backend Tests for User Story 4 (REQUIRED)

- [ ] T041 [P] [US4] Write `AdminOwnerServiceTests` (or extend `OwnerPlanServiceTests`): assign plan creates OwnerPlan with server timestamps, `AddFeatureOverride` throws `BusinessRuleViolationException` for unknown key, cancel sets `IsCancelled = true` in `backend/tests/CravePlan.Application.Tests/`
- [ ] T042 [P] [US4] Extend `AdminControllerTests` with owner endpoint coverage: 200/201 success paths, 404 for unknown owner/plan, 422 for invalid override key in `backend/tests/CravePlan.Api.Tests/AdminControllerTests.cs`

### Implementation for User Story 4

- [X] T043 [P] [US4] Create `AdminOwnerDto` and `AddFeatureOverrideDto` in `backend/src/CravePlan.Application/DTOs/Admin/` (see data-model.md §4 for field definitions)
- [X] T044 [US4] Implement `OwnerPlan.AddFeatureOverride(string key, JsonElement value, IReadOnlyDictionary<string, JsonElement> planFeatures)` domain method: validate `key` exists in `planFeatures`, throw `BusinessRuleViolationException($"Feature key '{key}' is not valid for the assigned plan.")` if not; otherwise set `FeaturesOverrides[key] = value` in `backend/src/CravePlan.Domain/Entities/OwnerPlan.cs`
- [X] T045 [US4] Add `OwnerPlanService.AddFeatureOverrideAsync(Guid ownerPlanId, AddFeatureOverrideDto dto)` method; ensure `CancelAsync(Guid ownerPlanId)` exists (add if missing) in `backend/src/CravePlan.Application/Services/OwnerPlanService.cs`
- [X] T046 [US4] Extend `AdminController` with owner endpoints: `GET /api/admin/owners`, `GET /api/admin/owners/{ownerId}`, `POST /api/admin/owners/{ownerId}/plans`, `POST /api/admin/owners/{ownerId}/plans/{ownerPlanId}/cancel`, `POST /api/admin/owners/{ownerId}/plans/{ownerPlanId}/feature-overrides` in `backend/src/CravePlan.Api/Controllers/AdminController.cs`
- [X] T047 [P] [US4] Add `AdminOwnerDto` TypeScript interface and `AddFeatureOverrideDto` to `frontend/src/types/index.ts`
- [X] T048 [P] [US4] Add admin owner functions to `frontend/src/services/adminService.ts`: `getOwners()`, `getOwnerById(id)`, `assignOwnerPlan(ownerId, planId)`, `cancelOwnerPlan(ownerId, ownerPlanId)`, `addFeatureOverride(ownerId, ownerPlanId, dto)`
- [X] T049 [US4] Build `AdminOwnersPage`: owner list table, owner detail view with plan history timeline, assign-plan form (planId dropdown), feature override form (key from active plan feature list, value input), cancel-plan button; call `ToastContext.showToast` on every action success and error in `frontend/src/pages/Admin/AdminOwnersPage.tsx`

**Checkpoint**: Admin can manage the full owner plan lifecycle. Feature overrides with invalid keys are rejected with an error toast. Plan history renders all past plans with dates.

---

## Phase 7: User Story 5 — Admin Dashboard Shell & Placeholder Sections (Priority: P3)

**Goal**: Provide a fully navigable admin dashboard shell with a fixed sidebar. Core sections (Users, Owners) render their pages; Analytics, Feedback, and Reports render a styled "Coming Soon" placeholder.

**Independent Test**: Log in as admin → navigate to `/admin` → all five sidebar entries visible → click Analytics → "Coming Soon" card renders, no console errors → navigate back to Users → full page renders.

### Implementation for User Story 5

- [X] T050 [P] [US5] Create `AdminPlaceholderPage` accepting `sectionName: string` prop; render a centred card with the section name and "Coming Soon" text using design tokens in `frontend/src/pages/Admin/AdminPlaceholderPage.tsx`
- [X] T051 [P] [US5] Create `admin.scss` with sidebar layout (`$color-surface`, `$color-primary`, `$color-text`), admin card, admin table, and action button styles using only existing design-token SCSS variables in `frontend/src/styles/admin.scss`
- [X] T052 [US5] Create `AdminDashboard` shell — fixed sidebar with nav links to Users (`/admin/users`), Owners (`/admin/owners`), Analytics (`/admin/analytics`), Feedback (`/admin/feedback`), Reports (`/admin/reports`) and a main `<Outlet />` — import `admin.scss` in `frontend/src/pages/Admin/AdminDashboard.tsx`
- [X] T053 [US5] Add `AdminGuard` component (redirect to `/login` if role ≠ `Administrator`) and register `/admin/*` sub-route tree in `frontend/src/router.tsx`; wire each sub-route to `AdminUsersPage`, `AdminOwnersPage`, and `AdminPlaceholderPage` (×3)

**Checkpoint**: All five nav sections render without errors. `AdminGuard` redirects non-admin users. Placeholder sections are clearly labeled, not blank pages.

---

## Phase 8: Polish & Cross-Cutting Concerns

- [ ] T054 Audit all action handlers in `AdminUsersPage` and `AdminOwnersPage` — verify `ToastContext.showToast` is called on both success and error paths for every meaningful action (create, update, deactivate, promote, assign, cancel, override) in `frontend/src/pages/Admin/`
- [X] T055 Run full backend test suite (`dotnet test backend/CravePlan.sln`) and resolve any regressions introduced by the service exception refactoring

---

## Dependencies Graph

```
Phase 2 (Foundational)
  ↓ T002 (exceptions) → all of Phase 3, 4, 5, 6
  ↓ T003+T004 (ApplicationUser) → Phase 5 (admin user management)
  ↓ T005+T006 (IEmailService) → T030 (invite flow)

Phase 3 US1 (middleware + service refactoring)
  ↓ T009-T017 → Phase 4 (controller pattern established)
  ↓ T011-T014 (services refactored) → Phase 4 T021 (OwnerPlanService update)

Phase 4 US2 (planId only)
  ↓ T020-T022 → Phase 6 T045+T046 (admin also uses AssignPlanDto)

Phase 5 US3 (admin users)
  ↓ T035+T036 (AdminController users, policy) → Phase 6 T046 (extends same controller)

Phase 6 US4 (admin owners)  ← independent of Phase 5 frontend but shares AdminController
Phase 7 US5 (shell)         ← can start T050+T051 during Phase 5; T052+T053 need T040+T049
```

**Key**: US3 and US4 share `AdminController.cs` on the backend — implement user endpoints (T035) first, then extend for owner endpoints (T046) to avoid merge conflicts.

---

## Parallel Execution Examples

### Within Phase 3 (US1):
```
Stream A: T007 (middleware tests) → T009 (middleware impl) → T010 (register)
Stream B: T011 (CustomerService) → T015 (CustomersController)
Stream C: T012 (OwnerService) → T016 (OwnersController)
Stream D: T013 (RestaurantService) → T017 (RestaurantsController)
Stream E: T014 (OwnerPlanService) [feeds Streams C+D]
Stream F: T008 (update existing tests) — runs concurrently with B/C/D
```

### Within Phase 5 (US3):
```
Stream A: T025 (unit tests) → T028 → T029-T033 (service impl)
Stream B: T026 (controller tests) → T035+T036 (controller + registration)
Stream C: T027 (backend DTOs) — feeds Streams A+B
Stream D: T037 (useDebounce hook) — fully independent
Stream E: T038 (frontend types) → T039 (adminService) → T040 (AdminUsersPage)
```

### Phase 7 (US5): T050 and T051 are fully independent of each other and of Phase 5/6 frontend work.

---

## Implementation Strategy

**MVP Scope (suggested first delivery)**: Complete Phase 2 + Phase 3 (US1).
This delivers the architectural refactoring (middleware, thin controllers) without any new features — a self-contained, reviewable change.

**Second delivery**: Phase 4 (US2) — close the OwnerPlan security gap.

**Third delivery**: Phase 5 (US3) + Phase 7 (US5) — admin panel shell + user management, fully navigable with placeholder sections for owners/analytics/feedback/reports.

**Fourth delivery**: Phase 6 (US4) — complete owner management within the admin panel.

---

## Format Validation

All tasks follow the required checklist format:
- ✅ Every task starts with `- [ ]`
- ✅ Every task has a sequential ID (T001–T055)
- ✅ `[P]` marker present only on parallelizable tasks
- ✅ `[US1]`–`[US5]` labels present on all Phase 3–7 tasks, absent on Phase 1/2/8
- ✅ Every task includes at least one explicit file path
