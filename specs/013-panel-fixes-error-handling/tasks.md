# Tasks: Admin & Owner Panel Fixes and Error Handling

**Input**: Design documents from `/specs/013-panel-fixes-error-handling/`
**Prerequisites**: plan.md ✓, spec.md ✓, research.md ✓, data-model.md ✓, contracts/api.md ✓, quickstart.md ✓

**Tests**: Backend only (xUnit + NSubstitute). No frontend test tasks per Constitution Principle III.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no shared dependencies with in-progress tasks)
- **[Story]**: Which user story this task belongs to (US1–US6)
- Exact file paths are included in each task description

---

## Phase 3: User Story 1 — Admin Edits User Phone Number (Priority: P1) 🎯 MVP

**Goal**: Admin can view, set, update, and clear a phone number for any user in the Edit User form.

**Independent Test**: Open admin panel → Users → Edit any user → enter a phone number → save → reopen form → phone number must be shown. Clear it → save → reopen → field must be empty.

### Backend Tests for User Story 1

- [X] T001 [P] [US1] Write unit test for `AdminUserService.UpdateAsync` verifying it passes `dto.PhoneNumber` to `IUserService.UpdateAsync` in `backend/tests/CravePlan.Application.Tests/Services/AdminUserServiceTests.cs`
- [X] T002 [P] [US1] Write integration test for `PUT /api/admin/users/{id}` verifying `phoneNumber` is accepted in request and returned in response in `backend/tests/CravePlan.Api.Tests/Controllers/AdminControllerTests.cs`

### Implementation for User Story 1

- [X] T003 [P] [US1] Add optional `string? phoneNumber = null` parameter to `UpdateAsync` signature in `backend/src/CravePlan.Domain/Interfaces/IUserService.cs`
- [X] T004 [P] [US1] Add `public string? PhoneNumber { get; init; }` to `UpdateUserDto` in `backend/src/CravePlan.Application/DTOs/Admin/UpdateUserDto.cs`
- [X] T005 [P] [US1] Add `public string? PhoneNumber { get; init; }` to `UserDto` in `backend/src/CravePlan.Application/DTOs/Admin/UserDto.cs`
- [X] T006 [US1] Update `IdentityUserService.UpdateAsync` to accept `string? phoneNumber = null` and assign `user.PhoneNumber = phoneNumber` before calling `_userManager.UpdateAsync` in `backend/src/CravePlan.Infrastructure/Identity/IdentityUserService.cs`
- [X] T007 [US1] Update `AdminUserService.UpdateAsync` to pass `dto.PhoneNumber` to `_userService.UpdateAsync` and map `PhoneNumber` onto the returned `UserDto` in `backend/src/CravePlan.Application/Services/AdminUserService.cs`
- [X] T008 [P] [US1] Add `phoneNumber?: string` to `UpdateUserDto` and `UserDto` TypeScript types in `frontend/src/types/index.ts` (or the equivalent types file)
- [X] T009 [US1] Add `phoneNumber: ""` to `emptyEditForm` and add a `<label>Phone Number<input .../></label>` field to the Edit User form in `frontend/src/pages/Admin/AdminUsersPage.tsx`; catch block already shows toast — no additional error handling needed

**Checkpoint**: Admin can add/update/clear a phone number for any user independently of other stories.

---

## Phase 4: User Story 2 — Admin Views Plan Names Instead of Plan IDs (Priority: P2)

**Goal**: Admin owners section displays the human-readable plan name (e.g., "Professional") instead of a UUID in both active plan and plan history areas.

**Independent Test**: Open admin panel → Owners → select any owner with an active plan and history → active plan section must show plan name string → plan history items must show plan name as bold heading.

### Backend Tests for User Story 2

- [X] T010 [P] [US2] Write unit test for AutoMapper `OwnerPlan → OwnerPlanDto` mapping verifying `PlanName` is populated from `Plan.Name` and falls back to `"Unknown Plan"` when `Plan` is null in `backend/tests/CravePlan.Application.Tests/Mapping/PlanMappingProfileTests.cs`
- [X] T011 [P] [US2] Write integration test that `GET /api/admin/owners` returns `OwnerPlanDto` objects containing a non-empty `planName` string in `backend/tests/CravePlan.Api.Tests/Controllers/AdminControllerTests.cs`

