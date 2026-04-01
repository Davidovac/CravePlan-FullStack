# Tasks: Owner Panel — Manage Tab Restaurant UI

**Input**: Design documents from `specs/011-owner-manage-restaurant/`
**Prerequisites**: plan.md ✅ spec.md ✅ research.md ✅ data-model.md ✅ contracts/ ✅ quickstart.md ✅

**Tests**: Backend only (Constitution III). Unit tests in `CravePlan.Application.Tests/`; integration tests in `CravePlan.Api.Tests/`. No frontend tests.

**Organization**: Tasks grouped by user story for independent implementation and testing.

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no in-progress dependencies)
- **[US#]**: User story this task belongs to
- Exact file paths included in every description

---

## Phase 1: Setup (Entity, DTO & Interface Scaffolding)

**Purpose**: All entity changes, new DTOs, and interface signatures that every subsequent phase depends on. Scaffolding only — no service logic, no wiring, no migration yet.

- [X] T001 Extend `RestaurantTag` entity: add `Id (Guid)` surrogate PK, make `TagId` nullable `Guid?`, add `CustomTagTypeId (Guid?)` and `CustomValue (string?)` properties; refactor to two explicit constructors: `Standard(restaurantId, tagId)` and `Custom(restaurantId, customTagTypeId, customValue)` each enforcing the standard-vs-custom invariant — `backend/src/CravePlan.Domain/Entities/RestaurantTag.cs`
- [X] T002 [P] Add `SetTags(IEnumerable<RestaurantTag> tags)` method to `Restaurant` entity that clears `_restaurantTags` and adds the replacement list — `backend/src/CravePlan.Domain/Entities/Restaurant.cs`
- [X] T003 [P] Create `RestaurantTagDto` with properties: `TagId (Guid?)`, `TagName (string?)`, `TagTypeId (Guid)`, `TagTypeName (string)`, `CustomValue (string?)` — `backend/src/CravePlan.Application/DTOs/Restaurants/RestaurantTagDto.cs`
- [X] T004 [P] Create `UpdateCustomTagDto` with `[Required] TagTypeId (Guid)` and `[Required] Value (string)` — `backend/src/CravePlan.Application/DTOs/Restaurants/UpdateCustomTagDto.cs`
- [X] T005 [P] Create `RemoveImageDto` with `[Required] ImageUrl (string)` — `backend/src/CravePlan.Application/DTOs/Restaurants/RemoveImageDto.cs`
- [X] T006 [P] Add `Tags: IReadOnlyList<RestaurantTagDto>` property (default `[]`) to `RestaurantDetailDto` — `backend/src/CravePlan.Application/DTOs/Restaurants/RestaurantDetailDto.cs`
- [X] T007 [P] Add `TagIds: IReadOnlyList<Guid>` (default `[]`) and `CustomTags: IReadOnlyList<UpdateCustomTagDto>` (default `[]`) to `UpdateRestaurantDto` — `backend/src/CravePlan.Application/DTOs/Restaurants/UpdateRestaurantDto.cs`
- [X] T008 [P] Create `IImageStorageService` interface with `Task<string> SaveAsync(IFormFile file, Guid restaurantId)` and `Task DeleteAsync(string imageUrl)` — `backend/src/CravePlan.Application/Interfaces/IImageStorageService.cs`
- [X] T009 [P] Add `Task<string> AddImageAsync(Guid restaurantId, IFormFile file, string ownerId)` and `Task RemoveImageAsync(Guid restaurantId, string imageUrl, string ownerId)` signatures to `IRestaurantService` — `backend/src/CravePlan.Application/Interfaces/IRestaurantService.cs`

---

## Phase 2: Foundational (Migration, Infrastructure, Services, Frontend Foundation)

**Purpose**: Apply DB schema changes, wire all service implementations, register dependencies, and lay the frontend API surface. All user story implementation is blocked until this phase is complete.

**⚠️ CRITICAL**: No user story work can begin until T010 (migration) is applied, T015–T017 (service methods) are implemented, and T021 (frontend types) is updated.

- [X] T010 Create EF Core migration `AddRestaurantTagExtension`: drop existing composite PK on `RestaurantTags`, add `Id UUID NOT NULL DEFAULT gen_random_uuid()` as new PK, make `TagId` nullable, add `CustomTagTypeId UUID NULL` FK → `TagTypes.Id`, add `CustomValue TEXT NULL`, add check constraint `(TagId IS NOT NULL) != (CustomTagTypeId IS NOT NULL AND CustomValue IS NOT NULL)` — `backend/src/CravePlan.Infrastructure/Migrations/`
- [X] T011 [P] Add `RestaurantTag → RestaurantTagDto` AutoMapper mapping: map `rt.Tag.Name → TagName`, `rt.Tag.TagType.Id → TagTypeId`, `rt.Tag.TagType.Name → TagTypeName`, `rt.CustomValue → CustomValue` — `backend/src/CravePlan.Application/Mapping/RestaurantMappingProfile.cs`
- [X] T012 [P] Add tag `Include` chains to `RestaurantRepository.GetByIdAsync` and `GetAllAsync`: `.Include(r => r.RestaurantTags).ThenInclude(rt => rt.Tag).ThenInclude(t => t.TagType)` and `.Include(r => r.RestaurantTags).ThenInclude(rt => rt.CustomTagType)` — `backend/src/CravePlan.Infrastructure/Data/Repositories/RestaurantRepository.cs`
- [X] T013 Implement `LocalImageStorageService`: `SaveAsync` validates extension (allow only `.jpg`, `.jpeg`, `.png`, `.webp`; throw `ValidationException` for others) and file size (throw `ValidationException` if > 5 242 880 bytes), saves file to `wwwroot/images/restaurant-uploads/{restaurantId}/{uuid}{ext}`, returns URL string `/images/restaurant-uploads/{restaurantId}/{uuid}{ext}`; `DeleteAsync` maps the URL to a physical path and calls `File.Delete` (no-op if file does not exist) — `backend/src/CravePlan.Infrastructure/Services/LocalImageStorageService.cs`
- [X] T014 Register `IImageStorageService → LocalImageStorageService` as `Scoped` in DI; ensure `app.UseStaticFiles()` is present in the middleware pipeline so files in `wwwroot/` are served — `backend/src/CravePlan.Api/Program.cs`
- [X] T015 Extend `RestaurantService.UpdateAsync`: after updating all scalar fields, build `IEnumerable<RestaurantTag>` from `dto.TagIds` (standard constructor) and `dto.CustomTags` (custom constructor); call `restaurant.SetTags(allTags)`; commit via UoW — `backend/src/CravePlan.Application/Services/RestaurantService.cs`
- [X] T016 [P] Implement `RestaurantService.AddImageAsync`: verify caller owns restaurant (throw `ForbiddenException` otherwise), call `_imageStorage.SaveAsync(file, restaurantId)`, append returned URL to `restaurant.Images`, commit via UoW, return URL — `backend/src/CravePlan.Application/Services/RestaurantService.cs`
- [X] T017 [P] Implement `RestaurantService.RemoveImageAsync`: verify caller owns restaurant, confirm `imageUrl` exists in `restaurant.Images` (throw `NotFoundException` if not), call `_imageStorage.DeleteAsync(imageUrl)`, remove URL from `restaurant.Images` list, clear `restaurant.Thumbnail` if it equals the deleted URL, commit via UoW — `backend/src/CravePlan.Application/Services/RestaurantService.cs`
- [X] T018 Add `POST /api/restaurants/{id}/images` action: annotate with `[RequestSizeLimit(5_242_880)]` and `[Authorize(Policy = "OwnerOnly")]`; bind `IFormFile file` from `multipart/form-data`; call `_restaurantService.AddImageAsync`; return `200 OK { imageUrl: string }`; map `ValidationException → 400`, `ForbiddenException → 403`, `NotFoundException → 404` — `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs`
- [X] T019 [P] Add `DELETE /api/restaurants/{id}/images` action: annotate with `[Authorize(Policy = "OwnerOnly")]`; bind `[FromBody] RemoveImageDto dto`; call `_restaurantService.RemoveImageAsync`; return `204 No Content`; map `ForbiddenException → 403`, `NotFoundException → 404` — `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs`
- [X] T020 Add `GET /api/tag-types` endpoint returning `TagTypeDto[]` (all seeded types) and `GET /api/tags/by-type/{tagTypeId}` endpoint returning `TagDto[]` (active tags for the type); create `TagsController.cs` with no auth required; add `ITagService` interface, `TagService` implementation, and `TagTypeDto` / `TagDto` DTOs as needed — `backend/src/CravePlan.Api/Controllers/TagsController.cs`
- [X] T021 [P] Update `frontend/src/types/index.ts`: add `RestaurantTagDto` and `UpdateCustomTagDto` interfaces; add `tags: RestaurantTagDto[]` to `RestaurantDetailDto`; add `tagIds: string[]` and `customTags: UpdateCustomTagDto[]` to `UpdateRestaurantDto`
- [X] T022 [P] Add `unpublishRestaurant(id: string): Promise<void>`, `uploadRestaurantImage(id: string, file: File): Promise<{ imageUrl: string }>` (sends `multipart/form-data` via `FormData`), and `deleteRestaurantImage(id: string, imageUrl: string): Promise<void>` to `frontend/src/services/restaurantService.ts`

---

## Phase 3: User Story 1 — Browse and Select Restaurant from Sidebar (Priority: P1) 🎯 MVP

**Goal**: Right sidebar shows one gradient-hover card per owner restaurant. On Manage tab load the first card is auto-selected and its details are pre-loaded. Clicking a card switches the active restaurant.

**Independent Test**: Log in as owner with multiple restaurants → open Manage tab → first card is visually active and content area is populated → hover a card to verify gradient effect → click another card to verify content switches.

### Backend Tests for User Story 1 (REQUIRED)

- [X] T023 [P] [US1] Integration test for `GET /api/restaurants/mine`: verify response includes `tags` array per `RestaurantDetailDto` (field present, defaults to `[]`); verify each item has correct shape with the new `tags` property — `backend/tests/CravePlan.Api.Tests/Controllers/RestaurantsControllerTests.cs`

### Implementation for User Story 1

- [X] T024 [P] [US1] Create `RestaurantSidebarCard.tsx`: thumbnail `<img>` spanning full card height on the left (object-fit cover); restaurant `name` as `<h3>`; `streetAndNumber + city` as secondary text; accepts `restaurant: RestaurantDetailDto`, `isSelected: boolean`, `onClick: () => void` props — `frontend/src/pages/Owner/ManageTab/RestaurantSidebarCard.tsx`
- [X] T025 [P] [US1] Create `RestaurantSidebarCard.module.scss`: small card (not extra-small) height ~72–80 px; gradient background using `$color-primary` and lighter variant via CSS custom properties; smooth hover transition (`transform: translateY(-1px)` + gradient brightness increase); clear selected state (left-border accent or ring using `$color-primary`); thumbnail column fixed width with `object-fit: cover` and `border-radius` on left side — `frontend/src/pages/Owner/ManageTab/RestaurantSidebarCard.module.scss`
- [X] T026 [US1] Create `ManageTab.tsx`: on mount call `getMyRestaurants()`, store list in state; auto-select `list[0]` and set as `activeRestaurantId`; render right sidebar with `<RestaurantSidebarCard>` per restaurant and a "New Restaurant" button above the list; render three `<section>` stubs in the content area (Details placeholder, Menus placeholder, Reservations placeholder); card click updates `activeRestaurantId` — `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`
- [X] T027 [US1] Create `ManageTab.module.scss`: outer layout `display: flex; flex-direction: row-reverse` — right sidebar (fixed width ~270 px, `overflow-y: auto`, card stack with gap) + left content area (`flex: 1`, `overflow-y: auto`); content area three sections stacked vertically — `frontend/src/pages/Owner/ManageTab/ManageTab.module.scss`
- [X] T028 [US1] Update `OwnerDashboard.tsx` to import and render `<ManageTab />` in place of the empty Manage tab placeholder `<section>` — `frontend/src/pages/Owner/OwnerDashboard.tsx`

**Checkpoint**: Sidebar shows real restaurant cards with gradient hover. First is auto-selected on load. Clicking a different card switches the active selection and content area stub.

---

## Phase 4: User Story 2 — Create a New Restaurant (Priority: P2)

**Goal**: "New Restaurant" button in the sidebar clears the content area and presents a blank form. Completing required fields and clicking Save creates the restaurant and adds a new card to the sidebar.

**Independent Test**: Click "New Restaurant" → blank form appears in content area → fill all required fields → click Save → new card appears in sidebar → card is auto-selected.

### Backend Tests for User Story 2 (REQUIRED)

- [X] T029 [P] [US2] Integration test for `POST /api/restaurants`: verify `201 Created` with valid DTO; verify `400` when required fields are missing; verify `403`/`400` when owner has reached the `MaxRestaurants` plan limit — `backend/tests/CravePlan.Api.Tests/Controllers/RestaurantsControllerTests.cs`

### Implementation for User Story 2

- [X] T030 [US2] Add "New Restaurant" button to `ManageTab.tsx` sidebar above the restaurant card list; clicking sets `activeRestaurantId` to `null` and `mode` to `'create'`; when `restaurants.length >= ownerPlan.maxRestaurants` disable the button and show a tooltip "Upgrade your plan to add more restaurants" — `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`
- [X] T031 [US2] Implement create mode in `RestaurantDetailsSection.tsx`: when `restaurantId` prop is `null` render all fields with empty values; Save button calls `createRestaurant(dto)` (`POST /api/restaurants`); on `201` response append the returned `RestaurantDetailDto` to the sidebar list in parent state (via callback) and switch to edit mode for the new restaurant — `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`

**Checkpoint**: Owner can create a new restaurant via the blank form and see it appear immediately in the sidebar.

---

## Phase 5: User Story 3 — Edit Restaurant Details and Save (Priority: P3)

**Goal**: Details section shows all editable fields pre-populated. `IsPublished` toggle immediately calls publish/unpublish. `ReservationEnabled` toggle is committed on Save. Save button calls `PUT /api/restaurants/{id}` with all current field values.

**Independent Test**: Select restaurant → modify name → toggle `IsPublished` off → verify immediate `POST .../unpublish` call → toggle back on → click Save → verify `PUT` called with updated name and `reservationEnabled` → sidebar card reflects new name.

### Backend Tests for User Story 3 (REQUIRED)

- [X] T032 [P] [US3] Unit tests for `RestaurantService.UpdateAsync` tag sync: verify `SetTags` called with correct standard `RestaurantTag` records when `TagIds` provided; verify empty `TagIds + CustomTags` clears all existing tags; verify `NotFoundException` thrown for unknown `TagId` — `backend/tests/CravePlan.Application.Tests/Services/RestaurantServiceTests.cs`
- [X] T033 [P] [US3] Integration test for `PUT /api/restaurants/{id}` extended body: verify `200 OK` with populated `tags` array in response after adding a standard tag; verify `tags: []` in response after saving with empty `tagIds` — `backend/tests/CravePlan.Api.Tests/Controllers/RestaurantsControllerTests.cs`

### Implementation for User Story 3

- [X] T034 [P] [US3] Create `ToggleSwitch.tsx`: pure CSS toggle slider accepting `checked: boolean`, `onChange: (val: boolean) => void`, `disabled?: boolean`, `label?: string` props; renders `<label>` wrapping a hidden `<input type="checkbox">` and a styled track+knob span — `frontend/src/pages/Owner/ManageTab/ToggleSwitch.tsx`
- [X] T035 [P] [US3] Create `ToggleSwitch.module.scss`: track width ~44 px, `$color-primary` background when `checked`, `$color-border` when unchecked; white circular knob `transform: translateX` transition 200 ms ease; label aligned with toggle on same row — `frontend/src/pages/Owner/ManageTab/ToggleSwitch.module.scss`
- [X] T036 [US3] Create `RestaurantDetailsSection.tsx`: images row placeholder `<div>` (stub for US4); all detail text inputs (Name, PhoneNumber, Description, Website, Email, StreetAndNumber, City, PostalCode, FormattedAddress) pre-filled from active restaurant; `IsPublished` as `<ToggleSwitch>` that immediately calls `publishRestaurant` or `unpublishRestaurant` on change (not included in Save payload); `ReservationEnabled` as `<ToggleSwitch>` included in Save payload; tag manager placeholder `<div>` (stub for US5); Save button calls `updateRestaurant(id, dto)` with current field values; show success toast on `200`, error message on failure — `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`
- [X] T037 [US3] Create `RestaurantDetailsSection.module.scss`: all `<input>` and `<textarea>` elements fixed height or `min-height` — text inputs `2.25rem`, Description textarea fixed rows; Save button height matches standard action button (`2.25rem` or `2.5rem`); no input or button should grow taller than its defined size; section heading, internal padding, and sub-section spacing — `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.module.scss`

**Checkpoint**: Details form fully editable and pre-populated. `IsPublished` toggles fire immediately. Save calls `PUT` with all fields and shows confirmation.

---

## Phase 6: User Story 4 — Manage Restaurant Images and Thumbnail (Priority: P4)

**Goal**: Images row has a permanent Add Image tile (gray, rounded, plus icon, file picker) and existing image tiles (same aspect ratio, × remove button, thumbnail selection ring). Slider buttons are disabled when no scrolling is needed. Upload calls `POST …/images`; remove calls `DELETE …/images` immediately. Thumbnail selection is sent with Save.

**Independent Test**: Restaurant with 0 images → only Add tile visible, both slider buttons disabled → click Add tile → pick JPEG → image appears → click image to set thumbnail (ring visible) → click × → image removed → thumbnail cleared → Save sends `thumbnail: null`.

### Backend Tests for User Story 4 (REQUIRED)

- [X] T038 [P] [US4] Unit tests for `RestaurantService.AddImageAsync`: verify `ValidationException` on disallowed extension (`.bmp`); verify `ValidationException` on file > 5 MB; verify `IImageStorageService.SaveAsync` called with correct args; verify returned URL appended to `restaurant.Images` and persisted — `backend/tests/CravePlan.Application.Tests/Services/RestaurantServiceTests.cs`
- [X] T039 [P] [US4] Unit tests for `RestaurantService.RemoveImageAsync`: verify `NotFoundException` when URL not in images list; verify `IImageStorageService.DeleteAsync` called; verify URL removed from `restaurant.Images`; verify `restaurant.Thumbnail` cleared when the deleted URL matched it — `backend/tests/CravePlan.Application.Tests/Services/RestaurantServiceTests.cs`
- [X] T040 [P] [US4] Unit tests for `LocalImageStorageService`: `SaveAsync` creates physical file in correct directory and returns expected relative URL; `DeleteAsync` removes the file; `DeleteAsync` is a no-op when the file does not exist — `backend/tests/CravePlan.Application.Tests/Services/LocalImageStorageServiceTests.cs`
- [X] T041 [P] [US4] Integration tests for `POST /api/restaurants/{id}/images`: verify `200 { imageUrl }` on valid JPEG upload; verify `400` for disallowed extension (`.bmp`); verify `400` for file > 5 MB; verify `403` for non-owner caller; verify `404` for unknown restaurant id — `backend/tests/CravePlan.Api.Tests/Controllers/RestaurantsControllerTests.cs`
- [X] T042 [P] [US4] Integration tests for `DELETE /api/restaurants/{id}/images`: verify `204` on valid `imageUrl`; verify `400` for missing/empty `imageUrl`; verify `404` when `imageUrl` not in restaurant's images list; verify subsequent `GET /api/restaurants/{id}` returns `thumbnail: null` when the deleted image was the thumbnail — `backend/tests/CravePlan.Api.Tests/Controllers/RestaurantsControllerTests.cs`

### Implementation for User Story 4

- [X] T043 [P] [US4] Create `ImageRow.tsx`: permanent Add Image tile (leftmost position, gray bg, border-radius, centered gray `+` icon, triggers hidden `<input type="file" accept=".jpg,.jpeg,.png,.webp">` on click, calls `uploadRestaurantImage` on file selection, appends returned URL to local images state); image tiles (same fixed aspect ratio, `object-fit: cover`, `border-radius`, × remove button overlay that calls `deleteRestaurantImage` → on success removes tile and calls `onThumbnailCleared` if tile was thumbnail, click body sets tile as thumbnail with onSelectThumbnail); prev/next slider `<button>` elements; `disabled` when at respective boundary or when all tiles fit without scroll — `frontend/src/pages/Owner/ManageTab/ImageRow.tsx`
- [X] T044 [P] [US4] Create `ImageRow.module.scss`: row container `display: flex; overflow: hidden; gap: 0.5rem`; all tiles share same fixed aspect ratio (`4:3`) and width (~120 px); Add tile `background: $color-border; border-radius: 0.5rem`; plus icon `color: $color-text-muted; font-size: 2rem`; image tiles `border-radius: 0.5rem; overflow: hidden`; selected tile `outline: 2px solid $color-primary; outline-offset: 2px`; × button `position: absolute; top: 4px; right: 4px; opacity: 0; transition: opacity 150ms`; tile`:hover` × button `opacity: 1`; slider buttons `opacity: 0.3; cursor: not-allowed` when `disabled` — `frontend/src/pages/Owner/ManageTab/ImageRow.module.scss`
- [X] T045 [US4] Replace the images row placeholder `<div>` stub in `RestaurantDetailsSection.tsx` with `<ImageRow>` component; pass `images` (from loaded restaurant), `thumbnail` (local state), `onUpload` (calls `uploadRestaurantImage`, appends URL to local images state), `onDelete` (calls `deleteRestaurantImage`, removes from local images state, shows toast warning "Thumbnail removed — please select a new one" if deleted URL was thumbnail), `onSelectThumbnail` (updates local thumbnail state) props; include `images` array and `thumbnail` in the Save payload to `PUT /api/restaurants/{id}` — `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`

**Checkpoint**: Full image lifecycle works. Add → upload → tile appears. × → immediate DELETE → tile removed (thumbnail cleared if needed). Click tile → ring. Save includes updated images list and thumbnail.

---

## Phase 7: User Story 5 — Manage Restaurant Tags (Priority: P5)

**Goal**: Tags section shows a tag-type dropdown and conditional input (searchable multi-select for standard types; plain text input for Custom). Added tags appear as styled chips in a flex-wrap row with individual remove buttons. Tag data is included in Save payload.

**Independent Test**: Select "Cuisine" type → searchable multi-select appears → pick "Italian" → chip appears below → select "Custom" → text input appears → type "Wood-fired oven" → add → second chip appears → multiple chips wrap visually into next row.

### Backend Tests for User Story 5 (REQUIRED)

- [X] T046 [P] [US5] Integration tests for `GET /api/tag-types` and `GET /api/tags/by-type/{tagTypeId}`: verify all 7 seeded tag types returned; verify tags filtered correctly by type id; verify `400` or `404` for invalid `tagTypeId` format — `backend/tests/CravePlan.Api.Tests/Controllers/TagsControllerTests.cs`

### Implementation for User Story 5

- [X] T047 [P] [US5] Create `TagChip.tsx`: displays `{tagTypeName}: {tagName ?? customValue}` label; × remove `<button>` on right; accepts `tag: RestaurantTagDto`, `onRemove: (tag: RestaurantTagDto) => void` props — `frontend/src/pages/Owner/ManageTab/TagChip.tsx`
- [X] T048 [P] [US5] Create `TagChip.module.scss`: pill shape (`border-radius: 999px`); `background: color-mix(in srgb, $color-primary 15%, transparent)` or tint; `color: $color-primary`; consistent height (`1.75rem`); × button inline, `font-size: 0.75rem`, `cursor: pointer`; `padding: 0 0.625rem` — `frontend/src/pages/Owner/ManageTab/TagChip.module.scss`
- [X] T049 [P] [US5] Create `TagManager.tsx`: tag type `<select>` dropdown (fetches `GET /api/tag-types` on mount); when a non-Custom type is selected render a searchable multi-select (`<input type="text">` filter above a scrollable checkbox list fetched from `GET /api/tags/by-type/{tagTypeId}`); when Custom type is selected render a plain `<input type="text">`; "Add" button appends selected tag(s) or custom entry to local chip list; chip row using `<TagChip>` list; `onRemove` removes chip from list; exposes `pendingTagIds: string[]` and `pendingCustomTags: UpdateCustomTagDto[]` via `onTagsChange` callback — `frontend/src/pages/Owner/ManageTab/TagManager.tsx`
- [X] T050 [P] [US5] Create `TagManager.module.scss`: add-row `display: flex; gap: 0.5rem; align-items: center`; type `<select>` and search input same height as other Section 1 inputs (`2.25rem`); "Add" button same height; chip row `display: flex; flex-wrap: wrap; gap: 0.375rem; margin-top: 0.5rem` — `frontend/src/pages/Owner/ManageTab/TagManager.module.scss`
- [X] T051 [US5] Replace the tag manager placeholder `<div>` stub in `RestaurantDetailsSection.tsx` with `<TagManager>` component; pass `initialTags` from loaded restaurant `tags` array; wire `onTagsChange` callback to local state (`pendingTagIds`, `pendingCustomTags`); include `tagIds` and `customTags` in the Save payload sent to `PUT /api/restaurants/{id}` — `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`

**Checkpoint**: Tag entry fully functional. All 7 types in picker. Multi-select with search for standard types; text input for Custom. Chips wrap. Tags included in Save and persisted.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Empty section placeholders, plan-limit enforcement, responsiveness, and final validation.

- [X] T052 [P] Add Menus `<section>` placeholder (heading "Menus" only, no content) and Reservations `<section>` placeholder (heading "Reservations" only) as visible sections 2 and 3 in the content area — `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`
- [X] T053 [P] Verify responsive layout in `ManageTab.module.scss`: on narrow viewports sidebar collapses below the content area (or uses a split drawer pattern); content sections remain scrollable; Add Image tile and image row remain usable on touch — `frontend/src/pages/Owner/ManageTab/ManageTab.module.scss`
- [X] T054 [P] Verify all visually equivalent buttons across Section 1 (Save, Add tag, image × remove) have the same declared height and that no input or button grows beyond its intended size — scan `RestaurantDetailsSection.module.scss`, `ImageRow.module.scss`, `TagManager.module.scss`, `TagChip.module.scss`
- [ ] T055 Run `dotnet test` from `backend/` — confirm all new and previously-passing tests pass with zero failures
- [ ] T056 Run full quickstart validation from `specs/011-owner-manage-restaurant/quickstart.md` — verify all sections pass end-to-end

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies — start immediately
- **Phase 2 (Foundational)**: Depends on Phase 1; blocks all user story phases
- **Phase 3 (US1)**: Depends on Phase 2 (repository Include chains, frontend types, migration applied)
- **Phase 4 (US2)**: Depends on Phase 3 (ManageTab must exist to host the new-restaurant form)
- **Phase 5 (US3)**: Depends on Phase 2 (service UpdateAsync, frontend types, restaurantService); frontend wires into Phase 3 ManageTab
- **Phase 6 (US4)**: Depends on Phase 5 (RestaurantDetailsSection must have the ImageRow stub); backend depends on Phase 2
- **Phase 7 (US5)**: Depends on Phase 5 (RestaurantDetailsSection must have TagManager stub) + T020 (TagsController providing tag-type endpoint); backend test T046 requires T020
- **Phase 8 (Polish)**: Depends on Phases 3–7

### User Story Dependencies

- **US1**: Phase 2 fully complete (migration, Include chains, mapping profile, frontend types)
- **US2**: Phase 3 complete (ManageTab exists); backend test requires Phase 2
- **US3**: Phase 2 complete (UpdateAsync, types); frontend wires into Phase 3 ManageTab
- **US4**: Phase 5 complete (RestaurantDetailsSection with stub); Phase 2 complete for backend
- **US5**: Phase 5 complete (RestaurantDetailsSection with stub); T020 complete (TagsController)

### Parallel Opportunities Within Phases

**Phase 1**: Start T001; then T002–T009 all in parallel (all different files, no interdependencies).

**Phase 2**:
- T010 (migration): begin as soon as Phase 1 is done
- T011 and T012: parallel to each other, parallel to T010
- T013 → T014: sequential (DI registration depends on `LocalImageStorageService` existing)
- T015, T016, T017: same file (`RestaurantService.cs`) — different methods, can be drafted simultaneously by splitting the file if pairing; otherwise sequence T015 → T016 → T017
- T018, T019: same controller file — parallel if multiple developers; otherwise T016 → T018, T017 → T019
- T020, T021, T022: all independent frontend work — fully parallel with all backend Phase 2 tasks

**Phase 3**: T024 and T025 in parallel; T023 in parallel; T026 after T024; T027 after T026; T028 last.

**Phase 5**: T034 and T035 in parallel; T036 after T034; T037 alongside T036.

**Phase 6**: T038–T042 all in parallel (different test files/concerns); T043 and T044 in parallel (different files); T045 after T043.

**Phase 7**: T046 parallel to T047–T050; T047–T050 all parallel (different files); T051 after T047–T050.

---

## Parallel Example: User Story 4

```
# Backend and frontend can work fully in parallel once Phase 2 is done:

Backend stream:
  T038 (AddImageAsync unit tests)     ─┐
  T039 (RemoveImageAsync unit tests)  ─┤ all in parallel
  T040 (LocalImageStorage tests)      ─┤
  T041 (POST /images int. tests)      ─┤
  T042 (DELETE /images int. tests)    ─┘

Frontend stream:
  T043 (ImageRow.tsx) ─┐ parallel
  T044 (ImageRow.scss)─┘
  └─→ T045 (wire into RestaurantDetailsSection) — depends on T043
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1 (entity/DTO scaffolding) — ~1–2 h
2. Complete Phase 2 (migration, services, infrastructure, frontend types) — ~2–3 h
3. Complete Phase 3 (US1 sidebar cards, ManageTab layout, OwnerDashboard wiring)
4. **STOP AND VALIDATE**: Sidebar shows real cards with gradients; first is auto-selected; content stub is visible; `GET /api/restaurants/mine` returns tags field

### Incremental Delivery

1. Phase 1 + Phase 2 → backend and frontend foundation complete ✓
2. Phase 3 (US1) → sidebar functional with gradient cards ✓
3. Phase 4 (US2) → new restaurant creation via blank form ✓
4. Phase 5 (US3) → details form + toggles + Save ✓
5. Phase 6 (US4) → image management (upload, delete, thumbnail) ✓
6. Phase 7 (US5) → tag management (picker, multi-select, chips) ✓
7. Phase 8 (Polish) → section placeholders, responsiveness, validation ✓
