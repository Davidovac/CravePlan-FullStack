# Tasks: Owner Panel — Tables Section

**Input**: Design documents from `/specs/015-owner-panel-tables/`
**Branch**: `015-owner-panel-tables`
**Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Data Model**: [data-model.md](data-model.md)
**Contracts**: [contracts/api.md](contracts/api.md) | **Quickstart**: [quickstart.md](quickstart.md)

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no sequential dependency)
- **[US1/2/3]**: Which user story this task belongs to
- Setup and Foundational tasks carry no story label

---

## Phase 1: Setup

**Purpose**: Tiny frontend foundation additions that carry no dependencies and can be completed before any user story work begins.

- [X] T001 [P] Add `$color-table-group-bg: #C97B2A` token in `frontend/src/styles/tokens.scss` after existing colour tokens, with an inline comment: `// Tables section — muted amber-gold accordion group background`
- [X] T002 [P] Verify `TableDto` shape matches backend (especially `placedAt: number`) and add `TableBatch` and `SaveTableBatchRequest` interfaces in `frontend/src/types/index.ts`

**Checkpoint**: SCSS token and TypeScript types committed. All subsequent frontend tasks can reference them.

---

## Phase 2: Foundational (All Backend)

**Purpose**: All backend domain extensions, DTOs, service, repository, DI wiring, and API endpoints. Every frontend user story depends on this phase being complete; no story frontend work touches the backend.

**⚠️ CRITICAL**: All three user stories share the same `ITableRepository`, `TableService`, and controller endpoints created here.

- [X] T003 Add `GetByRestaurantIdAsync(Guid restaurantId)` and `GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement)` signatures to `backend/src/CravePlan.Domain/Interfaces/ITableRepository.cs`
- [X] T004 [P] Create `TableDto` record with `Id`, `RestaurantId`, `MaxGuests`, `MinGuests`, `PlacedAt` (int), `SmokingArea`, `Code`, `ReservableFrom` (string?), `ReservableTo` (string?) in `backend/src/CravePlan.Application/DTOs/Tables/TableDto.cs`
- [X] T005 [P] Create `UpdateTableBatchDto` record with `BatchIds` (IReadOnlyList<Guid>?), `TableCount`, `PlacedAt` (int), `MaxGuests`, `MinGuests`, `SmokingArea`, `IsRegularTimes`, `ReservableFrom` (TimeOnly?), `ReservableTo` (TimeOnly?) in `backend/src/CravePlan.Application/DTOs/Tables/UpdateTableBatchDto.cs`
- [X] T006 [P] Add `Table → TableDto` AutoMapper mapping with explicit `PlacedAt` cast to `int` and `TimeOnly?` to `"HH:mm:ss"` string projection for `ReservableFrom`/`ReservableTo` in `backend/src/CravePlan.Application/MappingProfiles/RestaurantMappingProfile.cs`
- [X] T007 [P] Create `ITableService` interface with `GetByRestaurantIdAsync(Guid restaurantId)` and `SaveBatchAsync(Guid restaurantId, UpdateTableBatchDto dto)` in `backend/src/CravePlan.Application/Interfaces/ITableService.cs`
- [X] T008 Implement `GetByRestaurantIdAsync` and `GetByRestaurantAndPlacementAsync` as EF Core `.Where(...).OrderBy(t => t.Code).ToListAsync()` queries in `backend/src/CravePlan.Infrastructure/Data/Repositories/TableRepository.cs` (depends on T003)
- [X] T009 Create `TableService` implementing `ITableService` with: `GetByRestaurantIdAsync` (fetch + AutoMapper), `SaveBatchAsync` (create vs. edit branch on `BatchIds`), private `GenerateCode(TablePlacement, int seq)`, private `GetNextSeqNumberAsync`, private `CreateBatchInternalAsync`, private `ReconcileCountAsync` (equal/greater/lesser count cases + placement-change short-circuit) in `backend/src/CravePlan.Application/Services/TableService.cs` (depends on T003–T007)
- [X] T010 Register `services.AddScoped<ITableService, TableService>()` in `backend/src/CravePlan.Infrastructure/DependencyInjection.cs` (depends on T009)
- [X] T011 Add `ITableService` constructor injection and `[HttpGet("{id:guid}/tables")]` + `[HttpPut("{id:guid}/tables")]` endpoints with `OwnerOnly` policy and existing ownership-verification pattern in `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs` (depends on T007, T010)

