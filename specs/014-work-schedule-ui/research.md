# Research: Owner Panel — Work Schedule Section

**Feature Branch**: `014-work-schedule-ui`
**Phase**: 0 — Research complete

---

## 1. Backend endpoint status for WorkSchedule

### Investigation

The frontend `scheduleService.ts` already references:

- `GET /restaurants/{restaurantId}/schedule` — read the schedule
- `PUT /restaurants/{restaurantId}/schedule/entries/{entryId}` — per-entry update

No corresponding backend controller endpoints exist in `RestaurantsController.cs` or
any other controller. The domain entities (`WorkSchedule`, `WorkScheduleEntry`), DTOs
(`WorkScheduleDto`, `WorkScheduleEntryDto`, `UpdateScheduleEntryDto`), and
mapping profiles (`RestaurantMappingProfile`) already exist. The repositories include
the work schedule via `.Include(restaurant => restaurant.WorkSchedule).ThenInclude(...)`,
and the `RestaurantDetailDto` already includes `WorkScheduleDto? WorkSchedule`.

### Decision: Add a new `IWorkScheduleService` + `WorkScheduleService`; expose via `RestaurantsController`

- **What**: Create `IWorkScheduleService` in Application/Interfaces, `WorkScheduleService`
  in Application/Services. Add `IWorkScheduleRepository` to Domain/Interfaces and its
  implementation to Infrastructure. Register in `IUnitOfWork`. Add new controller actions:
  `GET /restaurants/{id}/schedule` and `PUT /restaurants/{id}/schedule` (batch, replaces
  the per-entry endpoint pattern). The new PUT receives all 7 entries plus the annotation
  in one call.
- **Rationale**: A service/repository pair mirrors every other domain area in the codebase
  (menus, tags, etc.). The batch PUT is simpler for the client — one call to save the
  whole schedule — and is a better fit for a form that saves everything at once.
- **Alternatives considered**: Adding methods to `IRestaurantService` directly — rejected
  because it violates single-responsibility; `RestaurantService` is already large.

---

## 2. Announcement property on WorkSchedule

### Investigation

`WorkSchedule` currently has: `Id`, `RestaurantId`, `Restaurant`, `Entries`.
`WorkScheduleDto` has: `Id`, `RestaurantId`, `Entries`.
Neither has an `Announcement` field. The spec requires a nullable string property.

### Decision: Add `Announcement` to domain entity, DTO, and migration

- **What**: Add `public string? Announcement { get; private set; }` to `WorkSchedule`
  with an `UpdateAnnouncement(string? value)` method. Add `public string? Announcement`
  to `WorkScheduleDto`. Add EF column config (nullable varchar, max 500) in `ApplicationDbContext`,
  and create a new EF Core migration.
- **Rationale**: The announcement is schedule-level data (one per restaurant schedule),
  not entry-level. Placing it on `WorkSchedule` is the correct aggregate root.
- **Alternatives considered**: Placing it on `Restaurant` directly — rejected because
  it semantically belongs to the schedule, not the restaurant core entity.

---

## 3. Batch update DTO shape

### Investigation

Current `UpdateScheduleEntryDto` has: `IsDayOff`, `OpenTime`, `CloseTime`. There is no
existing batch/wrapper DTO.

### Decision: New `UpdateWorkScheduleDto` wrapping entries + announcement

- **What**: Create `UpdateWorkScheduleDto` with `string? Announcement` and
  `IReadOnlyList<UpdateScheduleEntryRequest> Entries`. Create `UpdateScheduleEntryRequest`
  with `Guid EntryId`, `bool IsDayOff`, `TimeOnly? OpenTime`, `TimeOnly? CloseTime`.
  Retain the existing `UpdateScheduleEntryDto` as-is to avoid breaking existing code.
- **Rationale**: The new batch DTO is purpose-built for the new endpoint. Keeping the
  old DTO avoids touching other layers that may reference it.
- **Alternatives considered**: Re-using `UpdateScheduleEntryDto` in a list wrapper —
  rejected because it does not carry the `EntryId` needed to match entries.

---

