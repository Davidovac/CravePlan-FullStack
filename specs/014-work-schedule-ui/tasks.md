# Tasks: Owner Panel — Work Schedule Section

**Input**: Design documents from `/specs/014-work-schedule-ui/`
**Branch**: `014-work-schedule-ui`
**Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Data Model**: [data-model.md](data-model.md)
**Contracts**: [contracts/api.md](contracts/api.md) | **Quickstart**: [quickstart.md](quickstart.md)

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no sequential dependency)
- **[US1/2/3]**: Which user story this task belongs to
- Setup and Foundational tasks carry no story label

---

## Phase 1: Setup

**Purpose**: Minimal project preparation — rename the section heading so the UI already shows the correct title before any content is added.

- [X] T001 Rename Section 3 heading from "Reservations" to "Work Schedule" in `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`

**Checkpoint**: Section 3 now reads "Work Schedule" (empty body); no other change needed for this phase.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: All backend domain entities, DTOs, repository/service interfaces, infrastructure wiring, and the DB migration that every user story depends on. No user story implementation can begin until this phase is complete.

**⚠️ CRITICAL**: All three user stories share the same domain entity, DTOs, service, and repository created here.

- [X] T002 Add nullable `Announcement` string property and `UpdateAnnouncement(string? value)` method to `WorkSchedule` in `backend/src/CravePlan.Domain/Entities/WorkSchedule.cs`
- [X] T003 [P] Add `public string? Announcement { get; init; }` to `WorkScheduleDto` in `backend/src/CravePlan.Application/DTOs/WorkSchedules/WorkScheduleDto.cs`
- [X] T004 [P] Create `IWorkScheduleRepository` with `GetByRestaurantIdAsync(Guid restaurantId)` in `backend/src/CravePlan.Domain/Interfaces/IWorkScheduleRepository.cs`
- [X] T005 [P] Create `UpdateWorkScheduleDto` (Announcement + Entries list) and `UpdateScheduleEntryRequest` (EntryId, IsDayOff, OpenTime, CloseTime) in `backend/src/CravePlan.Application/DTOs/WorkSchedules/UpdateWorkScheduleDto.cs`
- [X] T006 [P] Create `IWorkScheduleService` interface with `GetByRestaurantIdAsync` and `UpdateAsync` in `backend/src/CravePlan.Application/Interfaces/IWorkScheduleService.cs`
- [X] T007 Add `IWorkScheduleRepository WorkSchedules { get; }` property to `IUnitOfWork` in `backend/src/CravePlan.Domain/Interfaces/IUnitOfWork.cs`
- [X] T008 Create `WorkScheduleRepository` implementing `IWorkScheduleRepository` with `.Include(ws => ws.Entries)` query in `backend/src/CravePlan.Infrastructure/Data/Repositories/WorkScheduleRepository.cs`
- [X] T009 [P] Add `entity.Property(ws => ws.Announcement).HasMaxLength(500)` to the `WorkSchedule` entity configuration block in `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs`
- [X] T010 Expose `IWorkScheduleRepository WorkSchedules { get; }` on the `UnitOfWork` concrete class (wire `WorkScheduleRepository` instance) in `backend/src/CravePlan.Infrastructure/Data/UnitOfWork.cs`
- [X] T011 Generate EF Core migration `AddAnnouncementToWorkSchedule` and apply it: `dotnet ef migrations add AddAnnouncementToWorkSchedule` then `dotnet ef database update` from `backend/`
- [X] T012 Register `WorkScheduleRepository` as `IWorkScheduleRepository` and `WorkScheduleService` as `IWorkScheduleService` in DI in `backend/src/CravePlan.Infrastructure/DependencyInjection.cs`

**Checkpoint**: Foundation complete. All interfaces, DTOs, repository, migration applied. User story implementation can now proceed; Phase 3, 4, and 5 can begin after T007 and T012 are done.

---

## Phase 3: User Story 1 — View and Edit Weekly Work Schedule (Priority: P1) 🎯 MVP

**Goal**: Section 3 renders the 7-row schedule grid with the chromatic column gradient wash, day names, time pickers, and Is Day Off checkboxes. Checking Is Day Off disables the time inputs on that row. The component is driven by the `workSchedule` already present in `RestaurantDetailDto`.

**Independent Test**: Navigate to Manage tab, select any restaurant. Section 3 shows 7 rows (Mon–Sun) with three colour-washed columns. Checking Is Day Off on any row immediately disables that row's time inputs. No persistence call needed — verify using the loaded schedule data.

### Backend Tests for User Story 1 (required)

- [X] T013 [P] [US1] Unit tests: `WorkSchedule.UpdateAnnouncement` sets string value and accepts null in `backend/tests/CravePlan.Domain.Tests/WorkScheduleTests.cs`