### Backend Tests (required — cover all stories)

- [X] T012 [P] Unit tests for `Table` domain entity: constructor guards (negative `maxGuests`, `minGuests > maxGuests`, inverted time window) and `Update()` leaves `Code`/`Id` unchanged in `backend/tests/CravePlan.Domain.Tests/TableTests.cs`
- [X] T013 [P] Application unit tests for `TableService`: `SaveBatchAsync` create generates correct count and codes; count-up updates existing + adds continuation codes; count-down deletes highest-seq records; placement change deletes old + creates new; `GetNextSeqNumberAsync` returns 1 when no tables exist and `max + 1` otherwise in `backend/tests/CravePlan.Application.Tests/TableServiceTests.cs` (depends on T009)
- [X] T014 [P] API integration tests for `GET /api/restaurants/{id}/tables` → 200 with ordered list; 403 when not owner; `PUT /api/restaurants/{id}/tables` create → 200 with new records; PUT invalid payload → 400; PUT edit reconcile → 200 with updated list in `backend/tests/CravePlan.Api.Tests/TablesControllerTests.cs` (depends on T011)

**Checkpoint**: All backend endpoints respond correctly, tests pass. Frontend user story work can now begin.

---

## Phase 3: User Story 1 — Create a Batch of Tables via Form (Priority: P1) 🎯 MVP

**Goal**: An owner selects placement, enters count, picks seats, optionally sets smoking / custom times, and clicks Save. The backend creates `N` table records with auto-generated codes; the right panel updates to show the new batch card.

**Independent Test**: Select any restaurant, fill the form with a valid placement, count ≥ 1, and a seats option. Click Save. Verify exactly `N` table records are created with the correct `{placementIndex}-{NN}` codes, matching capacity and smoking values, and that the batch card appears in the right panel. Verify the form resets to defaults after a successful save.

### Implementation for User Story 1

- [X] T015 [P] [US1] Create `tableService.ts` with `getTables(restaurantId)` (GET) and `saveTables(restaurantId, dto)` (PUT) using `axiosInstance` in `frontend/src/services/tableService.ts` (depends on T002)
- [X] T016 [P] [US1] Create `TablesSection.tsx` as a two-panel container: `tables` state, `selectedBatch` state, `useEffect([restaurantId])` → `getTables`, `handleSaved(updatedTables)` → setState + reset batch, `handleCardClick(batch)` → setSelectedBatch in `frontend/src/pages/Owner/ManageTab/TablesSection/TablesSection.tsx` (depends on T002, T015)
- [X] T017 [P] [US1] Create `TablesSection.module.scss` with two-column flex layout, section heading style, `SECTION 4` label style, and panel container styles matching existing Manage tab section conventions in `frontend/src/pages/Owner/ManageTab/TablesSection/TablesSection.module.scss`
- [X] T018 [US1] Create `TableForm.tsx` with: `SEAT_OPTIONS` constant, `parseSeatOption` helper, all 6 controlled inputs (placement `<select>`, count `<input type="number">`, seats `<select>`, smoking `<input type="checkbox">`, regular-times `<input type="checkbox">`, two `<input type="time">` disabled when `isRegularTimes`), full create-mode save validation and `saveTables` call → `onSaved(result)`, form reset on success in `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.tsx` (depends on T015, T002)
- [X] T019 [P] [US1] Create `TableForm.module.scss` with field label styles (warm-grey/orange hierarchy), input border-radius, disabled time input dimming, and Save button styled as orange/amber filled matching existing Manage tab Save buttons in `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.module.scss` (depends on T001)
- [X] T020 [US1] Add `<TablesSection restaurantId={activeRestaurant?.id ?? null} />` as Section 4 block in `frontend/src/pages/Owner/ManageTab/ManageTab.tsx` with section label "SECTION 4" and heading "Tables" following the same pattern as Sections 1–3 (depends on T016, T017)

**Checkpoint**: User Story 1 fully functional. Owner can create a table batch end-to-end: form → POST → batch card in accordion. Form resets after save.

---

## Phase 4: User Story 2 — Browse Table Groups in Accordion View (Priority: P2)

