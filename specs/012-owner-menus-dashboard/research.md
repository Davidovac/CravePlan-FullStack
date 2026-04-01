# Research: Owner Panel — Menus Section Dashboard

**Branch**: `012-owner-menus-dashboard`  
**Phase**: 0 — Unknowns resolved before Phase 1 design

---

## Decision 1: Drag-to-Reorder Section Tabs — Native HTML5 DnD vs Library

**Decision**: Use the browser's HTML5 Drag and Drop API natively for tab reordering. No third-party
drag library is introduced.

**Rationale**: The spec requires dragging section tabs left/right within a single row. The HTML5
`draggable` attribute plus `dragstart`, `dragover`, and `drop` events handle this interaction without
any dependency. React state is updated optimistically on drop; the API call batch-updates all
`PriorityNumber` values in one request. A single hook (`useSectionDrag`) encapsulates the gesture so
the tab bar component stays clean.

**Alternatives considered**:
- `@dnd-kit/core` — Rejected: third-party UI library; requires a constitution amendment. Provides
  touch fallback and accessibility extras not required by this spec iteration.
- `react-beautiful-dnd` — Rejected: same grounds as above; also larger bundle size.

---

## Decision 2: Auto-Save Debounce Pattern

**Decision**: A custom `useDebounce(value, 1000)` hook (reusing the pattern already applied in the
restaurant details form) is applied to each auto-saved field. On stable value → trigger save API call.
"Stable" means 1 000 ms of no further input changes.

Fields that auto-save:
- Menu name (menu tab label update after save)
- Section name (section tab label update after save)
- `PhotosPriority` checkbox (toggle → immediate PATCH, debounce not needed for boolean)

Fields that do **not** auto-save:
- MenuItem name and price (all rows in a section are persisted together on explicit Save button click)

**Rationale**: Reusing an existing debounce hook keeps no new dependency surface. The 1-second window
matches the spec exactly and is a well-established UX pattern for inline name fields.

**Alternatives considered**:
- `use-debounce` npm package — Rejected: unnecessary dependency for a 5-line hook already present in
  the codebase pattern.
- Immediate save on every keystroke — Rejected: too many API calls; no visual stability for the user.

---

## Decision 3: DishImage Upload Endpoint Structure

**Decision**: Upload endpoint is `POST /api/menus/{menuId}/items/{menuItemId}/images`. The endpoint
receives a `multipart/form-data` request, reuses `IImageStorageService.SaveAsync()`, creates both the
`DishImage` record and the `DishImageAssignment` record in a single use-case, and returns the
`DishImageAssignmentDto`.

Ownership check: resolve menu → restaurant → owner; must match authenticated user.

**Rationale**: The route nests the image under `menuId` and `menuItemId`, which gives the server all
three FKs needed for `DishImageAssignment` (Menu, MenuItem, DishImage) in one call. Reusing
`IImageStorageService` satisfies Constitution II (no Infrastructure leakage) and V (abstraction
preserved).

**Alternatives considered**:
- Separate image upload then link — Rejected: two API calls from the client per image; user-visible
  orphan risk if the second call fails.
- Store images directly on `MenuItem.Images` (the existing `text[]` column) — Rejected: spec
  explicitly defines `DishImage` and `DishImageAssignment` as first-class entities to support future
  order management and the Photos gallery aggregation.

---

## Decision 4: Section Reorder API Strategy

**Decision**: A single `PUT /api/menus/{menuId}/sections/reorder` endpoint accepts an ordered array of
section IDs. The backend assigns `PriorityNumber` 1..n in the same order as the array and commits in
one transaction.

**Rationale**: A single round-trip is all the spec requires ("drag triggers one API call"). Sending
the full ordered list is idempotent and avoids the partial-update complexity of PATCH-ing individual
records.

**Alternatives considered**:
- PATCH individual `PriorityNumber` per section — Rejected: N API calls; potential race conditions
  if requests arrive out of order.
- Store section order as an ordered list on `Menu` — Rejected: denormalised; breaks clean separation
  already established by `MenuSection.PriorityNumber`.

---

## Decision 5: DishImageAssignment Modelling in EF Core

**Decision**: `DishImageAssignment` is modelled as a full entity (not an EF Core skip-navigation join
table) because it carries a payload property (`Order: int`). It has its own `Guid` PK. A unique index
on `{MenuId, MenuItemId, DishImageId}` is added to prevent duplicate assignments.

**Rationale**: EF Core's implicit join table support does not support additional payload columns
without explicitly configuring the join entity. An explicit entity is the standard pattern; it keeps
the Domain model correct (Constitution II).

**Default `Order` value**: assigned server-side as `(count of existing DishImageAssignment rows for
that MenuItem) + 1` at the time of creation.

---

## Decision 6: Photos Gallery — Pull via Menu FK

**Decision**: `GET /api/menus/{menuId}/dish-images` returns all `DishImageAssignment` rows for the
given menu (joined with `DishImage` and `MenuItem`) regardless of which section the item belongs to.

**Rationale**: The spec explicitly requires "images pulled with Menu FK over the join table (which
means all menu images)". This is a direct query:

```sql
SELECT dia.*, di.*, mi.Name
FROM DishImageAssignments dia
JOIN DishImages di ON di.Id = dia.DishImageId
JOIN MenuItems mi ON mi.Id = dia.MenuItemId
WHERE dia.MenuId = @menuId
ORDER BY dia."Order"
```

**Alternatives considered**:
- Pull images section-by-section and merge in frontend — Rejected: multiple API calls; inconsistent
  with spec requirement; Photos tab does not depend on section selection.

---

## Decision 7: MenuSection.PriorityNumber — Initial Assignment

**Decision**: When the first section ("Main") is auto-created on menu save, it receives
`PriorityNumber = 1`. Each subsequent section created via the "+" tab receives
`PriorityNumber = (max existing PriorityNumber for that menu) + 1`, resolved server-side at creation
time.

**Rationale**: Ensures ordering is deterministic from the moment of creation without any additional
client-sent data. The "Main" default section always starts at position 1, consistent with its slot
between "Photos" (virtual) and any future sections.

---

## Decision 8: Menu Name Auto-Create + Default Section Initialisation

**Decision**: `POST /api/restaurants/{restaurantId}/menus` creates both the `Menu` record and the
default "Main" `MenuSection` record in the same request, inside a single unit-of-work transaction.

**Rationale**: Removing the need for a second API call to create the initial section simplifies the
frontend state machine: after one create call the entire initial structure (menu + "Main" section)
is available. The spec states "three default tabs — Photos, Main, +" appear after naming — "Main" is
the first real section.

---

## Decision 9: UpdateMenu vs PatchMenu

**Decision**: Use `PATCH /api/menus/{menuId}` for all single-field updates (name rename,
`PhotosPriority` toggle). The request body is a partial update schema containing only the fields the
caller wishes to change. Both fields (`Name`, `PhotosPriority`) are nullable in the PATCH schema; a
null field means "do not change".

**Rationale**: Menu name and `PhotosPriority` are updated independently and at different times (name
during tab naming, `PhotosPriority` inside the Photos section). A single flexible PATCH avoids two
separate controller actions for trivially different updates.

**Alternatives considered**:
- Separate `PUT /api/menus/{menuId}/name` and `PUT /api/menus/{menuId}/photos-priority` — Rejected:
  over-proliferates endpoints for a trivial distinction.
- Full PUT body (requires all fields) — Rejected: forces the client to send the full current state
  on every auto-save trigger, adding round-trip overhead and stale-data risk.
