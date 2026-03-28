# Tasks: Admin Panel UX Improvements & Registration Fields

**Branch**: `009-admin-panel-ux-register` | **Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md)
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/admin-api.md, quickstart.md

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: US1–US5 map to user stories in spec.md

---

## Phase 1: Setup

**Purpose**: Add the shared design token needed by US1 and US2 before any user story work begins.

- [X] T001 Add `$color-danger: #C0392B` token to frontend/src/styles/tokens.scss (required by toggle button colour classes in US1 and US2)

**Checkpoint**: Token available — user story work can begin.

---

## Phase 3: User Story 1 - Toggle User/Owner Status with Opposite Button (Priority: P1) 🎯 MVP

**Goal**: Replace the ghost Deactivate button with a colour-coded toggle (Deactivate ↔ Activate); replace Promote with a toggle (Promote ↔ Demote). Each click replaces the button with its opposite, backed by new activate and demote API endpoints.

**Independent Test**: Log in as admin. Click Deactivate on an active user → button becomes green Activate, status shows Deactivated. Click Activate → button reverts to red Deactivate, status shows Active. Click Promote → button becomes Demote. Click Demote → button reverts to Promote.

### Backend — User Story 1

- [X] T002 [US1] Add `ActivateAsync(string id)` and `DemoteToUserAsync(string id)` method signatures to IAdminUserService in backend/src/CravePlan.Application/Interfaces/IAdminUserService.cs
- [X] T003 [US1] Implement `ActivateAsync` (sets IsDeactivated = false via UserManager) and `DemoteToUserAsync` (removes Owner role via UserManager) in AdminUserService in backend/src/CravePlan.Application/Services/AdminUserService.cs
- [X] T004 [US1] Add `POST /admin/users/{id}/activate` and `POST /admin/users/{id}/demote` action methods to AdminController returning 204 No Content in backend/src/CravePlan.Api/Controllers/AdminController.cs
- [X] T005 [P] [US1] Write unit tests for `ActivateAsync` (happy path, already-active guard, not-found) in backend/tests/CravePlan.Application.Tests/Services/AdminUserServiceTests.cs
- [X] T006 [P] [US1] Write unit tests for `DemoteToUserAsync` (happy path, no-role guard, not-found) in backend/tests/CravePlan.Application.Tests/Services/AdminUserServiceTests.cs
- [X] T007 [P] [US1] Write integration tests for `POST /admin/users/{id}/activate` and `POST /admin/users/{id}/demote` endpoints in backend/tests/CravePlan.Api.Tests/AdminControllerTests.cs

### Frontend — User Story 1

- [X] T008 [P] [US1] Add `activateUser(id: string)` and `demoteToUser(id: string)` functions (POST /admin/users/{id}/activate and /demote) to frontend/src/services/adminService.ts
- [X] T009 [P] [US1] Add `.admin-action-button--danger` (background: `$color-danger`, white text), `.admin-action-button--success` (background: `$color-accent`, white text), and `.admin-action-button--demote` (background: `$color-secondary`, white text) modifier classes to frontend/src/styles/admin.scss
- [X] T010 [US1] Update AdminUsersPage to render Deactivate/Activate toggle (`user.isDeactivated` drives label + class) and Promote/Demote toggle (`user.roles.includes('Owner')` drives label + class) calling activateUser/deactivateUser and promoteToOwner/demoteToUser in frontend/src/pages/Admin/AdminUsersPage.tsx

**Checkpoint**: US1 fully functional — activate/deactivate and promote/demote cycle works end-to-end.

---
## Phase 4: User Story 5 - Registration with Name and Phone Fields (Priority: P1)

**Goal**: Add FirstName and LastName as required fields and PhoneNumber as optional to the public registration form, persisting all three on the user account.

**Independent Test**: Open /register. Verify three new fields visible. Submit without FirstName → validation error blocks submit. Fill required fields only (no phone) → success. Verify stored user has first/last name populated.

### Backend — User Story 5