**Goal**: Right panel shows one accordion group per occupied placement. Groups expand/collapse exclusively with 280ms animation. Each card shows tables count, seats, time descriptor, and smoking status. Empty state renders when no tables exist, matching the left panel height.

**Independent Test**: Load the section with at least two placement groups. Click Group A — it expands. Click Group B — Group A collapses first, then Group B expands. Click Group B again — it collapses. With a restaurant with no tables, verify the empty-state paragraph "No table groups yet" appears at the same visual height as the form panel.

### Implementation for User Story 2

- [X] T021 [P] [US2] Create `TableBatchCard.tsx` displaying `Tables: {batch.tableCount}`, `Seats: {seats string}`, time descriptor ("Regular times" or `"HH:MM – HH:MM"` formatted from `reservableFrom`/`reservableTo`), and smoking indicator label in `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableBatchCard.tsx` (depends on T002)
- [X] T022 [P] [US2] Create `TableBatchCard.module.scss` with rounded corners (`$radius-card`), box shadow (`$shadow-soft` or `$shadow-card`), white surface background, and card content typographic styles in `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableBatchCard.module.scss`
- [X] T023 [US2] Create `TableGroupsAccordion.tsx` with: batch-grouping logic (same `placedAt` + `maxGuests` + `minGuests` + `smokingArea` + `reservableFrom` + `reservableTo` → one `TableBatch`), `PLACEMENT_LABELS` constant (`{0: 'Indoor', 1: 'Bar', ...}`), `expandedPlacement: number | null` state, `handleToggle` (exclusive open), group header with placement label + chevron `↑`/`↓`, `max-height` accordion content area, empty-state paragraph when `tables.length === 0` in `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableGroupsAccordion.tsx` (depends on T021, T002)
- [X] T024 [P] [US2] Create `TableGroupsAccordion.module.scss` with `.groupContainer` using `$color-table-group-bg` background and `border-radius` on top-left corner, `.groupHeader` cursor-pointer style, `.groupContent` with `overflow: hidden; max-height: 0; transition: max-height 280ms ease-in-out` and `.expanded` class setting `max-height: 2000px`, and `.emptyState` min-height alignment in `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableGroupsAccordion.module.scss` (depends on T001)
- [X] T025 [US2] Add `<TableGroupsAccordion tables={tables} onCardClick={handleCardClick} />` to the right panel slot in `TablesSection.tsx` in `frontend/src/pages/Owner/ManageTab/TablesSection/TablesSection.tsx` (depends on T016, T023)

**Checkpoint**: User Story 2 fully functional. Accordion renders all placement groups, exclusive open/close works with animation, empty state matches form height.

---

## Phase 5: User Story 3 — Edit an Existing Table Batch via Card Click (Priority: P3)

**Goal**: Clicking a batch card populates the form with exact batch values. Saving reconciles the record count (creates continuation records, or deletes the highest-seq records). Saving with a changed placement deletes old records and creates fresh ones under the new placement.

**Independent Test**: Click a known batch card — verify all 6 form fields (placement, count, seats option, smoking state, regular-times state, time values) match the stored batch. Change count from 3 to 5 and save — verify 2 new records exist with continued codes. Change count from 4 to 2 and save — verify 2 highest-code records are deleted. Change placement and save — verify old records gone and new ones created with fresh codes under the new placement.

### Implementation for User Story 3

- [X] T026 [US3] Add `useEffect([selectedBatch])` to `TableForm.tsx` — when `selectedBatch` is non-null: derive `seatOption` string from `minGuests`/`maxGuests`, set all 6 fields; when null: reset to form defaults in `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.tsx` (depends on T018)
- [X] T027 [US3] Update `TableForm.tsx` save-logic to include `batchIds: selectedBatch?.tableIds ?? null` in the `SaveTableBatchRequest` body, enabling backend edit/reconcile mode when a batch is selected in `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.tsx` (depends on T026)
- [X] T028 [US3] Verify `handleCardClick(batch: TableBatch)` wiring in `TablesSection.tsx` passes the selected batch from `TableGroupsAccordion` to `TableForm` so card click → form population works end-to-end in `frontend/src/pages/Owner/ManageTab/TablesSection/TablesSection.tsx` (depends on T016, T025, T026)

