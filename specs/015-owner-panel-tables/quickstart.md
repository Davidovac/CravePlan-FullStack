# Quickstart: Owner Panel — Tables Section

**Feature Branch**: `015-owner-panel-tables`

---

## What this feature adds

Section 4 "Tables" is added to the Owner Panel Manage tab. It is a two-panel layout:

- **Left panel**: A creation/edit form with six controls (placement select, tables count input,
  seats-count select, smoking checkbox, regular-times toggle, conditional time inputs) and a Save button.
- **Right panel**: An accordion list of table groups, one per occupied placement, each expandable
  to show batch cards (count, seats, time, smoking). Clicking a card populates the form for edit.

Backend: two new endpoints `GET` and `PUT /api/restaurants/{id}/tables`, a new `ITableService`,
and two new repository methods on the existing `ITableRepository`. **No new migration** — the
`Tables` table already exists.

---

## Implementation order

### Step 1 — Extend `ITableRepository`

File: `backend/src/CravePlan.Domain/Interfaces/ITableRepository.cs`

Add:

```csharp
Task<IReadOnlyList<Table>> GetByRestaurantIdAsync(Guid restaurantId);
Task<IReadOnlyList<Table>> GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement);
```

---

### Step 2 — Implement new methods in `TableRepository`

File: `backend/src/CravePlan.Infrastructure/Data/Repositories/TableRepository.cs`

```csharp
public async Task<IReadOnlyList<Table>> GetByRestaurantIdAsync(Guid restaurantId)
    => await DbContext.Tables
        .Where(t => t.RestaurantId == restaurantId)
        .OrderBy(t => t.Code)
        .ToListAsync();

public async Task<IReadOnlyList<Table>> GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement)
    => await DbContext.Tables
        .Where(t => t.RestaurantId == restaurantId && t.PlacedAt == placement)
        .OrderBy(t => t.Code)
        .ToListAsync();
```

---

### Step 3 — New backend DTOs

**File 1**: `backend/src/CravePlan.Application/DTOs/Tables/TableDto.cs` (new file)

```csharp
namespace CravePlan.Application.DTOs.Tables;

public sealed class TableDto
{
    public Guid Id { get; init; }
    public Guid RestaurantId { get; init; }
    public int MaxGuests { get; init; }
    public int? MinGuests { get; init; }
    public int PlacedAt { get; init; }       // int cast of TablePlacement enum
    public bool SmokingArea { get; init; }
    public string Code { get; init; } = string.Empty;
    public string? ReservableFrom { get; init; }  // "HH:mm:ss"
    public string? ReservableTo { get; init; }
}
```

**File 2**: `backend/src/CravePlan.Application/DTOs/Tables/UpdateTableBatchDto.cs` (new file)

```csharp
namespace CravePlan.Application.DTOs.Tables;

public sealed class UpdateTableBatchDto
{
    public IReadOnlyList<Guid>? BatchIds { get; init; }
    public int TableCount { get; init; }
    public int PlacedAt { get; init; }       // int value of TablePlacement
    public int MaxGuests { get; init; }
    public int? MinGuests { get; init; }
    public bool SmokingArea { get; init; }
    public bool IsRegularTimes { get; init; }
    public TimeOnly? ReservableFrom { get; init; }
    public TimeOnly? ReservableTo { get; init; }
}
```

---

### Step 4 — AutoMapper: add `Table → TableDto` mapping

File: `backend/src/CravePlan.Application/MappingProfiles/RestaurantMappingProfile.cs`

(or whichever profile file covers restaurants and their child entities)

```csharp
CreateMap<Table, TableDto>()
    .ForMember(dest => dest.PlacedAt, opt => opt.MapFrom(src => (int)src.PlacedAt))
    .ForMember(dest => dest.ReservableFrom,
        opt => opt.MapFrom(src => src.ReservableFrom.HasValue
            ? src.ReservableFrom.Value.ToString("HH:mm:ss")
            : null))
    .ForMember(dest => dest.ReservableTo,
        opt => opt.MapFrom(src => src.ReservableTo.HasValue
            ? src.ReservableTo.Value.ToString("HH:mm:ss")
            : null));
```