### Implementation for User Story 1

- [X] T014 [US1] Implement `WorkScheduleService.GetByRestaurantIdAsync` — fetch via `_unitOfWork.WorkSchedules`, map to `WorkScheduleDto` using AutoMapper in `backend/src/CravePlan.Application/Services/WorkScheduleService.cs`
- [X] T015 [P] [US1] Add `GET /api/restaurants/{id}/schedule` endpoint to `RestaurantsController` with ownership check (reuse `CanManageRestaurantAsync`) in `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs`
- [X] T016 [P] [US1] Add three chromatic schedule colour tokens (`$color-schedule-open: #00BFFF`, `$color-schedule-close: #FF8C00`, `$color-schedule-off: #8B00FF`) to `frontend/src/styles/tokens.scss`
- [X] T017 [P] [US1] Add `announcement: string | null` to `WorkScheduleDto` TypeScript interface in `frontend/src/types/index.ts`
- [X] T018 [US1] Create `WorkScheduleSection.tsx` with 7-row schedule grid — display `dayName` label, Open Time `<input type="time">`, Close Time `<input type="time">`, Is Day Off `<input type="checkbox">` for each of the 7 entries, ordered Mon–Sun in `frontend/src/pages/Owner/ManageTab/WorkScheduleSection/WorkScheduleSection.tsx`
- [X] T019 [P] [US1] Create `WorkScheduleSection.module.scss` with chromatic per-cell background gradients for `.cellDay`, `.cellOpen`, `.cellClose`, `.cellOff` columns using the three new SCSS tokens in `frontend/src/pages/Owner/ManageTab/WorkScheduleSection/WorkScheduleSection.module.scss`
- [X] T020 [US1] Implement Is Day Off toggle logic in `WorkScheduleSection.tsx` — when `isDayOff` is true for a row, the Open Time and Close Time inputs for that row are `disabled` and visually dimmed; other rows are unaffected
- [X] T021 [US1] Replace the empty Reservations placeholder in `ManageTab.tsx` with `<WorkScheduleSection restaurantId={activeRestaurant?.id ?? null} schedule={activeRestaurant?.workSchedule ?? null} />` in `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`

**Checkpoint**: User Story 1 fully functional. Schedule grid renders with colour wash, day names, time pickers, and Is Day Off disabled logic. No save required to verify this story.

---

## Phase 4: User Story 2 — Add a Restaurant Announcement (Priority: P2)

**Goal**: Right-side panel with a full-height Announcement textarea that fills remaining space up to `max-width: 40%`, both panels visually flush in height, 500-char counter visible, field pre-populated from loaded schedule data.

**Independent Test**: Load the Manage tab. Section 3 shows a right panel adjacent to the schedule grid. The panel fills the remaining horizontal space (≤ 40% of section width). The Announcement textarea fills the full panel height. Type 500+ characters — input is capped. Confirm the character counter updates.

### Implementation for User Story 2

- [X] T022 [US2] Add right-panel Announcement `<textarea>` element with controlled state (`announcement`/`setAnnouncement`) and `maxLength={500}` inside `WorkScheduleSection.tsx`
- [X] T023 [US2] Style the two-panel flexbox layout in `WorkScheduleSection.module.scss` — left panel `flex: 1 1 auto`, right panel `flex: 0 0 auto; max-width: 40%; min-width: 280px; align-self: stretch`; textarea `height: 100%; resize: none; box-sizing: border-box`
- [X] T024 [US2] Add visible character counter `{announcement.length} / 500` below the Announcement textarea in `WorkScheduleSection.tsx`
- [X] T025 [US2] Pre-populate the `announcement` state from the `schedule.announcement` prop (and reset it when the selected restaurant changes) in `WorkScheduleSection.tsx`

**Checkpoint**: User Story 2 fully functional. Announcement panel renders at correct width, fills full height, shows character counter, pre-populates from loaded data.

---

## Phase 5: User Story 3 — Work Schedule Persists on Save (Priority: P3)

**Goal**: A dedicated Save button in Section 3 sends all 7 schedule entries plus the announcement in one `PUT /api/restaurants/{id}/schedule` call. Client validates Close Time > Open Time before calling. Success shows a toast; failure shows an error toast and retains form state. Re-selecting the restaurant reloads all saved values.

**Independent Test**: Edit times and announcement, click Save. Refresh the page, re-select the same restaurant. Verify all edited values are pre-populated. Attempt to save with Close Time ≤ Open Time — verify a per-row error message is shown and save is blocked.

### Backend Tests for User Story 3 (required)