- [X] T011 [P] [US5] Add `FirstName` ([Required][MaxLength(100)]), `LastName` ([Required][MaxLength(100)]), and `PhoneNumber` (optional, no annotation) properties to RegisterRequestDto in backend/src/CravePlan.Application/DTOs/Auth/RegisterRequestDto.cs
- [X] T012 [US5] Update `RegisterAsync` in AuthService to assign `FirstName`, `LastName`, and `PhoneNumber` on the new `ApplicationUser` before calling `_userManager.CreateAsync` in backend/src/CravePlan.Infrastructure/Identity/AuthService.cs
- [X] T013 [P] [US5] Write unit tests for `RegisterAsync` with name and phone fields (required validation, optional phone, successful save) in backend/tests/CravePlan.Application.Tests/
- [X] T014 [P] [US5] Write integration tests for `POST /auth/register` with firstName, lastName, phoneNumber in backend/tests/CravePlan.Api.Tests/AuthControllerTests.cs

### Frontend — User Story 5

- [X] T015 [P] [US5] Extend `RegisterPayload` interface and `registerUser()` call signature with `firstName: string`, `lastName: string`, `phoneNumber?: string` in frontend/src/services/authService.ts
- [X] T016 [US5] Add firstName, lastName (required), and phoneNumber (optional) controlled input fields with appropriate labels, validation, and state variables to RegisterPage in frontend/src/pages/Register/RegisterPage.tsx

**Checkpoint**: US5 functional — register with name captures data; submit without name shows error; phone optional.

---

## Phase 5: User Story 2 - Interactive Element Polish & Disabled State Styling (Priority: P2)

**Goal**: Every interactive element in the admin panel shows a visible hover effect beyond cursor change. Action buttons that are unavailable get a muted gray style with no pointer cursor and blocked clicks.

**Independent Test**: Hover over any action button — visible transition plays (opacity/lift). Hover over table row — background highlight appears. Select an owner with no active plan — Cancel Plan button shows gray background, cursor:not-allowed, and clicking does nothing.

### Frontend — User Story 2 (CSS only)

- [X] T017 [US2] Add smooth hover transition CSS to .admin-action-button (transform: translateY(-2px), box-shadow lift, transition property) and .admin-list__item (background highlight) in frontend/src/styles/admin.scss
- [X] T018 [US2] Add `.admin-action-button:disabled, button[disabled]` CSS rule with `background: rgba(42, 42, 42, 0.15)`, `color: rgba(42, 42, 42, 0.4)`, `cursor: not-allowed`, and `transform: none` to frontend/src/styles/admin.scss

**Checkpoint**: US2 functional — all buttons have visible hover feedback; disabled buttons are clearly muted.

---

## Phase 6: User Story 3 - Table Layout & Row-Height Stability (Priority: P2)

**Goal**: Admin Users and Owners tables maintain a fixed row height regardless of cell content changes. Overflowing text is replaced by ellipsis with full text visible on tooltip hover. All cells from Email to Status are vertically centered.

**Independent Test**: Change a user status — row height stays constant. Add or view a long email — cell shows ellipsis, hover shows full text tooltip. Inspect cells Email through Status — all vertically centered.

### Frontend — User Story 3 (CSS + TSX)

- [X] T019 [US3] Apply `table-layout: fixed`, fixed `height` on `.admin-table tr`, `max-width` per column, `overflow: hidden`, `white-space: nowrap`, `text-overflow: ellipsis`, and `vertical-align: middle` on `.admin-table th, .admin-table td` in frontend/src/styles/admin.scss
- [X] T020 [P] [US3] Add `title={user.email}` and `title={user.firstName + ' ' + user.lastName}` attributes to relevant td cells in AdminUsersPage in frontend/src/pages/Admin/AdminUsersPage.tsx
- [X] T021 [P] [US3] Add `title` attributes for owner email and name in the owner list items and any table-like display in AdminOwnersPage in frontend/src/pages/Admin/AdminOwnersPage.tsx

**Checkpoint**: US3 functional — tables stable under content changes, truncation with tooltip works.

---
## Phase 7: User Story 4 - Admin Panel Navigation Link in Header (Priority: P3)

