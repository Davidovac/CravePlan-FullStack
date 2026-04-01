# Tasks: Owner Panel — Menus Section Dashboard

**Input**: Design documents from `/specs/012-owner-menus-dashboard/`
**Prerequisites**: plan.md ✅, spec.md ✅, data-model.md ✅, research.md ✅, contracts/menus-dashboard-api.md ✅, quickstart.md ✅

**Tests**: Backend unit tests included per Constitution Principle III. No frontend test tasks.

**Organization**: Tasks grouped by user story. Phase 2 (Foundational) must complete before any story phase begins.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: Which user story this task belongs to (US1–US7)

---

## Phase 1: Setup

**Purpose**: Project-level scaffolding that enables all subsequent work

- [X] T001 Create `backend/src/CravePlan.Domain/Entities/DishImage.cs` entity with constructor, fields (`Id`, `Url`, `FileName`, `UploadedAt`), and navigation to `DishImageAssignment`
- [X] T002 [P] Create `backend/src/CravePlan.Domain/Entities/DishImageAssignment.cs` join entity with surrogate PK, FKs (`MenuId`, `MenuItemId`, `DishImageId`), `Order` property, and constructor
- [X] T003 [P] Create `backend/src/CravePlan.Domain/Interfaces/IDishImageRepository.cs` with `AddAsync`, `GetByMenuAsync`, `GetByMenuItemAsync`
- [X] T004 [P] Create `backend/src/CravePlan.Domain/Interfaces/IDishImageAssignmentRepository.cs` with `AddAsync`, `GetByMenuAsync`, `GetNextOrderAsync`
- [X] T005 Create `frontend/src/pages/Owner/ManageTab/MenusSection/` folder scaffold: `MenusSection.tsx`, `MenusSection.module.scss`, `MenuVerticalTabs.tsx`, `MenuVerticalTabs.module.scss`, `SectionHorizontalTabs.tsx`, `SectionHorizontalTabs.module.scss`, `MenuNameField.tsx`, `MenuNameField.module.scss`, `MenuItemSectionContent.tsx`, `MenuItemSectionContent.module.scss`, `MenuItemRow.tsx`, `MenuItemRow.module.scss`, `PhotosSectionContent.tsx`, `PhotosSectionContent.module.scss`, `DishImageGallery.tsx` — each file as empty export stubs

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Domain model extensions, migrations, EF Core wiring, and Application-layer plumbing that ALL user stories depend on

**⚠️ CRITICAL**: No user story work begins until this phase is complete

