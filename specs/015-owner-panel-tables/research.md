# Research: Owner Panel — Tables Section

**Feature Branch**: `015-owner-panel-tables`
**Phase**: 0 — Research complete

---

## 1. Backend endpoint status for Tables

### Investigation

`ITableRepository` already exists in `CravePlan.Domain/Interfaces/ITableRepository.cs` with one
method beyond the generic repository: `CountByPlacementAsync(Guid restaurantId, TablePlacement placement)`.
`ITableRepository.Tables` is already a property on `IUnitOfWork`. No `ITableService`, `TableService`,
or table-level controller endpoints exist. No backend DTOs for tables exist (`TableDto.cs`,
`CreateTableBatchDto.cs`, `UpdateTableBatchDto.cs` — all missing). Frontend TypeScript types
(`TableDto`, `CreateTableDto`, `UpdateTableDto`) already exist in `frontend/src/types/index.ts`.

### Decision: Add `GetByRestaurantIdAsync` + `GetByRestaurantAndPlacementAsync` to ITableRepository; create `ITableService` + `TableService`; add two endpoints to `RestaurantsController`

- **What**: Add `Task<IReadOnlyList<Table>> GetByRestaurantIdAsync(Guid restaurantId)` and
  `Task<IReadOnlyList<Table>> GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement)`
  to `ITableRepository` and implement in `TableRepository`. Create `ITableService` in
  Application/Interfaces and `TableService` in Application/Services covering
  `GetByRestaurantIdAsync`, `CreateBatchAsync`, and `UpdateBatchAsync`.
  Add `GET /api/restaurants/{id}/tables` (owner auth) and `PUT /api/restaurants/{id}/tables`
  (owner auth) to `RestaurantsController`.
- **Rationale**: Mirrors the `WorkScheduleService` + `WorkScheduleRepository` pattern established
  in spec-014. A dedicated service keeps `RestaurantService` from growing into a God-object
  (Constitution Principle IV).
- **Alternatives considered**: Adding table methods to `IRestaurantService` directly — rejected
  because it violates single-responsibility and would make an already-large service even larger.

---

## 2. Table batch concept and code generation

### Investigation

The `Table` entity uses an auto-generated `Code` in the format `{placementEnumIndex}-{paddedSeqNumber}`
(e.g., `2-01` for Terrace). The domain entity has `private set` on `Code` and the `Table.Create()`
factory method generates the code at creation time. `Code` is **not** updatable via `Table.Update()`.
The `TablePlacement` enum is:
`Indoor=0, Bar=1, Terrace=2, Patio=3, Rooftop=4, Outdoor=5, PrivateRoom=6, Lounge=7`.

The spec groups tables sharing the same `{PlacedAt, MinGuests, MaxGuests, SmokingArea, ReservableFrom, ReservableTo}`
as a "batch" for frontend display. The count reconciliation on edit (add highest-seq / delete highest-seq)
must compare the requested count against the size of the matching batch returned from the database.

### Decision: `TableService` generates codes server-side; `GetByRestaurantAndPlacementAsync` retrieves existing codes for sequence continuation

- **What**: `TableService.CreateBatchAsync` queries `CountByPlacementAsync` (already exists) to
  determine the next sequence number, then calls `Table.Create()` N times in a loop.
  `TableService.UpdateBatchAsync` receives a `batchId` (the list of `Table.Id` values returned
  from the client when a card is clicked) and a new `UpdateTableBatchDto`. It fetches the existing
  records, compares sizes, adds or deletes as needed, then calls `Table.Update()` on all survivors.
  A placement change means deleting all old records and calling `CreateBatchAsync` for the new
  placement.
- **Rationale**: Server-side code generation is always authoritative; the client never supplies codes.
  Deriving the next seq from `CountByPlacementAsync` (already available) avoids gaps even if some
  tables were individually deleted from a past batch.