## 4. Frontend chromatic gradient approach (CSS technique)

### Investigation

The spec requires a continuous colour wash flowing across the 4 columns:
Day of Week → Open Time → Close Time → Is Day Off, using:
- Cyan (#00BFFF, "sky blue") — active / open-time
- Warm Amber (#FF8C00) — closing / evening
- Violet (#8B00FF) — rest / day-off

The colour semantics are logical: opening hours = fresh sky blue; closing = warm amber
sunset; day off = deep violet/rest.

### Decision: Per-cell `linear-gradient` backgrounds using SCSS design tokens

- **What**: Add three new SCSS schedule-specific tokens to `tokens.scss`:
  `$color-schedule-open: #00BFFF`, `$color-schedule-close: #FF8C00`,
  `$color-schedule-off: #8B00FF`. Apply per-cell backgrounds:
  - DayOfWeek cell: `linear-gradient(90deg, #fff, rgba($color-schedule-open, 0.85))`
  - OpenTime cell: `linear-gradient(90deg, rgba($color-schedule-open, 0.85), $color-schedule-open 50%, rgba($color-schedule-close, 0.55))`
  - CloseTime cell: `linear-gradient(90deg, rgba($color-schedule-close, 0.55), $color-schedule-close 50%, rgba($color-schedule-off, 0.5))`
  - IsDayOff cell: `linear-gradient(90deg, rgba($color-schedule-off, 0.5), $color-schedule-off 48%, rgba(40, 0, 80, 0.97) 100%)`
    — The IsDayOff right edge darkens to a near-black deep violet for the "dramatic" cutoff
- **Rationale**: Per-cell gradients let each column own its background independently,
  are maintainable, and can match the connecting edge colours exactly. All colour values
  use SCSS tokens — no hardcoded hex in component SCSS. The opacity at connecting edges
  ensures both sides of each column boundary have the same RGBA value, creating a seamless
  colour flow when cells are adjacent without gap.
- **Alternatives considered**:
  - Single gradient on the row container — rejected because CSS does not allow the gradient
    to "stretch" across a flex row of varying proportions cleanly without JS measurements.
  - Radial gradient per cell — rejected because it creates a bubble effect; the linear
    approach flows naturally from left to right.
  - Third-party colour library — rejected (no unapproved libraries allowed).

---

## 5. Right panel layout (Announcement, max-width 40%)

### Investigation

The spec requires: the right panel fills remaining space after the left panel, but its
`max-width` must not exceed 40% of the Work Schedule section width. The two panels must
be the same height and there must be no visible gap. The textarea must fill the full
height of the panel.

### Decision: CSS Flexbox with `flex-shrink`, `max-width: 40%`, and `height: 100%`

- **What**: The Work Schedule section uses `display: flex; gap: 1rem` with:
  - Left panel: `flex: 1 1 auto` (grows to fill most of the space)
  - Right panel: `flex: 0 0 auto; max-width: 40%; min-width: 280px; align-self: stretch`
  - Announcement `<textarea>`: `width: 100%; height: 100%; box-sizing: border-box; resize: none`
- **Rationale**: `align-self: stretch` on the right panel makes it match the left panel
  height without JS. `flex: 0 0 auto` prevents it from growing beyond `max-width`. `resize: none`
  prevents user-resize breaking the layout.
- **Alternatives considered**: CSS Grid — viable but adds more complexity for a simple
  2-column layout; flexbox is already used throughout ManageTab.

---

## 6. Character counter for Announcement

### Investigation

The spec requires a 500-character maximum with a visible counter. No existing component
in the codebase handles this pattern.

### Decision: Inline counter via controlled `<textarea>` state in React

- **What**: The `WorkScheduleSection` component holds `announcement` as local controlled
  state. Below the `<textarea>`: `<span>{announcement.length} / 500</span>`. The textarea
  has `maxLength={500}`.
- **Rationale**: No new library; the `maxLength` attribute enforces the limit natively;
  the character counter is pure JSX.
- **Alternatives considered**: A reusable CharacterCounter component — overkill for a
  single use in this feature.