---

### Step 5 — New `ITableService` interface

File: `backend/src/CravePlan.Application/Interfaces/ITableService.cs` (new file)

```csharp
namespace CravePlan.Application.Interfaces;

public interface ITableService
{
    Task<IReadOnlyList<TableDto>> GetByRestaurantIdAsync(Guid restaurantId);
    Task<IReadOnlyList<TableDto>> SaveBatchAsync(Guid restaurantId, UpdateTableBatchDto dto);
}
```

---

### Step 6 — Implement `TableService`

File: `backend/src/CravePlan.Application/Services/TableService.cs` (new file)

Key methods to implement:

- **`GetByRestaurantIdAsync`**: calls `_unitOfWork.Tables.GetByRestaurantIdAsync(restaurantId)`,
  maps results via AutoMapper, returns.
- **`SaveBatchAsync`**: branches on `dto.BatchIds == null || !dto.BatchIds.Any()`:
  - **Create**: calls `GenerateCode` + `CreateBatchInternalAsync`
  - **Edit**: fetches existing records via `GetByRestaurantAndPlacementAsync`, checks placement
    change, calls `ReconcileCountAsync`
- **`GenerateCode(TablePlacement placement, int seq)`**: returns `$"{(int)placement}-{seq:D2}"`
- **`GetNextSeqNumberAsync(Guid restaurantId, TablePlacement placement)`**:
  fetches tables for placement → parses code suffixes → returns `max + 1` or `1`
- **`ReconcileCountAsync`**: handles equal/greater/lesser count cases
  (update all, add continuation codes, delete highest-seq records + update rest)
- **`TablePlacement` cast**: `dto.PlacedAt` arrives as `int`; cast via `(TablePlacement)dto.PlacedAt`
  with an `Enum.IsDefined` guard before use

---

### Step 7 — Register `ITableService` in DI

File: `backend/src/CravePlan.Infrastructure/DependencyInjection.cs`

```csharp
services.AddScoped<ITableService, TableService>();
```

(No repository registration needed — `ITableRepository` is already registered via `IUnitOfWork`.)

---

### Step 8 — Add endpoints to `RestaurantsController`

File: `backend/src/CravePlan.Api/Controllers/RestaurantsController.cs`

```csharp
// Add ITableService to constructor injection:
private readonly ITableService _tableService;

[Authorize(Policy = "OwnerOnly")]
[HttpGet("{id:guid}/tables")]
public async Task<ActionResult<IReadOnlyList<TableDto>>> GetTables(Guid id)
{
    var ownerId = await ResolveCurrentOwnerIdAsync();
    if (ownerId is null) return Forbid();
    // Verify ownership (reuse existing ownership check pattern)
    return Ok(await _tableService.GetByRestaurantIdAsync(id));
}

[Authorize(Policy = "OwnerOnly")]
[HttpPut("{id:guid}/tables")]
public async Task<ActionResult<IReadOnlyList<TableDto>>> SaveTables(
    Guid id, [FromBody] UpdateTableBatchDto dto)
{
    var ownerId = await ResolveCurrentOwnerIdAsync();
    if (ownerId is null) return Forbid();
    return Ok(await _tableService.SaveBatchAsync(id, dto));
}
```

---

### Step 9 — Backend tests

**Domain unit tests** (`CravePlan.Domain.Tests/TableTests.cs`):
- Constructor: guards (negative MaxGuests, MinGuests > MaxGuests, invalid time window)
- `Update()`: updates all mutable properties, leaves Code unchanged

