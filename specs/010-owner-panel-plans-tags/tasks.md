# Tasks: Owner Panel, Plan Subscription & Seed Data

**Input**: Design documents from `specs/010-owner-panel-plans-tags/`
**Prerequisites**: plan.md ✅ spec.md ✅ research.md ✅ data-model.md ✅ contracts/ ✅ quickstart.md ✅

**Tests**: Backend only (Constitution III). Unit tests in `CravePlan.Application.Tests/` and `CravePlan.Domain.Tests/`; integration tests in `CravePlan.Api.Tests/`. No frontend tests.

**Organization**: Tasks grouped by user story for independent implementation and testing.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no in-progress dependencies)
- **[US#]**: User story this task belongs to
- Exact file paths included in every description

---

## Phase 1: Setup

**Purpose**: Migration scaffolding and enum that everything else depends on.

- [X] T001 Add `SubscriptionStatus.cs` enum (`Trial = 0`, `Active = 1`) to `backend/src/CravePlan.Domain/Enums/SubscriptionStatus.cs`
- [X] T002 Add `GetAllActiveAsync()` method signature to `backend/src/CravePlan.Domain/Interfaces/IPlanRepository.cs`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Seed migration and `GetAllActive` query path — required before US1 backend work and all frontend plan-card rendering.

**⚠️ CRITICAL**: US3 plan card rendering and US1 data verification both depend on this phase being complete.

- [X] T003 Implement `GetAllActiveAsync()` in `backend/src/CravePlan.Infrastructure/Data/Repositories/PlanRepository.cs` — query `WHERE IsActive = true ORDER BY Price ASC`
- [X] T004 Create EF Core migration `SeedPlansTagsAndTagTypes` in `backend/src/CravePlan.Infrastructure/Migrations/` — inserts 3 Plan records with deterministic GUIDs and `Features = { "trialDays": N }`, 7 TagType records, and 40 Tag records with slugs per research.md Decision 7; migration is rollback-safe via deterministic cleanup in `Down()`
- [X] T005 Add `GetAllActiveAsync()` to `backend/src/CravePlan.Application/Interfaces/IPlanService.cs` and implement in `backend/src/CravePlan.Application/Services/PlanService.cs` — delegate to repository, map to `PlanDto`
- [X] T006 Add `GET /api/plans/active` endpoint to `backend/src/CravePlan.Api/Controllers/PlansController.cs` — calls `IPlanService.GetAllActiveAsync()`, no auth required, returns `200 OK` with ordered array

**Checkpoint**: Migration applied, `GET /api/plans/active` returns 3 plans in price order. All US story backend work can now begin.

---

## Phase 3: User Story 1 — Seed Plans, TagTypes & Tags via Migration (Priority: P1)

**Goal**: The migration inserts all seed data; `GetAllActive` returns plans ordered by price. All subsequent features have their prerequisite data.

**Independent Test**: Apply migration to clean DB → query counts (3 plans, 7 tag types, 40 tags) → call `GET /api/plans/active` → verify order is Origin → Rising Force → Empire Builder.

### Backend Tests for User Story 1 (REQUIRED)

- [X] T007 [P] [US1] Add unit tests for `PlanService.GetAllActiveAsync` in `backend/tests/CravePlan.Application.Tests/Services/PlanServiceTests.cs` — verify: returns only `IsActive = true` plans, sorted ascending by price, empty result when no active plans
- [X] T008 [P] [US1] Add integration test for `GET /api/plans/active` in `backend/tests/CravePlan.Api.Tests/Controllers/PlansControllerTests.cs` — verify: `200 OK`, 3 items returned, order is correct (Origin/Rising Force/Empire Builder), each item has correct price/trialDays/maxRestaurants

### Verification for User Story 1

- [X] T009 [US1] Apply the migration locally (`dotnet ef database update`) and verify record counts via SQL as documented in `specs/010-owner-panel-plans-tags/quickstart.md` Section 1

**Checkpoint**: `GET /api/plans/active` is functional and tested. US2–US4 can now proceed.

---

## Phase 4: User Story 2 — Owner Panel Header Link (Priority: P2)

**Goal**: Authenticated Owner users see an "Owner Panel" icon in the header; no other role sees it.

**Independent Test**: Log in as Owner → header icon visible. Log in as Admin or Customer → icon absent.

### Implementation for User Story 2

- [X] T010 [P] [US2] Create `OwnerPanelIcon.tsx` SVG icon component in `frontend/src/components/icons/OwnerPanelIcon.tsx` — matches style of existing `AdminPanelIcon.tsx`
- [X] T011 [US2] Update `frontend/src/pages/Home/HomePage.tsx` — add conditional push of `owner-panel` utility control (identical pattern to `admin-panel` control) when `user?.role === "Owner"`; navigates to `/owner`

**Checkpoint**: Owner sees the header icon; non-owners do not. No panel routes needed yet.

---

## Phase 5: User Story 3 — Owner Plan Selection Gate (Priority: P3)

**Goal**: Owner with no active plan lands on a plan-selection screen showing 3 plan cards; clicking Subscribe creates the OwnerPlan and redirects to the dashboard.

**Independent Test**: Owner (no plan) → navigate to `/owner` → see 3 plan cards with correct data → click Subscribe → redirected to dashboard gate (P4 needed for full dashboard, but can verify redirect + API call).

### Backend Tests for User Story 3 (REQUIRED)

- [X] T012 [P] [US3] Add unit tests for `OwnerPanelService.GetStatusAsync` in `backend/tests/CravePlan.Application.Tests/Services/OwnerPanelServiceTests.cs` — verify: returns `HasActivePlan = false` when no active OwnerPlan; returns `HasActivePlan = true` with correct status string ("Trial" when `TrialEndsAt > UtcNow`, "Active" otherwise)
- [X] T013 [P] [US3] Add unit tests for `OwnerPanelService.SubscribeAsync` in `backend/tests/CravePlan.Application.Tests/Services/OwnerPanelServiceTests.cs` — verify: creates OwnerPlan with `TrialEndsAt = SubscribedAt + plan.TrialDays`; throws `ConflictException` when owner already has active plan; throws `NotFoundException` when plan not found; throws `NotFoundException` when owner not found
- [X] T014 [P] [US3] Add integration tests for `GET /api/owner/panel` and `POST /api/owner/panel/subscribe` in `backend/tests/CravePlan.Api.Tests/Controllers/OwnerPanelControllerTests.cs` — verify: `GET` returns `hasActivePlan: false` for new owner; `POST` returns `201` with correct `trialEndsAt`; `POST` returns `409` on double-subscribe; `POST` returns `404` for unknown planId; both endpoints return `401` without auth, `403` for non-Owner role

### Backend Implementation for User Story 3

- [X] T015 [P] [US3] Add DTOs: `OwnerPanelStatusDto.cs`, `ActiveOwnerPlanSummaryDto.cs`, `SubscribeToPlanDto.cs` in `backend/src/CravePlan.Application/DTOs/OwnerPanel/`
- [X] T016 [P] [US3] Create `IOwnerPanelService.cs` interface in `backend/src/CravePlan.Application/Interfaces/IOwnerPanelService.cs` — declare `GetStatusAsync(string userId)` and `SubscribeAsync(string userId, SubscribeToPlanDto dto)`
- [X] T017 [US3] Implement `OwnerPanelService.cs` in `backend/src/CravePlan.Application/Services/OwnerPanelService.cs` — `GetStatusAsync`: resolves `Owner` from `userId`, calls `IOwnerPlanRepository.GetActiveByOwnerIdAsync`, computes status string from `TrialEndsAt`; `SubscribeAsync`: checks for existing active plan (throws `ConflictException`), validates plan exists and is active (throws `NotFoundException`), creates `OwnerPlan` with `TrialEndsAt = DateTime.UtcNow.AddDays(plan.TrialDays)`, commits
- [X] T018 [US3] Register `IOwnerPanelService` / `OwnerPanelService` in DI in `backend/src/CravePlan.Api/Program.cs`
- [X] T019 [US3] Create `OwnerPanelController.cs` in `backend/src/CravePlan.Api/Controllers/OwnerPanelController.cs` — route `api/owner/panel`, `[Authorize(Roles = "Owner")]`; `GET /` calls `GetStatusAsync` (resolves userId from `User.FindFirstValue(ClaimTypes.NameIdentifier)`); `POST /subscribe` calls `SubscribeAsync`, returns `201 Created`; maps `ConflictException → 409`, `NotFoundException → 404`

### Frontend Implementation for User Story 3

- [X] T020 [P] [US3] Add `OwnerPanelStatusDto` and `ActivePlanDto` types to `frontend/src/types/index.ts`
- [X] T021 [P] [US3] Create `frontend/src/services/ownerPanelService.ts` — `getOwnerPanelStatus()` calls `GET /api/owner/panel`; `subscribeToPlan(planId)` calls `POST /api/owner/panel/subscribe`
- [X] T022 [P] [US3] Add `getActivePlans()` function to `frontend/src/services/planService.ts` — calls `GET /api/plans/active`
- [X] T023 [P] [US3] Create `frontend/src/pages/Owner/PlanCard.tsx` and `PlanCard.module.scss` — displays plan name, description, MaxRestaurants, MaxMenusPerRestaurant, price formatted as `"N.NNN RSD"`, "X-day free trial" label, and a Subscribe button; uses `$color-surface` card with soft shadow, `$color-primary` CTA button
- [X] T024 [US3] Create `frontend/src/pages/Owner/PlanSelectionScreen.tsx` and `PlanSelectionScreen.module.scss` — fetches active plans on mount, renders three `PlanCard` components, handles Subscribe click (calls `subscribeToPlan`, shows loading state, shows error toast on failure via `useToast`), calls `onSubscribed` callback with the returned `ActivePlanDto` on success
- [X] T025 [US3] Create `frontend/src/pages/Owner/OwnerPanelPage.tsx` and `OwnerPanelPage.module.scss` — fetches `getOwnerPanelStatus()` and `getActivePlans()` in parallel on mount; shows loading state; renders `PlanSelectionScreen` if `hasActivePlan = false`; renders `OwnerDashboard` if `hasActivePlan = true`; updates state to switch from selection to dashboard when `onSubscribed` fires
- [X] T026 [US3] Add `/owner` route with `OwnerGuard` (mirrors existing `AdminGuard` — checks `user?.role === "Owner"`, redirects to `/login` otherwise) in `frontend/src/router.tsx`

**Checkpoint**: Owner without a plan sees 3 plan cards, subscribes, is redirected to the owner panel page showing the dashboard gate pass; API returns 409 on double-subscribe.

---

## Phase 6: User Story 4 — Owner Dashboard Shell with Horizontal Tabs (Priority: P4)

**Goal**: Owner with an active plan sees a horizontal dashboard with Manage (default) and Analytics tabs; content areas are empty; design is visually distinct from admin panel.

**Independent Test**: Log in as owner with active subscription → navigate to `/owner` → horizontal tab bar visible with "Manage" active → click "Analytics" → tab switches → style is distinctly NOT the dark-sidebar admin layout.

### Implementation for User Story 4

- [X] T027 [P] [US4] Create `frontend/src/pages/Owner/OwnerDashboard.tsx` — renders horizontal tab bar with "Manage" and "Analytics" tabs; "Manage" is the default active tab on mount; each tab click switches active tab; each tab content area renders an empty placeholder `<section>` (no content yet)
- [X] T028 [US4] Create `frontend/src/pages/Owner/OwnerDashboard.module.scss` — horizontal layout (NOT sidebar), uses `$color-background` as page canvas, `$color-surface` card for tab content area, `$color-primary` underline/highlight on active tab, soft shadow on content card; style must be visually distinct from `admin.scss`'s dark sidebar grid

**Checkpoint**: Full owner panel flow functional end-to-end: header icon → plan gate (if needed) → horizontal dashboard with switchable empty tabs.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Responsiveness, error boundary, and quickstart validation.

- [X] T029 [P] Verify responsive behaviour of plan cards in `frontend/src/pages/Owner/PlanCard.module.scss` — cards must stack vertically on mobile, display as 3-column grid on desktop
- [X] T030 [P] Verify responsive behaviour of `OwnerDashboard.module.scss` — tab bar must remain usable on mobile (scrollable or wrapping)
- [X] T031 Run the full quickstart validation from `specs/010-owner-panel-plans-tags/quickstart.md` — verify all 7 sections pass end-to-end
- [X] T032 Run `dotnet test` from `backend/` — confirm all new and existing tests pass with zero failures

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies — start immediately
- **Phase 2 (Foundational)**: Depends on Phase 1; blocks US1 verification and all plan-card rendering
- **Phase 3 (US1)**: Depends on Phase 2 completion
- **Phase 4 (US2)**: Depends on Phase 1 (icon exists); independent of Phase 2/3
- **Phase 5 (US3)**: Depends on Phase 2 (active plans API) and Phase 4 (header link exists)
- **Phase 6 (US4)**: Depends on Phase 5 (OwnerPanelPage and gate logic in place)
- **Phase 7 (Polish)**: Depends on Phases 3–6

### User Story Dependencies

- **US1**: Phase 2 must complete first (migration and `GetAllActive` are Phase 2)
- **US2**: Can start immediately after Phase 1 (icon + HomePage change only)
- **US3**: Requires Phase 2 (`GET /api/plans/active`) and US2 (route must exist via T026)
- **US4**: Requires US3 (`OwnerPanelPage` gate must be in place to host the dashboard)

### Parallel Opportunities

Within Phase 2: T003–T006 can be split — T003 (Infrastructure) can land independently of T004 (Migration), T005 (Application), T006 (API).

Within Phase 5:
- T012, T013, T014 (backend tests) run in parallel
- T015, T016, T020, T021, T022 (DTOs + interfaces + frontend types + services) run in parallel
- T017, T018 (service impl + DI registration) after T016
- T019 (controller) after T017 + T018
- T023 (PlanCard) after T020 + T022
- T024 (PlanSelectionScreen) after T023
- T025 (OwnerPanelPage) after T024

Within Phase 6: T027 and T028 are the same logical unit but T027 (TSX) can be drafted before T028 (SCSS) is finalised.

---

## Parallel Example: User Story 3

```
# Backend team and frontend team can work in parallel once Phase 2 is done:

Backend stream:
  T015 (DTOs) → T016 (interface) → T017 (service) → T018 (DI) → T019 (controller)
  T012, T013, T014 (tests — in parallel with implementation stream)

Frontend stream:
  T020, T021, T022 (types + services) — in parallel
  T023 (PlanCard) → T024 (PlanSelectionScreen) → T025 (OwnerPanelPage) → T026 (router)
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 + Phase 2 → seed data in DB, `GET /api/plans/active` working
2. Complete Phase 3 (US1 tests + verification)
3. **STOP AND VALIDATE**: `GET /api/plans/active` returns 3 ordered plans; counts confirmed in DB
4. Deploy/demo seed data

### Incremental Delivery

1. Phase 1 + Phase 2 → seed data + `GetAllActive` API (foundation)
2. Phase 3 (US1) → data verified ✓
3. Phase 4 (US2) → Owner header link visible ✓
4. Phase 5 (US3) → Owner plan selection + subscribe flow ✓
5. Phase 6 (US4) → Owner dashboard shell with tabs ✓
6. Phase 7 (Polish) → responsive + all tests green ✓

Each increment is independently demonstrable.

---

## Notes

- **OwnerPlan** (not "OwnerSubscription") is the domain entity — use `OwnerPlan` throughout
- Subscription status ("Trial"/"Active") is **computed** from `IsActive + TrialEndsAt` — do NOT add a DB column
- All SCSS colours must come from `frontend/src/styles/tokens.scss` — no hardcoded hex values anywhere
- Price display format: Serbian thousands separator, e.g., `3000 → "3.000 RSD"` — use `Number.toLocaleString('sr-RS')` or a helper function
- Tag slugs are pre-defined in `research.md` Decision 7 — use those exact values in the migration seed
- Plan seed GUIDs must be hard-coded deterministic values — declare as named `const` at top of migration file
- The `[P]` marker means the task touches different files from other `[P]` tasks in the same phase and has no dependency on an incomplete prior task in that phase