**Goal**: A logged-in admin sees a third utility icon in the app header linking to the admin panel. Non-admin users do not see this icon.

**Independent Test**: Log in as admin — third icon visible in header, clicking navigates to /admin. Log in as non-admin — icon absent.

### Frontend — User Story 4

- [X] T022 [P] [US4] Create AdminPanelIcon SVG component (a simple grid or shield icon) in frontend/src/components/icons/AdminPanelIcon.tsx
- [X] T023 [P] [US4] In HomePage, import useAuth and useNavigate; conditionally push admin panel utilityControl entry (id: 'admin-panel', ariaLabel: 'Admin panel', icon: <AdminPanelIcon />) into the utilityControls array when user?.role === 'Administrator' in frontend/src/pages/Home/HomePage.tsx

**Checkpoint**: US4 functional — admin icon visible for admin users only, navigates to admin panel.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Final verification and consistency pass.

- [ ] T024 [P] Verify all admin button colour modifiers (--danger, --success, --demote) render correctly in both light/default theme across Users and Owners tables in frontend/src/styles/admin.scss
- [X] T025 Run `dotnet test` in backend/ and confirm all unit and integration tests pass (no regressions in existing AdminControllerTests.cs and AuthControllerTests.cs)
- [ ] T026 Follow quickstart.md to validate all 6 feature verification scenarios end-to-end

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **US1 (Phase 3)**: Depends on Phase 1 (needs `$color-danger` token)
- **US5 (Phase 4)**: Independent of Phase 1 — can start alongside Phase 1
- **US2 (Phase 5)**: Depends on Phase 1 (token) and US1 (button classes defined)
- **US3 (Phase 6)**: Can start after Phase 1; independent of US1 and US5
- **US4 (Phase 7)**: Fully independent; can start any time
- **Polish (Phase 8)**: Depends on all desired stories being complete

### User Story Dependencies

- **US1 (P1)**: Must complete before US2 (US2 adds hover to US1's button classes)
- **US5 (P1)**: Fully independent of all other stories
- **US2 (P2)**: Depends on US1 button classes existing in admin.scss
- **US3 (P2)**: Independent of US1 and US5; modifies admin.scss table rules and adds title attributes
- **US4 (P3)**: Fully independent; only touches HomePage.tsx and a new icon component

### Within Each User Story

- Backend interface → service implementation → controller endpoints (sequential)
- Backend unit tests [P] with integration tests [P] (different files, parallel)
- Frontend service [P] runs in parallel with backend service implementation (different codebases)
- Frontend UI depends on frontend service being complete

---

## Parallel Opportunities

### Parallel Example: User Story 1 Backend

  # After T003 (AdminUserService) is complete, run in parallel:
  Task T005: Unit tests for ActivateAsync
  Task T006: Unit tests for DemoteToUserAsync
  Task T007: Integration tests for /activate + /demote
  # While backend T004 (AdminController) runs:
  Task T008: Frontend adminService.ts (different codebase)
  Task T009: admin.scss button colour classes (different file)

### Parallel Example: US5 Backend + US4 Frontend

  # US5 and US4 are completely independent:
  Developer A: T011→T012→T013+T014 (US5 backend)
  Developer B: T015→T016 (US5 frontend)
  Developer C: T022+T023 (US4 frontend)

---

## Implementation Strategy

### MVP Scope (P1 stories only)

1. Phase 1: Setup (T001)
2. Phase 3: US1 Toggle Buttons (T002–T010)
3. Phase 4: US5 Registration (T011–T016)
4. **Stop and validate**: Both P1 stories independently tested
5. Deploy/demo if ready

### Incremental Delivery

1. Phase 1 + Phase 3 (US1) → Admin toggle buttons work + tests pass
2. Phase 4 (US5) → Registration with name fields works + tests pass
3. Phase 5 (US2) → Admin panel interaction polish complete
4. Phase 6 (US3) → Table stability and truncation complete
5. Phase 7 (US4) → Admin header icon added
6. Phase 8 → Full end-to-end validation via quickstart.md