**Application unit tests** (`CravePlan.Application.Tests/TableServiceTests.cs`):
- `SaveBatchAsync` create: correct number of records added, codes generated correctly
- `SaveBatchAsync` edit count-up: existing records updated, new records added with continued codes
- `SaveBatchAsync` edit count-down: excess records deleted from highest seq, rest updated
- `SaveBatchAsync` placement change: old records deleted, new records created under new placement
- `GetNextSeqNumberAsync`: returns 1 when no tables exist, returns max+1 when tables exist

**API integration tests** (`CravePlan.Api.Tests/TablesControllerTests.cs`):
- `GET /api/restaurants/{id}/tables` → 200 with correct list; 403 when not owner
- `PUT /api/restaurants/{id}/tables` create → 200 with new records; 400 on invalid payload
- `PUT /api/restaurants/{id}/tables` edit reconcile → 200 with updated list

---

### Step 10 — SCSS token

File: `frontend/src/styles/tokens.scss`

Add after existing tokens:

```scss
// Tables section
$color-table-group-bg: #C97B2A;   // muted amber-gold — table group accordion background
```

---

### Step 11 — Frontend service

File: `frontend/src/services/tableService.ts` (new file)

```typescript
import axiosInstance from './axiosConfig';
import type { TableDto, SaveTableBatchRequest } from '../types';

const BASE = (restaurantId: string) => `/api/restaurants/${restaurantId}/tables`;

export async function getTables(restaurantId: string): Promise<TableDto[]> {
  const { data } = await axiosInstance.get<TableDto[]>(BASE(restaurantId));
  return data;
}

export async function saveTables(
  restaurantId: string,
  dto: SaveTableBatchRequest
): Promise<TableDto[]> {
  const { data } = await axiosInstance.put<TableDto[]>(BASE(restaurantId), dto);
  return data;
}
```

---

### Step 12 — Frontend types: verify / update `index.ts`

File: `frontend/src/types/index.ts`

Confirm `TableDto` matches the backend shape (especially `placedAt` as `number`). Add `TableBatch`
and `SaveTableBatchRequest` types (see `data-model.md` for exact shapes).

---

### Step 13 — `TablesSection` component (two-panel container)

File: `frontend/src/pages/Owner/ManageTab/TablesSection/TablesSection.tsx` (new)

Props:
```typescript
interface TablesSectionProps {
  restaurantId: string | null;
  onTablesChanged?: (tables: TableDto[]) => void;
}
```

State: `tables: TableDto[]`, `selectedBatch: TableBatch | null`, `isLoading: boolean`, `error: string | null`

Logic:
- `useEffect([restaurantId])` → fetch tables via `getTables`; clear `selectedBatch`
- `handleSaved(updatedTables: TableDto[])` → `setTables(updatedTables)`, `setSelectedBatch(null)`,
  call `onTablesChanged?.(updatedTables)`
- `handleCardClick(batch: TableBatch)` → `setSelectedBatch(batch)`

Render:
```tsx
<div className={styles.container}>
  <TableForm
    restaurantId={restaurantId}
    selectedBatch={selectedBatch}
    onSaved={handleSaved}
  />
  <TableGroupsAccordion
    tables={tables}
    onCardClick={handleCardClick}
  />
</div>
```

---

### Step 14 — `TableForm` component

File: `frontend/src/pages/Owner/ManageTab/TablesSection/TableForm/TableForm.tsx` (new)

**State**: placement, tableCount, seatOption, smokingArea, isRegularTimes, startTime, endTime, errors, isSaving

**`SEAT_OPTIONS` constant** (module-level):
```typescript
const SEAT_OPTIONS = ['1','2','3','4','5-6','6-7','6-8','7-8','8-10','10-12'] as const;
```

**`parseSeatOption`** helper:
```typescript
function parseSeatOption(opt: string): { maxGuests: number; minGuests: number | null } {
  if (opt.includes('-')) {
    const [lo, hi] = opt.split('-').map(Number);
    return { maxGuests: hi, minGuests: lo };
  }
  return { maxGuests: Number(opt), minGuests: null };
}
```