### Implementation for User Story 2

- [X] T012 [P] [US2] Add `public Plan? Plan { get; private set; }` navigation property to `OwnerPlan` entity in `backend/src/CravePlan.Domain/Entities/OwnerPlan.cs`
- [X] T013 [P] [US2] Add `public string PlanName { get; init; } = string.Empty;` to `OwnerPlanDto` in `backend/src/CravePlan.Application/DTOs/OwnerPlans/OwnerPlanDto.cs`
- [X] T014 [US2] Update `PlanMappingProfile` to add `.ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan != null ? s.Plan.Name : "Unknown Plan"))` on the `CreateMap<OwnerPlan, OwnerPlanDto>()` call in `backend/src/CravePlan.Application/Mapping/PlanMappingProfile.cs`
- [X] T015 [US2] Add `.Include(x => x.Plan)` to all three OwnerPlan query methods (`GetAllAsync`, `GetByIdAsync`, `GetActiveByOwnerIdAsync`) in the OwnerPlan repository implementation inside `backend/src/CravePlan.Infrastructure/` (locate the repository or UoW implementation for `IOwnerPlanRepository`)
- [X] T016 [P] [US2] Add `planName: string` to the `OwnerPlanDto` TypeScript type in `frontend/src/types/index.ts` (or equivalent)
- [X] T017 [US2] In `frontend/src/pages/Admin/AdminOwnersPage.tsx`, replace `selectedOwner.activePlan.planId` with `selectedOwner.activePlan.planName` (line ~197) and replace `plan.planId` with `plan.planName` in the plan history map (line ~212)

**Checkpoint**: Admin can see "Professional" (or any stored plan name) instead of a UUID everywhere the plan appears for an owner.

---

## Phase 5: User Story 3 — Owner Deletes a Menu Image (Priority: P2)

**Goal**: Each image in the menu Photos section slider shows a delete (×) button. Clicking it removes the image from the slider, deletes the `DishImageAssignment` record, and cleans up the `DishImage` entity and file if no other assignments remain.

**Independent Test**: Upload a dish image for a menu item → navigate to menu Photos section → click the delete button on the image → image disappears from slider → refresh page → image is still gone.

### Backend Tests for User Story 3