- **Alternatives considered**: Client sends desired codes — rejected because clients should not
  control generated identifiers (security and integrity concern).

---

## 3. Save endpoint design — create vs. update

### Investigation

The spec describes two use cases sharing one Save button: (a) new creation from an empty form,
and (b) editing from a card click. In case (b) the client holds a list of `Table.Id` values (one
per card). In case (a) no IDs exist yet.

A single `PUT /api/restaurants/{id}/tables` endpoint that accepts an optional `batchIds` array
cleanly handles both: if `batchIds` is null/empty → create; if `batchIds` is present → update/reconcile.

### Decision: One `PUT` endpoint handling both create and update via optional `batchIds`

- **What**: `UpdateTableBatchDto` has `IReadOnlyList<Guid>? BatchIds` (null = create), `int TableCount`,
  `TablePlacement PlacedAt`, `int MaxGuests`, `int? MinGuests`, `bool SmokingArea`,
  `bool IsRegularTimes`, `TimeOnly? ReservableFrom`, `TimeOnly? ReservableTo`.
  The service checks `BatchIds == null || BatchIds.Count == 0` to branch into create vs. reconcile.
- **Rationale**: One endpoint is simpler for the client and server alike; the conditional branch is
  single-responsibility inside `TableService`. A separate POST + PATCH/PUT pair would force the
  frontend to track create/edit mode explicitly and make two different service calls.
- **Alternatives considered**: POST (create) + PATCH (edit) — rejected because it duplicates the
  DTO shape and forces mode-tracking into the frontend state machine unnecessarily.

---

## 4. Frontend state and batch card representation

### Investigation

`WorkScheduleSection.tsx` is the closest structural parallel: it owns local form state derived
from an incoming DTO prop, uses `useEffect([restaurantId, schedule])` to reset on restaurant
change, and calls its service on Save and bubbles the result up via `onSaved`. No accordion
or collapsible component exists anywhere in the frontend codebase.

For the accordion, the "exclusive open" constraint (one expanded at a time) is cleanly managed
by a single `expandedPlacement: TablePlacement | null` state variable in `TableGroupsAccordion`.
Each group reads `isExpanded = expandedPlacement === placement` and calls
`onToggle(placement)` on header click.

The `TableForm` needs a `selectedBatch: TableBatch | null` prop where `TableBatch` is a frontend
type grouping the matching `TableDto[]` from the fetched list. When `selectedBatch` is non-null,
the form is in edit mode; when null, it is in create mode.

### Decision: `TablesSection` owns shared state; `TableForm` and `TableGroupsAccordion` are controlled children

- **What**: `TablesSection` holds `tables: TableDto[]`, `selectedBatch: TableBatch | null`, and
  `expandedPlacement: TablePlacement | null`. It renders `<TableForm>` and `<TableGroupsAccordion>`
  passing props + callbacks. On `TableGroupsAccordion.onCardClick(batch)` → sets `selectedBatch`.
  On `TableForm.onSaved(updatedTables)` → refreshes the tables list and clears `selectedBatch`.
- **Rationale**: Prop-drilling is acceptable here given the shallow component tree (3 levels max).
  No global state (context/store) needed for a single-section feature.
- **Alternatives considered**: Lifting state to `ManageTab` — rejected because other sections do
  not need access to table state; keeping it local to `TablesSection` is simpler and more cohesive.

---

## 5. Seats dropdown → MinGuests / MaxGuests derivation

### Investigation

The spec defines these exact dropdown options:
`"1", "2", "3", "4", "5-6", "6-7", "6-8", "7-8", "8-10", "10-12"`.

Single-number options → MaxGuests = N, MinGuests = null.
Range options → MaxGuests = higher, MinGuests = lower.

This derivation must happen before the API call on the frontend (the API receives `maxGuests` +
`minGuests`), and can optionally be validated again on the backend.

### Decision: Parse seats option to `{maxGuests, minGuests}` in a `parseSeatOption(option: string)` helper in TableForm