**Edit population** via `useEffect([selectedBatch])`:
- When `selectedBatch` is non-null: derive `seatOption` from `minGuests`/`maxGuests`, set all fields
- When null: reset to defaults

**Save logic**:
- Validate required fields; if `!isRegularTimes`: validate both time fields and order
- Build `SaveTableBatchRequest`: `batchIds: selectedBatch?.tableIds ?? null`, parsed guests,
  `reservableFrom`/`reservableTo` = null when `isRegularTimes`, `"HH:mm:ss"` strings otherwise
- Call `saveTables(restaurantId, dto)` → call `onSaved(result)`

**Controls**: `<select>` for placement and seats; `<input type="number">` for count;
`<input type="checkbox">` for smoking and regular-times; `<input type="time">` for time inputs
(disabled when `isRegularTimes`).

---

### Step 15 — `TableGroupsAccordion` component

File: `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableGroupsAccordion.tsx` (new)

**Props**: `tables: TableDto[]`, `onCardClick: (batch: TableBatch) => void`

**State**: `expandedPlacement: number | null`

**Derived data**: Group `tables` into `Map<number, TableBatch[]>` using the batch-grouping logic
(same placement + same guests + same smoking + same time window → one batch).

**Toggle logic**:
```typescript
const handleToggle = (placement: number) => {
  setExpandedPlacement(prev => prev === placement ? null : placement);
};
```

**Empty state**: When `tables.length === 0`, render a centred paragraph with the empty-state message
at `minHeight` matching the form panel.

**Accordion SCSS animation** (`max-height` approach — see research.md §6):
```scss
.groupContent {
  overflow: hidden;
  max-height: 0;
  transition: max-height 280ms ease-in-out;

  &.expanded {
    max-height: 2000px;
  }
}
```

**Group header**: placement name (derive display string from integer — a `PLACEMENT_LABELS` map
constant), chevron icon toggles `↑`/`↓` direction based on `isExpanded`.

---

### Step 16 — `TableBatchCard` component

File: `frontend/src/pages/Owner/ManageTab/TablesSection/TableGroupsAccordion/TableBatchCard.tsx` (new)

**Props**: `batch: TableBatch`, `onClick: () => void`

**Displays**:
- `Tables: {batch.tableCount}`
- `Seats: {batch.minGuests != null ? `${batch.minGuests}-${batch.maxGuests}` : batch.maxGuests}`
- Time: `batch.isRegularTimes ? "Regular times" : formatTimeRange(batch.reservableFrom, batch.reservableTo)`
- Smoking: icon or label based on `batch.smokingArea`

---

### Step 17 — Wire into `ManageTab.tsx`

File: `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`

Add Section 4 block after the Work Schedule section:

```tsx
<section className={`${styles.contentSection} ${styles.tablesSection}`}>
  <div className={styles.sectionHeader}>
    <p className={styles.eyebrow}>Section 4</p>
    <h2>Tables</h2>
  </div>
  <TablesSection
    restaurantId={activeRestaurant?.id ?? null}
    onTablesChanged={handleTablesChanged}
  />
</section>
```

Add `handleTablesChanged` callback if `ManageTab` needs to update its `activeRestaurant` tables
reference (otherwise leave `onTablesChanged` unused at this level).

---

## Key behaviours to verify manually

1. Save creates the correct number of table records with consecutive codes for the selected placement
2. Save after a card click updates records in place — no duplicates
3. Reducing count deletes only the highest-sequenced records
4. Switching placements in edit mode: old records gone, new records under new placement
5. Accordion: only one group open at a time; second click collapses the open group first
6. "Regular times?" unchecked: time inputs enabled; rechecked: inputs disabled and values ignored
7. Empty state right panel height equals left form height
8. `$color-table-group-bg` amber-gold is visually distinct and reads as an intentional design choice