- [X] T018 [P] [US3] Write unit test for `MenuService.RemoveDishImageAsync` covering: (a) ownership verification throws `ForbiddenException` for wrong owner, (b) not-found throws `NotFoundException`, (c) orphan `DishImage` is deleted when no assignments remain, (d) orphan `DishImage` is retained when other assignments exist in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`
- [X] T019 [P] [US3] Write integration test for `DELETE /api/menus/{menuId}/dish-images/{assignmentId}` verifying 204 on success and 403 on unauthorized access in `backend/tests/CravePlan.Api.Tests/Controllers/MenusControllerTests.cs`

### Implementation for User Story 3

- [X] T020 [P] [US3] Add `Task RemoveDishImageAsync(Guid menuId, Guid assignmentId, string userId)` to `IMenuService` in `backend/src/CravePlan.Application/Interfaces/IMenuService.cs`
- [X] T021 [US3] Implement `RemoveDishImageAsync` in `backend/src/CravePlan.Application/Services/MenuService.cs`: load menu → verify owner → find `DishImageAssignment` by `assignmentId` where `MenuId == menuId` → remove assignment → if `DishImage` has no remaining assignments, delete `DishImage` entity and call file storage service to delete the file → `SaveChangesAsync`
- [X] T022 [US3] Add `DELETE` endpoint `[HttpDelete("{menuId:guid}/dish-images/{assignmentId:guid}")]` with `[Authorize(Policy = "OwnerOnly")]` that calls `_menuService.RemoveDishImageAsync` in `backend/src/CravePlan.Api/Controllers/MenusController.cs`
- [X] T023 [P] [US3] Add `export async function deleteDishImageAssignment(menuId: string, assignmentId: string): Promise<void>` calling `DELETE /menus/${menuId}/dish-images/${assignmentId}` in `frontend/src/services/menuService.ts`
- [X] T024 [P] [US3] Update `DishImageGallery` to accept `onDelete?: (assignmentId: string) => Promise<void>` prop and render a delete button (×) overlay on each image tile when `onDelete` is provided, matching the visual style of `ImageRow`'s delete buttons in `frontend/src/pages/Owner/ManageTab/MenusSection/DishImageGallery.tsx`
- [X] T025 [US3] Wire the delete handler in `PhotosSectionContent`: pass `onDelete` to `DishImageGallery` that calls `deleteDishImageAssignment(menu.id, assignmentId)` then reloads the gallery; wrap in try-catch with `addToast("error", readManageTabError(error))` in `frontend/src/pages/Owner/ManageTab/MenusSection/PhotosSectionContent.tsx`

**Checkpoint**: Owner can delete any dish image from the Photos slider independently of other stories.

---

## Phase 6: User Story 4 — Owner Removes a Menu Section (Priority: P3)

**Goal**: A "Remove Section" button appears near the Save button in the menu section content editor. Clicking it permanently deletes the section and all its items.

**Independent Test**: Create a menu section with at least one item → click "Remove Section" → section disappears from tabs → reload page → section is still absent.

### Backend Tests for User Story 4

- [X] T026 [P] [US4] Write unit test for `MenuService.DeleteSectionAsync` covering: (a) throws `NotFoundException` for missing section, (b) throws `ForbiddenException` if menu is not owned by user, (c) calls repository remove on the section in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`
- [X] T027 [P] [US4] Write integration test for `DELETE /api/menu-sections/{sectionId}` verifying 204 on success, 404 on missing, and 403 on unauthorized in `backend/tests/CravePlan.Api.Tests/Controllers/MenusControllerTests.cs`

### Implementation for User Story 4