- **What**: A small pure function `parseSeatOption(option: string): { maxGuests: number; minGuests: number | null }`.
  Named constant array `SEAT_OPTIONS = ["1", "2", "3", "4", "5-6", "6-7", "6-8", "7-8", "8-10", "10-12"]`
  defined in a module-level constant.
- **Rationale**: Pure derivation logic isolated in a helper satisfies Constitution Principle IV
  (single responsibility). The constant array satisfies the "no magic values" rule.
- **Alternatives considered**: Parsing on the backend from a string field — rejected because it
  would require the API to accept an untyped string, creating a less strict contract. The numeric
  values are more precise for the backend.

---

## 6. Accordion animation approach

### Investigation

No existing animation CSS or helper exists in the frontend. The spec requires smooth expand/collapse
completing within 350 ms. The technically correct CSS approach for height-based accordion animation
requires knowledge of the expanded height at runtime (since `height: auto` cannot be animated
directly with `transition`). Two viable approaches:

- **Option A**: `max-height` transition — animate `max-height` from `0` to a safe ceiling (e.g., `2000px`).
  Simple and pure CSS. The animation duration relative to actual content height causes the ease
  curve to feel slightly non-linear on short content, but it is imperceptible in practice for card
  lists of fewer than ~10 items.
- **Option B**: JS-driven `height` animation using `useRef` to read `scrollHeight` and set explicit
  pixel height before transition. More accurate ease curve. Slightly more complex.

### Decision: Use `max-height` CSS transition via SCSS and a React `isExpanded` class toggle

- **What**: Each accordion group's content wrapper has `overflow: hidden; max-height: 0; transition: max-height 280ms ease-in-out;` when collapsed and `max-height: 2000px;` when `.expanded` class is applied. The `isExpanded` boolean drives the class toggle in React.
- **Rationale**: Pure CSS with SCSS class toggle is simpler, has zero JS overhead on the animation
  path, and is sufficient for the realistic card count per placement (typically 1–5 cards). Meets
  the ≤ 350 ms spec constraint comfortably.
- **Alternatives considered**: Option B (JS scrollHeight) — rejected as over-engineered for this
  use case (Constitution Principle IV — no over-engineering).

---

## 7. Accordion group background color (new SCSS token)

### Investigation

The spec mandates a unique, intentional accent color for group container backgrounds, distinct from
all existing palette entries. Existing tokens: `$color-primary: #E4572E` (burnt orange),
`$color-secondary: #1F1F1F`, `$color-background: #F4F1EE` (warm off-white), `$color-surface: #FFFFFF`,
`$color-accent: #6B8E23` (olive green), `$color-text: #2A2A2A`.

A warm amber tone (`#C97B2A` — a muted, earthy amber-gold) creates a sense of warmth and "tabletop wood"
without clashing with the primary burnt orange. It is dark enough to carry white text for placement
names but distinct from the primary CTA orange. At ~60% opacity or as a tinted surface it works
for cards.

### Decision: New token `$color-table-group-bg: #C97B2A` — muted amber-gold

- **What**: Add `$color-table-group-bg: #C97B2A;` to `tokens.scss`. Use as the background color for
  accordion group headers and (at ~15% opacity via `rgba`) for expanded group body backgrounds.
  Cards within the group use `$color-surface` (#FFFFFF) to lift cleanly above the amber tint.
- **Rationale**: Amber-gold reads as "table surface / wood grain" — thematically appropriate for a
  table management section. It contrasts meaningfully from both `$color-primary` (red-orange CTA)
  and `$color-accent` (olive). Follows Constitution Principle VI (design token, food-forward theme).
- **Alternatives considered**: A deep teal (`#2A6B6B`) — considered but rejected because it reads
  cooler/tech and feels inconsistent with the warm food aesthetic. A desaturated purple — rejected
  for the same reason.