- [X] T006 Extend `backend/src/CravePlan.Domain/Entities/Menu.cs`: add `PhotosPriority` bool property with `SetPhotosPriority(bool)` method; add private `_dishImageAssignments` backing field and `DishImageAssignments` navigation
- [X] T007 [P] Extend `backend/src/CravePlan.Domain/Entities/MenuSection.cs`: add `PriorityNumber` int property with `SetPriorityNumber(int)` guard method (throws `ArgumentOutOfRangeException` if < 1); update existing constructor to accept `priorityNumber` parameter
- [X] T008 Extend `backend/src/CravePlan.Infrastructure/Data/ApplicationDbContext.cs`: add `DbSet<DishImage> DishImages`, `DbSet<DishImageAssignment> DishImageAssignments`; add EF Core fluent config for `DishImageAssignment` unique constraint `{MenuId, MenuItemId, DishImageId}` and all cascade-delete FK relationships; add `PhotosPriority` and `PriorityNumber` column config to existing `Menu` and `MenuSection` entity configurations
- [X] T009 [P] Create EF Core migration `AddMenuPhotoPriority` in `backend/src/CravePlan.Infrastructure/Data/Migrations/`: adds `PhotosPriority BOOLEAN NOT NULL DEFAULT FALSE` column to `Menus` table
- [X] T010 [P] Create EF Core migration `AddMenuSectionPriorityNumber` in `backend/src/CravePlan.Infrastructure/Data/Migrations/`: adds `PriorityNumber INTEGER NOT NULL DEFAULT 0` to `MenuSections`; includes backfill SQL `UPDATE "MenuSections" SET "PriorityNumber" = sub.rn FROM (SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "MenuId" ORDER BY ctid) AS rn FROM "MenuSections") AS sub WHERE "MenuSections"."Id" = sub."Id"`
- [X] T011 Create EF Core migration `AddDishImageAndAssignment` in `backend/src/CravePlan.Infrastructure/Data/Migrations/`: creates `DishImages` table (Id, Url, FileName, UploadedAt); creates `DishImageAssignments` table (Id, MenuId, MenuItemId, DishImageId, Order) with FK constraints and unique index on `{MenuId, MenuItemId, DishImageId}`
- [X] T012 [P] Create `backend/src/CravePlan.Infrastructure/Data/Repositories/DishImageRepository.cs` implementing `IDishImageRepository` using `ApplicationDbContext`
- [X] T013 [P] Create `backend/src/CravePlan.Infrastructure/Data/Repositories/DishImageAssignmentRepository.cs` implementing `IDishImageAssignmentRepository` using `ApplicationDbContext`
- [X] T014 Create `backend/src/CravePlan.Application/DTOs/Menus/` folder with: `DishImageDto.cs`, `DishImageAssignmentDto.cs`, `UpdateMenuDto.cs`, `UpdateMenuSectionDto.cs`, `ReorderSectionsDto.cs`, `SaveMenuItemsDto.cs`, `SaveMenuItemRowDto.cs` — all matching data-model.md DTO specs exactly
- [X] T015 [P] Extend `backend/src/CravePlan.Application/DTOs/Menus/MenuDto.cs` (or whichever file defines `MenuDto`): add `PhotosPriority bool` field
- [X] T016 [P] Extend `backend/src/CravePlan.Application/DTOs/Menus/MenuSectionDto.cs` (or equivalent): add `PriorityNumber int` field
- [X] T017 Create `backend/src/CravePlan.Application/Interfaces/IMenuService.cs` declaring all service method signatures: `CreateMenuAsync`, `UpdateMenuAsync`, `CreateMenuSectionAsync`, `UpdateMenuSectionAsync`, `ReorderMenuSectionsAsync`, `SaveMenuItemsAsync`, `UploadDishImageAsync`, `GetMenuDishImagesAsync`
- [X] T018 Create `backend/src/CravePlan.Application/Services/MenuService.cs` implementing `IMenuService` — stubbed method bodies (throw `NotImplementedException`) for now; register in DI
- [X] T019 [P] Register `DishImageRepository`, `DishImageAssignmentRepository`, and `MenuService` in DI container in `backend/src/CravePlan.Api/` Program/Startup configuration
- [X] T020 Create `backend/src/CravePlan.Api/Controllers/MenusController.cs` with `[ApiController]`, `[Authorize(Policy = "OwnerOnly")]`, route `api/menus`, and constructor injection of `IMenuService` — stubbed action methods for all 6 new/extended endpoints (empty methods returning placeholder responses) so the project compiles
- [X] T021 [P] Extend `frontend/src/types/index.ts`: add TypeScript interfaces `DishImageDto`, `DishImageAssignmentDto`, `UpdateMenuDto`, `UpdateMenuSectionDto`, `ReorderSectionsDto`, `SaveMenuItemsDto`, `SaveMenuItemRowDto`; extend existing `MenuDto` with `photosPriority: boolean`; extend existing `MenuSectionDto` with `priorityNumber: number`
- [X] T022 [P] Extend `frontend/src/services/menuService.ts`: add API call functions `patchMenu`, `patchMenuSection`, `postMenuSection`, `reorderMenuSections`, `saveMenuItems`, `uploadDishImage`, `getMenuDishImages` — each calling the correct contract endpoint

**Checkpoint**: Project compiles, migrations are ready to apply, DI is wired, frontend types and service stubs are in place

---

## Phase 3: User Story 1 — Create and Name the First Menu (Priority: P1) 🎯 MVP

**Goal**: Owner can create their first menu via a "+" tab; menu auto-saves after 1 s of no typing; the "+" tab becomes the menu's name tab

**Independent Test**: Navigate to Manage → Menus. Confirm a single "+" tab. Click it, type "Lunch", wait 1 s. Confirm tab updates to "Lunch", a new "+" tab appears, and a page reload persists "Lunch"

### Backend Tasks for User Story 1