- [X] T028 [P] [US4] Add `Task DeleteSectionAsync(Guid sectionId, string userId)` to `IMenuService` in `backend/src/CravePlan.Application/Interfaces/IMenuService.cs`
- [X] T029 [US4] Implement `DeleteSectionAsync` in `backend/src/CravePlan.Application/Services/MenuService.cs`: load section by `sectionId` → throw `NotFoundException` if absent → load the section's parent menu → verify the menu's restaurant is owned by `userId` → throw `ForbiddenException` if not → remove the section (EF Core cascade deletes child `MenuItem` records) → `SaveChangesAsync`
- [X] T030 [US4] Add `DELETE` endpoint `[HttpDelete("menu-sections/{sectionId:guid}")]` with `[Authorize(Policy = "OwnerOnly")]` that calls `_menuService.DeleteSectionAsync` in `backend/src/CravePlan.Api/Controllers/MenusController.cs`
- [X] T031 [US4] Add a "Remove Section" button positioned next to the Save button in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuItemSectionContent.tsx`: on click, call the existing `deleteMenuSection(menuId, sectionId)` from `menuService.ts`; on success, invoke a new `onSectionDeleted` callback prop so the parent (`MenusSection`) can reload menus and clear the active section; on error, call `addToast("error", readManageTabError(error))`
- [X] T032 [US4] Update `frontend/src/pages/Owner/ManageTab/MenusSection/MenusSection.tsx` to pass `onSectionDeleted` callback to `MenuItemSectionContent` that triggers a menu reload and clears `activeSectionKey`

**Checkpoint**: Owner can remove any section from a menu independently of other stories.

---

## Phase 7: User Story 5 — Owner Sees Auto-Formatted Address (Priority: P3)

**Goal**: The Formatted Address field is removed from the owner Details form. The backend computes it as `"[StreetAndNumber], [City] [PostalCode]"` from the three component fields. The owner form shows a read-only composed label.

**Independent Test**: Open owner manage panel → Details section → confirm no editable "Formatted Address" input exists. Update City to "Lyon" → save → displayed address must reflect the change.

### Backend Tests for User Story 5

- [X] T033 [P] [US5] Write unit tests for the `Address` computed `FormattedAddress` property in `backend/tests/CravePlan.Domain.Tests/Entities/AddressTests.cs` covering: (a) all three fields populated → `"StreetAndNumber, City PostalCode"`, (b) empty PostalCode → `"StreetAndNumber, City"`, (c) empty StreetAndNumber → `"City PostalCode"`, (d) all empty → returns empty string

### Implementation for User Story 5

- [X] T034 [US5] In `backend/src/CravePlan.Domain/Entities/Address.cs`: remove the `formattedAddress` constructor parameter and `ArgumentException.ThrowIfNullOrWhiteSpace(formattedAddress)` guard; remove `FormattedAddress = formattedAddress` assignment; add computed property: `public string FormattedAddress { get { var cityPostal = $"{City} {PostalCode}".Trim(); return string.Join(", ", new[] { StreetAndNumber, cityPostal }.Where(s => !string.IsNullOrWhiteSpace(s))); } }`
- [X] T035 [P] [US5] Update both `new Address(...)` call sites in `backend/src/CravePlan.Application/Services/RestaurantService.cs` (lines ~80 and ~105) to remove the 4th `dto.Address.FormattedAddress` argument
- [X] T036 [P] [US5] Remove `formattedAddress` from `UpdateRestaurantDto` address sub-type (if present) and keep it read-only in `AddressDto` response type in `frontend/src/types/index.ts` (or equivalent)
- [X] T037 [US5] In `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`: remove `formattedAddress` from form state; remove the Formatted Address `<input>` element; add a read-only `<p>` or `<span>` that renders the composed address: `` `${form.streetAndNumber}, ${form.city} ${form.postalCode}`.trim() ``; stop sending `formattedAddress` in the update API call

**Checkpoint**: Owner details form has no Formatted Address input. The composed address string is derived and displayed automatically.

---

## Phase 8: User Story 6 — Error Handling Audit (Priority: P1 cross-cutting)

**Goal**: Every non-search, non-filter form in the admin and owner panels shows contextual feedback on error. No backend exception is silently swallowed. All new components from US1–US5 follow the established error pattern.

**Independent Test**: In any admin or owner panel form, submit with a bad value or simulate a server error → a toast or inline message must appear. Correct and resubmit → error message clears and operation succeeds.

### Implementation for User Story 6

- [X] T038 [P] [US6] Audit all new backend service methods added in US3 and US4 (`RemoveDishImageAsync`, `DeleteSectionAsync`) to confirm they throw `NotFoundException` / `ForbiddenException` exclusively and never silently swallow errors or return null for failure cases — make any corrections in `backend/src/CravePlan.Application/Services/MenuService.cs`
- [X] T039 [P] [US6] Audit all new and modified frontend components from US1–US5 (`AdminUsersPage.tsx`, `DishImageGallery.tsx`, `PhotosSectionContent.tsx`, `MenuItemSectionContent.tsx`, `RestaurantDetailsSection.tsx`) to confirm every async operation is wrapped in try-catch with `addToast("error", readManageTabError(error))` or `addToast("error", readErrorMessage(error))` as appropriate — make any missing additions

**Checkpoint**: Zero silent failures across all admin and owner panel forms. All error paths produce visible user feedback.

---

## Polish & Cross-Cutting Concerns

- [X] T040 [P] Run `dotnet build` from `backend/` and confirm zero compile errors after all entity, DTO, interface, mapping, service, and controller changes
- [X] T041 [P] Verify EF Core cascade delete is configured for `MenuItem` on `MenuSection` deletion and `DishImageAssignment` on `DishImage` deletion in the `ApplicationDbContext` or entity type configurations in `backend/src/CravePlan.Infrastructure/Data/`
- [ ] T042 Run quickstart.md validation scenarios manually end-to-end against the running application: phone number save, plan name display, image delete, section remove, address format, error toast on bad input

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 3 (US1)**: No dependencies — can start immediately
- **Phase 4 (US2)**: No dependencies — can start immediately (independent of US1)
- **Phase 5 (US3)**: No dependencies — can start immediately (independent of US1, US2)
- **Phase 6 (US4)**: No dependencies — can start immediately; shares `IMenuService` file with US3 (T020/T028 both modify it — coordinate or batch)
- **Phase 7 (US5)**: No dependencies — can start immediately
- **Phase 8 (US6)**: Depends on all US1–US5 implementation tasks being complete
- **Polish**: Depends on all phases complete

### User Story Dependencies

- **US1 (P1)**: Fully independent
- **US2 (P2)**: Fully independent
- **US3 (P2)**: Fully independent; T020 and T028 both add to `IMenuService` — if worked together, batch the interface changes
- **US4 (P3)**: Fully independent; see above re: `IMenuService`
- **US5 (P3)**: Fully independent
- **US6 (P1)**: Verify-only; depends on US1–US5 completion

### Within Each User Story

- Backend interface changes → service implementation → controller endpoint
- Domain entity changes → service call site fixes
- TypeScript type changes before frontend component changes
- Tests written alongside implementation (TDD preferred for backend service methods)

### Parallel Opportunities

All tasks marked **[P]** within a phase can run simultaneously:
- T001 + T002 (US1 tests), T003 + T004 + T005 (US1 DTO/interface changes), T008 (frontend types) — all in parallel
- T010 + T011 (US2 tests), T012 + T013 (US2 entity/DTO), T016 (frontend types) — all in parallel
- T018 + T019 (US3 tests), T020 + T023 + T024 (US3 interface/frontend service/gallery) — all in parallel
- T026 + T027 (US4 tests), T028 (interface) — in parallel
- T033 (US5 tests), T035 + T036 (US5 call sites/frontend types) — in parallel with T034
- T038 + T039 (US6 audit tasks) — in parallel
- T040 + T041 (polish checks) — in parallel

---

## Parallel Example: User Story 3 (Menu Image Delete)

```bash
# Thread A — Backend
T018: Write unit tests for MenuService.RemoveDishImageAsync
T020: Add RemoveDishImageAsync to IMenuService          ← depends on T018 pass/fail check
T021: Implement RemoveDishImageAsync in MenuService     ← depends on T020
T022: Add DELETE endpoint in MenusController            ← depends on T021