- [X] T026 [P] [US3] Unit tests: `WorkScheduleService.UpdateAsync` — validates entry count != 7 returns error, validates Close Time ≤ Open Time returns error, valid input commits and returns updated DTO in `backend/tests/CravePlan.Application.Tests/WorkScheduleServiceTests.cs`
- [X] T027 [P] [US3] Integration test: `PUT /api/restaurants/{id}/schedule` with valid body returns 200 with updated `WorkScheduleDto`; with invalid time range returns 400; with non-owner user returns 403 in `backend/tests/CravePlan.Api.Tests/WorkScheduleControllerTests.cs`

### Implementation for User Story 3

- [X] T028 [US3] Implement `WorkScheduleService.UpdateAsync` — validate entry count == 7, validate each non-day-off row where both times are set has `closeTime > openTime`, update all entries via `entry.Update(...)`, call `schedule.UpdateAnnouncement(dto.Announcement)`, commit in `backend/src/CravePlan.Application/Services/WorkScheduleService.cs`
- [X] T029 [US3] Add `PUT /api/restaurants/{id}/schedule` endpoint to `RestaurantsController` — ownership check, call `_workScheduleService.UpdateAsync`, return 200 with updated DTO in `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs`
- [X] T030 [P] [US3] Add `UpdateScheduleEntryRequest` and `UpdateWorkScheduleDto` TypeScript types to `frontend/src/types/index.ts`
- [X] T031 [P] [US3] Add `updateSchedule(restaurantId: string, dto: UpdateWorkScheduleDto): Promise<WorkScheduleDto>` function calling `PUT /restaurants/{id}/schedule` to `frontend/src/services/scheduleService.ts`
- [X] T032 [US3] Add Save button, client-side per-row time-range validation (show inline error per failing row), call `updateSchedule`, emit success toast on 200 and error toast on failure in `WorkScheduleSection.tsx`

**Checkpoint**: User Story 3 fully functional. Full round-trip: edit → save → reload. All three user stories independently testable.

---

## Final Phase: Polish & Cross-Cutting Concerns

- [X] T033 [P] Audit Is Day Off column right-edge in `WorkScheduleSection.module.scss` — confirm the gradient terminal (`rgba(40, 0, 80, 0.97)`) reads as a deliberate dramatic cutoff rather than a fade; adjust dark stop if needed
- [X] T034 [P] Verify Work Schedule Save button height matches Details section Save button height using existing SCSS sizing conventions in `WorkScheduleSection.module.scss`

---

## Dependencies

| Phase | Depends on |
|---|---|
| Phase 1 | — (no dependencies) |
| Phase 2 | Phase 1 complete (rename already done) |
| Phase 3 (US1) | T007 (IUnitOfWork), T012 (DI), T003 (Dto), T011 (migration) |
| Phase 4 (US2) | T018 (WorkScheduleSection.tsx exists) |
| Phase 5 (US3) | T014 (service GetBy), T018, T022, T025, T028, T029, T031 |
| Final | Phase 3, 4, 5 complete |

### US1 parallel execution — after Phase 2

```
T013 [P] ──────────────────────────────────────────────────┐
T014 ──► T015 [P]                                          │
T016 [P] ─────────────────────────────────────────────┐   │
T017 [P] ──► T018 ──► T019 [P]                        │   │
                    ──► T020 ──► T021 ──────────────────┴───┘
```

### US3 parallel execution — after Phase 3+4

```
T026 [P] ──────────────────┐
T027 [P] ──────────────────┤
T028 ──► T029               │
T030 [P] ──────────────────┤
T031 [P] ──► T032 ──────────┘
```

---

## Implementation Strategy

**MVP scope (minimum to demonstrate value)**: Phase 1 + Phase 2 + Phase 3 (US1)
→ Delivers the fully styled, data-driven schedule grid; Announcement and persistence come after.

**Recommended order**:
1. Phase 2 backend foundation first (T002–T012), allowing frontend and backend US1 work to proceed in parallel
2. Phase 3 backend (T014, T015) and frontend (T016–T021) in parallel after T012 is done
3. Phase 4 (T022–T025) immediately after T018 is done
4. Phase 5 (T026–T032) last — completes the full edit → save → reload loop
5. Final polish (T033–T034) once all stories pass manual testing

---

## Task Count Summary

| Phase | Tasks | Parallel opportunities |
|---|---|---|
| Phase 1: Setup | 1 | 0 |
| Phase 2: Foundational | 11 | T003, T004, T005, T006, T009 can run in parallel |
| Phase 3: US1 (P1) 🎯 MVP | 9 | T013, T015, T016, T017, T019 can run in parallel |
| Phase 4: US2 (P2) | 4 | T022–T025 are sequential within same file |
| Phase 5: US3 (P3) | 7 | T026, T027, T030, T031 can run in parallel |
| Final Phase | 2 | Both parallel |
| **Total** | **34** | |