**Checkpoint**: All three user stories independently functional. Full management lifecycle: create → view → click card → edit → save → accordion updates.

---

## Final Phase: Polish & Cross-Cutting Concerns

- [X] T029 [P] Audit form validation error messages in `TableForm.tsx` — verify inline error placement, colour, and font weight are visually consistent with validation messages in other Manage tab sections in `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.tsx`
- [X] T030 [P] Verify accordion empty-state `minHeight` in `TablesSection.module.scss` or `TableGroupsAccordion.module.scss` visually matches left panel height at common viewport widths; adjust if needed
- [X] T031 [P] Confirm 280ms `max-height` accordion transition in `TableGroupsAccordion.module.scss` produces smooth animation for typical group content (3–6 cards); increase `max-height` expanded value if visual lag is detected
- [X] T032 Run end-to-end verification per `quickstart.md`: issue a `GET /api/restaurants/{id}/tables` and a `PUT /api/restaurants/{id}/tables` (create + edit) via HTTP client and confirm 200 responses with correct `TableDto` list shapes

---

## Dependencies & Execution Order

| Phase | Depends on |
|---|---|
| Phase 1 (Setup) | — (no dependencies) |
| Phase 2 (Foundational) | Phase 1 (SCSS token + types needed for Step 12 verify) |
| Phase 3 (US1) | Phase 2 complete (backend endpoints must be live) |
| Phase 4 (US2) | T016 (TablesSection exists), T018 (TableForm exists) |
| Phase 5 (US3) | T018 (TableForm exists), T023 (accordion exists), T025 (wired) |
| Final Phase | Phases 3, 4, 5 complete |

### User Story Dependencies

- **US1 (P1)**: Depends only on Phase 2. Independently completable.
- **US2 (P2)**: Depends on Phase 2 and T016 (TablesSection shell). Can start after T016.
- **US3 (P3)**: Depends on T018 (form), T023 (accordion), and T025 (wired card click). Smallest phase.

### Phase 2 Internal Order

```
T003 ──► T008                           [Infrastructure]
T004 [P] ─────────────────────────────┐
T005 [P] ─────────────────────────────┤
T006 [P] ─────────────────────────────┤─► T009 ──► T010 ──► T011
T007 [P] ─────────────────────────────┘
T012 [P] ─────────────────────────────────────────────────────── (any time after domain exists)
T013 [P] ──── (after T009)
T014 [P] ──── (after T011)
```

### US1 Parallel Opportunities (after Phase 2)

```
T015 [P] ──────────────────────────────────────────────┐
T016 [P] ──────────────────────────────────────────────┤
T017 [P] ──► T020 (wire into ManageTab)                │
T018 ──► T019 [P]                                      │
                                                       └──► T020
```

### US2 Parallel Opportunities (after T016 + T018)

```
T021 [P] ──────────────────┐
T022 [P] ──────────────────┤
T024 [P] ──────────────────┤─► T023 ──► T025
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup (T001–T002)
2. Complete Phase 2: Foundational Backend (T003–T014)
3. Complete Phase 3: US1 (T015–T020)
4. **STOP and VALIDATE**: Form creates tables, batch card appears in accordion (pre-grouped by TablesSection), form resets
5. Deploy / demo if ready

### Incremental Delivery

1. Phase 1 + Phase 2 → Backend live with tests ✅
2. Phase 3 (US1) → Creation form live → Deploy/Demo (MVP!)
3. Phase 4 (US2) → Accordion view live → Deploy/Demo
4. Phase 5 (US3) → Edit mode live → Deploy/Demo
5. Final Phase → Polish committed

---

## Notes

- `TableBatch` is a **frontend-only** derived type — no backend entity.
- The accordion `max-height` transition animates from `0` to `2000px`; keep `expanded` value well above max real content height to avoid animation cut-off.
- `UpdateTableBatchDto` uses `int PlacedAt` (not the enum type) to avoid JSON serialisation issues. Cast to `(TablePlacement)dto.PlacedAt` inside `TableService` with an `Enum.IsDefined` guard.
- No EF Core migration needed — `Tables` table already exists with all required columns.
- `ITableRepository` is already wired into `IUnitOfWork.Tables`; no new `IUnitOfWork` changes required.
- Commit after each phase or logical group; each US phase produces a independently-testable increment.