# Thread B — Frontend (can start immediately)
T023: Add deleteDishImageAssignment to menuService.ts
T024: Add delete button to DishImageGallery             ← depends on T023
T025: Wire onDelete handler in PhotosSectionContent     ← depends on T024

# Integration
T019: Write integration test for DELETE endpoint        ← depends on T022
```

---

## Implementation Strategy

**MVP Scope** (suggested first increment): **US1 only** — phone number field is the most isolated change, touches the fewest files, and can be verified in minutes. Apply in this order: T003→T004→T005→T001→T006→T007→T002→T008→T009.

**Second increment**: **US5** — Address computed property is a pure backend domain change with no new endpoints or frontend complexity. Apply T033→T034→T035→T036→T037.

**Third increment**: **US2** — Plan name requires a navigation property and repository change but no new endpoint. Apply T010→T012→T013→T014→T015→T011→T016→T017.

**Fourth increment**: **US3 + US4** — These share `IMenuService`; batch the interface additions together. Apply T018→T019→T020→T028→T021→T029→T022→T030→T023→T024→T025→T031→T032→T026→T027.

**Final increment**: **US6 audit + Polish** — T038→T039→T040→T041→T042.

---

## Format Validation

All tasks follow the required checklist format:
- ✅ Every task starts with `- [ ]`
- ✅ Every task has a sequential ID (T001–T042)
- ✅ Parallelizable tasks are marked `[P]`
- ✅ User story phases have `[US1]`–`[US6]` labels on every task
- ✅ Every task includes an exact file path