- [X] T023 [P] [US1] Unit tests for `Menu` entity in `backend/tests/CravePlan.Domain.Tests/Entities/MenuTests.cs`: test `SetPhotosPriority`, `Update(name)` with null/empty guard, navigation init
- [X] T024 [P] [US1] Unit tests for `MenuSection` entity in `backend/tests/CravePlan.Domain.Tests/Entities/MenuSectionTests.cs`: test `SetPriorityNumber` with valid/invalid values, constructor with `priorityNumber`
- [X] T025 [US1] Implement `MenuService.CreateMenuAsync(Guid restaurantId, string name, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: validate name, check plan menu limit (query owner's plan), create `Menu` entity, create default `MenuSection("Main", priorityNumber: 1)`, persist both, return `MenuDto`
- [ ] T026 [US1] Unit tests for `MenuService.CreateMenuAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test plan-limit enforcement (422), name validation (400), successful creation (201 with Main section)
- [X] T027 [US1] Implement `POST /api/restaurants/{restaurantId}/menus` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs` (or `RestaurantsController.cs` if menus are nested there): delegate to `IMenuService.CreateMenuAsync`, return `201 Created` with `MenuDto`; include ownership check
- [X] T028 [P] [US1] Implement `MenuVerticalTabs.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuVerticalTabs.tsx`: renders list of menu tabs (name or "+" label) from `menus` prop; "+" tab renders an input on click; uses `AUTO_SAVE_DELAY_MS = 1000` debounce; on debounce fire calls `menuService.postMenu`; on success replaces "+" tab label with saved menu name and adds new "+" below (if plan allows); keeps active tab on the saved menu after save
- [X] T029 [P] [US1] Style `MenuVerticalTabs.module.scss`: vertical flex column, active tab left border `$color-primary`, hover state, "+" tab style distinct from named tabs

**Checkpoint**: Owner can create a menu; tab updates to its name after auto-save; page reload persists the menu

---

## Phase 4: User Story 2 — Navigate a Saved Menu and View Its Name Field (Priority: P2)

**Goal**: Clicking a saved menu tab shows only its name field; horizontal section tabs appear above; renaming auto-saves after 1 s

**Independent Test**: Click saved menu tab → confirm only name field in content area and horizontal section bar visible. Edit name, wait 1 s → confirm tab updates and server persists new name

### Backend Tasks for User Story 2

- [X] T030 [US2] Implement `MenuService.UpdateMenuAsync(Guid menuId, UpdateMenuDto dto, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, apply non-null fields from `UpdateMenuDto` (`name`, `photosPriority`), persist, return updated `MenuDto`
- [ ] T031 [P] [US2] Unit tests for `MenuService.UpdateMenuAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test ownership violation (403), name empty string guard (400), partial update (only name), partial update (only photosPriority), full update
- [X] T032 [US2] Implement `PATCH /api/menus/{menuId}` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.UpdateMenuAsync`, return `200 OK` with updated `MenuDto`
- [X] T033 [P] [US2] Implement `MenuNameField.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuNameField.tsx`: controlled text input bound to selected menu's name; fires `menuService.patchMenu({ name })` after `AUTO_SAVE_DELAY_MS`; does not render when a section tab is active
- [X] T034 [P] [US2] Implement `SectionHorizontalTabs.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/SectionHorizontalTabs.tsx`: renders "Photos" (fixed, always first), section name tabs, "+"; appears only after a menu tab is selected; clicking a tab sets active section
- [X] T035 [P] [US2] Implement `MenusSection.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenusSection.tsx`: top-level orchestrator; manages `selectedMenuId`, `selectedSectionId` state; renders `MenuVerticalTabs`, conditional `SectionHorizontalTabs` (shown when a menu is selected), conditional `MenuNameField` (shown when menu selected but no section active), and section content slot (empty for now)
- [X] T036 [P] [US2] Style `MenuNameField.module.scss` and `SectionHorizontalTabs.module.scss`: active section tab border bottom `$color-primary`; Photos tab visually distinct (e.g., italic or icon); "+" tab style

**Checkpoint**: Full navigation skeleton works; selecting a menu shows name field; section tabs appear; renaming persists

---

## Phase 5: User Story 3 — Manage Menu-Item Section Content (Priority: P3)

**Goal**: Clicking a section tab shows section name field (auto-save 1 s) + item rows (name, price, "+ add photo") + Save button; clicking Save persists all item rows

**Independent Test**: Click "Main" → confirm section name, item rows, Save button. Edit section name, wait 1 s → tab label updates. Add item, click Save → persists on reload. Click "+ add photo" → image upload creates `DishImage` + `DishImageAssignment`

### Backend Tasks for User Story 3

- [X] T037 [US3] Implement `MenuService.UpdateMenuSectionAsync(Guid sectionId, UpdateMenuSectionDto dto, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, validate unique name within menu, update section name, persist, return `MenuSectionDto`
- [ ] T038 [P] [US3] Unit tests for `MenuService.UpdateMenuSectionAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test duplicate name rejection (400), ownership (403), successful rename
- [X] T039 [US3] Implement `PATCH /api/menu-sections/{sectionId}` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.UpdateMenuSectionAsync`, return `200 OK` with `MenuSectionDto`
- [X] T040 [US3] Implement `MenuService.SaveMenuItemsAsync(Guid sectionId, SaveMenuItemsDto dto, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, upsert semantics (items with non-null Id = update, null Id = create), persist all, return `MenuItemDto[]`
- [ ] T041 [P] [US3] Unit tests for `MenuService.SaveMenuItemsAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test create-only, update-only, mixed upsert, ownership check, price < 0 rejection
- [X] T042 [US3] Implement `PUT /api/menu-sections/{sectionId}/items` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.SaveMenuItemsAsync`, return `200 OK` with `MenuItemDto[]`
- [X] T043 [US3] Implement `MenuService.UploadDishImageAsync(Guid menuId, Guid menuItemId, IFormFile file, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, file size ≤ 5 MB validation, delegate to `LocalImageStorageService` (dish-uploads sub-path), create `DishImage` entity, determine `Order` via repository, create `DishImageAssignment` linking `menuId`+`menuItemId`+`dishImageId`, persist, return `DishImageAssignmentDto`
- [ ] T044 [P] [US3] Unit tests for `MenuService.UploadDishImageAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test file too large (400), ownership (403), duplicate assignment prevented by unique constraint, successful upload returns correct dto
- [X] T045 [US3] Implement `POST /api/menus/{menuId}/items/{menuItemId}/images` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: accept `IFormFile image`, delegate to `IMenuService.UploadDishImageAsync`, return `201 Created` with `DishImageAssignmentDto`
- [X] T046 [P] [US3] Unit tests for `DishImage` entity in `backend/tests/CravePlan.Domain.Tests/Entities/DishImageTests.cs`: test constructor sets `UploadedAt` to UTC now, null/whitespace `Url` throws, null/whitespace `FileName` throws
- [X] T047 [P] [US3] Unit tests for `DishImageAssignment` entity in `backend/tests/CravePlan.Domain.Tests/Entities/DishImageAssignmentTests.cs`: constructor sets all fields, `Order` = provided value
- [X] T048 [P] [US3] Extend `LocalImageStorageService` in `backend/src/CravePlan.Infrastructure/Services/LocalImageStorageService.cs`: add `SaveDishImageAsync(IFormFile file)` method that saves under `wwwroot/uploads/dish-images/` sub-path, sanitises file name, returns relative URL

### Frontend Tasks for User Story 3

- [X] T049 [US3] Implement `MenuItemRow.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuItemRow.tsx`: controlled inputs for `name` and `price` (decimal); thin `+ add photo` button (`$color-accent` outline); on photo button click opens file picker; on file select calls `menuService.uploadDishImage(menuId, menuItem.id, file)`; displays upload spinner during in-flight request
- [X] T050 [P] [US3] Implement `MenuItemSectionContent.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuItemSectionContent.tsx`: section name input (auto-save 1 s debounce → `menuService.patchMenuSection`); list of `MenuItemRow` components; "Save" button at bottom; Save click collects all row state and calls `menuService.saveMenuItems`; renders when a non-Photos section tab is active and a menu is selected
- [X] T051 [P] [US3] Style `MenuItemRow.module.scss` and `MenuItemSectionContent.module.scss`: item row flex layout, price input max-width, Save button `$color-primary` background, "+ add photo" thinner/smaller variant

**Checkpoint**: Full item management works — section naming, item upsert via Save, dish image upload

---

## Phase 6: User Story 4 — Add New Sections via "+" Tab (Priority: P4)

**Goal**: Clicking "+" in horizontal section bar creates a new menu-item section; auto-saves after 1 s; "+" tab transforms to section name; "Photos" stays in slot 1

**Independent Test**: On saved menu click "+", type "Starters", wait 1 s → tab updates to "Starters", new "+" appears, "Photos" still in slot 1

### Backend Tasks for User Story 4

- [X] T052 [US4] Implement `MenuService.CreateMenuSectionAsync(Guid menuId, string name, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, duplicate name check (case-insensitive), assign `PriorityNumber = max(existing) + 1`, create `MenuSection`, persist, return `MenuSectionDto`
- [ ] T053 [P] [US4] Unit tests for `MenuService.CreateMenuSectionAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test ownership (403), duplicate name (400), `PriorityNumber` = max+1, first section gets 1
- [X] T054 [US4] Implement `POST /api/menus/{menuId}/sections` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.CreateMenuSectionAsync`, return `201 Created` with `MenuSectionDto`

### Frontend Tasks for User Story 4

- [X] T055 [US4] Extend `SectionHorizontalTabs.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/SectionHorizontalTabs.tsx`: when "+" tab is clicked, render an inline name input (same pattern as menu "+" tab); on 1 s debounce fire call `menuService.postMenuSection(menuId, name)`; on success replace "+" with new section tab and append fresh "+"; ensure "Photos" tab is always rendered first regardless of section order; new section tab becomes active after creation

**Checkpoint**: Owner can add arbitrary sections; all tabs correctly ordered with Photos pinned first

---

## Phase 7: User Story 5 — Reorder Sections by Drag (Priority: P5)

**Goal**: Owner drags non-Photos section tabs left/right; drop updates `PriorityNumber` server-side; "Photos" cannot be dragged and no tab can land in slot 1 (Photos' slot)

**Independent Test**: Create 3 sections. Drag last to second position. Confirm visual reorder. Reload — order persists. Confirm Photos did not move

### Backend Tasks for User Story 5

- [X] T056 [US5] Implement `MenuService.ReorderMenuSectionsAsync(Guid menuId, ReorderSectionsDto dto, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, validate `sectionIds` equals complete set of sections for menu (no partial), assign `PriorityNumber` 1..n in provided order atomically in a single transaction, persist all, return `MenuSectionDto[]`
- [ ] T057 [P] [US5] Unit tests for `MenuService.ReorderMenuSectionsAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test partial list rejection (400), foreign ID rejection (400), correct PriorityNumber assignment, ownership (403)
- [X] T058 [US5] Implement `PUT /api/menus/{menuId}/sections/reorder` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.ReorderMenuSectionsAsync`, return `200 OK` with `MenuSectionDto[]`

### Frontend Tasks for User Story 5

- [X] T059 [US5] Implement native HTML5 drag-and-drop on section tabs in `SectionHorizontalTabs.tsx`: set `draggable={true}` on all non-Photos tabs; Photos tab has `draggable={false}`; `onDragStart` records dragged tab id; `onDragOver` shows insertion indicator; `onDrop` reorders local tab array (Photos stays at index 0, dragging into slot 0 is rejected); after local reorder fires `menuService.reorderMenuSections(menuId, newOrderIds)` (Photos ID excluded from the ordered array — backend receives only the menu-item section IDs in their new order); on success update sections state with returned `PriorityNumber` values
- [X] T060 [P] [US5] Style drag interaction in `SectionHorizontalTabs.module.scss`: `cursor: grab` on draggable tabs, `cursor: grabbing` on active drag, insertion indicator line, drag-over highlight

**Checkpoint**: Drag-to-reorder works; persisted on reload; Photos unmovable

---

## Phase 8: User Story 6 — View the Photos Section (Priority: P6)

**Goal**: "Photos" tab shows scrollable gallery of all menu images (via DishImageAssignment Menu FK); MenuItem names below each tile; "Photos Priority" checkbox sets `Menu.PhotosPriority`

**Independent Test**: Upload images to items in 2 sections. Click "Photos" → images from both sections appear. MenuItem names visible under each. No "Add Image" button. Check checkbox, reload → `PhotosPriority = true`

### Backend Tasks for User Story 6

- [X] T061 [US6] Implement `MenuService.GetMenuDishImagesAsync(Guid menuId, Guid ownerId)` in `backend/src/CravePlan.Application/Services/MenuService.cs`: ownership check, query `DishImageAssignments` filtered by `MenuId` with `Include(a => a.DishImage)` and `Include(a => a.MenuItem)`, order by `Order`, map to `DishImageAssignmentDto[]` (include `MenuItemName`), return
- [ ] T062 [P] [US6] Unit tests for `MenuService.GetMenuDishImagesAsync` in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs`: test ownership (403), returns all images across sections ordered by Order, `MenuItemName` correctly denormalised
- [X] T063 [US6] Implement `GET /api/menus/{menuId}/dish-images` action in `backend/src/CravePlan.Api/Controllers/MenusController.cs`: delegate to `IMenuService.GetMenuDishImagesAsync`, return `200 OK` with `DishImageAssignmentDto[]`

### Frontend Tasks for User Story 6

- [X] T064 [P] [US6] Implement `DishImageGallery.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/DishImageGallery.tsx`: accepts `assignments: DishImageAssignmentDto[]` prop; renders horizontally-scrollable row of image tiles; each tile shows image (`<img src={a.dishImage.url}>`) and `<p>{a.menuItemName}</p>` below; no add/upload control
- [X] T065 [US6] Implement `PhotosSectionContent.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/PhotosSectionContent.tsx`: on mount (or when `menuId` changes) calls `menuService.getMenuDishImages(menuId)` and stores result; renders `DishImageGallery` with fetched assignments; below gallery renders "Photos Priority" checkbox labelled "Show photos before sections" with checked state bound to `menu.photosPriority`; checkbox `onChange` calls `menuService.patchMenu(menuId, { photosPriority: checked })` and updates local state immediately (optimistic); no auto-save debounce needed (immediate on toggle)
- [X] T066 [P] [US6] Wire `PhotosSectionContent` into `MenusSection.tsx`: when active section = "Photos" render `<PhotosSectionContent menuId={selectedMenuId} menu={selectedMenu} onMenuUpdate={...} />`
- [X] T067 [P] [US6] Style `PhotosSectionContent.module.scss` and `DishImageGallery.tsx` (inline or SCSS module): gallery scroll container `overflow-x: auto`, tile `background-color: $color-surface`, tile image fixed height, `MenuItemName` text small centered below tile; "Photos Priority" checkbox row consistent with existing form element styling

**Checkpoint**: Photos gallery renders all menu images with names; PhotosPriority checkbox persists

---

## Phase 9: User Story 7 — Plan-Gated Menu Count (Priority: P7)

**Goal**: "+" tab in vertical bar only appears when `menuCount < plan.maxMenus`; when limit is reached no "+" is rendered

**Independent Test**: Mock plan limit = 1. Create one menu. Confirm "+" tab disappears. Confirm UI shows all existing menus but no way to add more

### Backend Tasks for User Story 7

- [ ] T068 [US7] Verify `MenuService.CreateMenuAsync` (from T025) already enforces plan limit and returns `422 Unprocessable Entity` when limit reached; add integration test scenario in `backend/tests/CravePlan.Application.Tests/Services/MenuServiceTests.cs` specifically for the boundary (exactly at limit and one over)

### Frontend Tasks for User Story 7

- [X] T069 [US7] Extend `MenuVerticalTabs.tsx` in `frontend/src/pages/Owner/ManageTab/MenusSection/MenuVerticalTabs.tsx`: accept `planMaxMenus: number` prop alongside `menus`; conditionally render "+" tab only when `menus.length < planMaxMenus`; derive `planMaxMenus` from the owner context/restaurant data already available in `ManageTab.tsx`

**Checkpoint**: Plan gating enforced on both server and client

---

## Phase 10: Polish & Cross-Cutting Concerns

**Purpose**: Wire together, replace placeholder, and validate end-to-end behaviour per quickstart.md

- [X] T070 Extend `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`: replace the Menus placeholder section with `<MenusSection restaurantId={restaurantId} planMaxMenus={plan.maxMenus} />`; pass required props from existing owner context
- [X] T071 [P] Define `AUTO_SAVE_DELAY_MS = 1000` as a named constant in a shared location (e.g., `frontend/src/constants/autoSave.ts`) and replace all inline `1000` debounce literals across `MenuVerticalTabs.tsx`, `MenuNameField.tsx`, `MenuItemSectionContent.tsx`, `SectionHorizontalTabs.tsx`
- [X] T072 [P] Validate all 3 migrations apply cleanly in sequence via `dotnet ef database update` from `backend/` per quickstart.md instructions; confirm backfill SQL leaves no `PriorityNumber = 0` rows in `MenuSections`
- [ ] T073 [P] Run all backend tests: `dotnet test backend/CravePlan.sln` — confirm all new and existing tests pass; fix any regressions in existing `MenuTests` or `MenuSectionTests` caused by constructor signature changes
- [X] T074 [P] Verify frontend builds without TypeScript errors: `npm run build` from `frontend/` — resolve any type errors in extended `MenuDto`/`MenuSectionDto` interfaces used elsewhere in the codebase
- [ ] T075 Run end-to-end quickstart.md validation: create menu → add sections → add items → upload dish images → view Photos tab → drag-reorder sections → confirm PriorityNumbers updated → toggle PhotosPriority → confirm all state persists on reload

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies — start immediately; T001–T005 are fully parallel
- **Phase 2 (Foundational)**: Depends on Phase 1; T006–T022 must complete before any story phase
- **Phase 3 (US1)**: Depends on Phase 2 — minimum viable entry point
- **Phase 4 (US2)**: Depends on Phase 2; can run in parallel with Phase 3 (US1)
- **Phase 5 (US3)**: Depends on Phase 2 + Phase 3 (US1 backend must exist for items/images)
- **Phase 6 (US4)**: Depends on Phase 2 + Phase 4 (section tabs must exist in UI)
- **Phase 7 (US5)**: Depends on Phase 6 (sections must be creatable before reorder is relevant)
- **Phase 8 (US6)**: Depends on Phase 5 (dish images must be uploadable before gallery works)
- **Phase 9 (US7)**: Depends on Phase 3 (menu creation must exist to gate)
- **Phase 10 (Polish)**: Depends on all story phases complete

### User Story Dependencies

```
US1 (P1) — Entry point, no story dependencies
US2 (P2) — Independent; requires Phase 2 only
US3 (P3) — Requires US1 backend (menu + section + item must exist)
US4 (P4) — Requires US2 frontend (section tabs must render)
US5 (P5) — Requires US4 (sections must be addable to reorder them)
US6 (P6) — Requires US3 (images must be uploadable to display them)
US7 (P7) — Requires US1 (menu creation must exist to gate it)
```

### Parallel Opportunities per Phase

#### Phase 2 (Foundational)
```
T009, T010, T011  ← migrations (different migration files)
T012, T013        ← repositories (different files)
T015, T016        ← DTO extensions (different files)
T021, T022        ← frontend types + service (different files)
```

#### Phase 3 (US1)
```
T023, T024        ← domain unit tests (different entity files)
T028, T029        ← frontend tab + styles (same component, sequential)
```

#### Phase 5 (US3)
```
T046, T047        ← DishImage + DishImageAssignment entity tests
T049, T050        ← MenuItemRow + MenuItemSectionContent (different components)
```

---

## Implementation Strategy

### MVP Scope (deliver value fastest)

**MVP = Phase 1 + Phase 2 + Phase 3 (US1)** — owner can create menus. This alone unlocks the
entire menus feature surface for further iteration.

**Next increment**: Add Phase 4 (US2) — navigation and renaming make the vertical tab bar useful.

**Full feature**: Add Phase 5–9 in priority order (US3 → US4 → US5 → US6 → US7).

### Key Design Constraints (from research.md)

- `AUTO_SAVE_DELAY_MS = 1000` — single debounce constant, used everywhere except item rows Save
- Section reorder: send **complete** ordered list (no partial) to avoid `PriorityNumber` gaps
- Photos tab is virtual (no section entity); excludes its ID from reorder payloads
- `DishImageAssignment` uses surrogate PK (carry payload `Order`) — EF Core skip-navigation excluded
- `LocalImageStorageService` extended with `dish-images/` sub-path; max 5 MB enforced in service layer
- `PriorityNumber` uniqueness enforced at service layer, not DB constraint (avoids deferred constraint complexity)

---

## Format Validation

All tasks follow the required checklist format:
- ✅ All tasks start with `- [ ]`
- ✅ All tasks have sequential IDs (T001–T075)
- ✅ `[P]` marker present on all parallelizable tasks
- ✅ `[US1]–[US7]` labels present on all user story phase tasks; absent on Phases 1, 2, 10
- ✅ All tasks include exact file paths
