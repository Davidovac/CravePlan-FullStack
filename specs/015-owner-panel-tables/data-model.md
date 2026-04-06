# Data Model: Owner Panel — Tables Section

**Feature Branch**: `015-owner-panel-tables`

---

## Entity Changes

### 1. Table (Domain Entity — `CravePlan.Domain`)

**No structural changes to the entity.** The entity is fully modelled and all required properties exist.
This feature adds no new columns, no new migration, and no changes to the `Table` constructor or `Update()`.

```
Table (existing — no changes)
├── Id                  Guid
├── RestaurantId        Guid
├── Restaurant          Restaurant          (navigation)
├── MaxGuests           int
├── MinGuests           int?
├── PlacedAt            TablePlacement      (integer enum, stored as int in DB)
├── SmokingArea         bool
├── Code                string              (auto-generated, immutable after creation)
├── ReservableFrom      TimeOnly?
└── ReservableTo        TimeOnly?
```

**Constructor guards** (domain invariants, for reference in tests):
- `maxGuests` must be > 0
- `minGuests`, when provided, must be > 0 and ≤ `maxGuests`
- `reservableFrom` < `reservableTo` when both provided
- `code` must not be null/whitespace

**`Table.Update()` signature** (existing, unchanged):
```csharp
public void Update(int maxGuests, int? minGuests, TablePlacement placedAt,
                   bool smokingArea, TimeOnly? reservableFrom, TimeOnly? reservableTo)
```
`Code` and `Id` are immutable — `Update()` does not accept a new code.

---

### 2. TablePlacement Enum (Domain Enum — `CravePlan.Domain`)

**No changes.** Enum and its integer indices are the authoritative source for code generation.

```
TablePlacement
├── Indoor      = 0
├── Bar         = 1
├── Terrace     = 2
├── Patio       = 3
├── Rooftop     = 4
├── Outdoor     = 5
├── PrivateRoom = 6
└── Lounge      = 7
```

---

### 3. ITableRepository (Domain Interface — `CravePlan.Domain/Interfaces`)

**Additions to existing interface.**

```
ITableRepository (existing methods retained unchanged)
├── GetByIdAsync(Guid id)                   → Task<Table?>        [existing, inherited]
├── GetAllAsync()                           → Task<IReadOnlyList<Table>>  [existing, inherited]
├── AddAsync(Table entity)                  → Task<Table>         [existing, inherited]
├── UpdateAsync(Table entity)               → Task                [existing, inherited]
├── DeleteAsync(Guid id)                    → Task                [existing, inherited]
├── CountByPlacementAsync(restaurantId, placement)  → Task<int>   [existing]
├── GetByRestaurantIdAsync(Guid restaurantId)        → Task<IReadOnlyList<Table>>    [NEW]
└── GetByRestaurantAndPlacementAsync(Guid restaurantId, TablePlacement placement)  → Task<IReadOnlyList<Table>>  [NEW]
```

`GetByRestaurantAndPlacementAsync` is used during the code-generation sequence continuation
(fetch the highest existing code number for a placement) and during batch reconciliation
(fetch the exact records belonging to a batch for a given placement).

---

## New DTOs (Application Layer — `CravePlan.Application/DTOs/Tables/`)

### 4. TableDto

Read DTO returned by `GET /api/restaurants/{id}/tables` and by `PUT /api/restaurants/{id}/tables`.

```
TableDto
├── Id              Guid
├── RestaurantId    Guid
├── MaxGuests       int
├── MinGuests       int?
├── PlacedAt        int                 (raw enum integer — consistent with existing frontend TableDto.placedAt)
├── SmokingArea     bool
├── Code            string
├── ReservableFrom  string?             ("HH:mm:ss" format from TimeOnly serialisation)
└── ReservableTo    string?             ("HH:mm:ss" format)
```

AutoMapper rule: `Table → TableDto` — all properties map by name convention; `PlacedAt`
(TablePlacement enum) maps to `int` via explicit cast configuration.

---

### 5. UpdateTableBatchDto

Single DTO for both create and update. Used as the `[FromBody]` parameter of `PUT /api/restaurants/{id}/tables`.

```
UpdateTableBatchDto
├── BatchIds        IReadOnlyList<Guid>?    (null or empty = create; populated = edit)
├── TableCount      int                     (≥ 1)
├── PlacedAt        TablePlacement          (enum value as integer)
├── MaxGuests       int                     (> 0)
├── MinGuests       int?
├── SmokingArea     bool
├── IsRegularTimes  bool
├── ReservableFrom  TimeOnly?               (required when IsRegularTimes = false)
└── ReservableTo    TimeOnly?               (required when IsRegularTimes = false)
```

**Validation rules** on the DTO:
- `TableCount >= 1`
- `MaxGuests >= 1`
- `MinGuests`, when provided, must be > 0 and ≤ MaxGuests
- When `IsRegularTimes = false`: both `ReservableFrom` and `ReservableTo` must be present and
  `ReservableFrom < ReservableTo`
- `BatchIds`, when provided, must not be an empty list (either null/omitted or a non-empty list)

---

## New Service Interface (Application Layer — `CravePlan.Application/Interfaces/`)

### 6. ITableService

```
ITableService
├── GetByRestaurantIdAsync(Guid restaurantId)
│       → Task<IReadOnlyList<TableDto>>
│         Returns all tables for the restaurant ordered by Code ascending.
│
└── SaveBatchAsync(Guid restaurantId, UpdateTableBatchDto dto)
        → Task<IReadOnlyList<TableDto>>
          Create or update/reconcile a batch. Returns the updated full table list
          for the restaurant after the operation (enables the frontend to refresh state
          in a single call).
```

---

## Service Logic Summary (Application Layer — `TableService`)

### Code Generation (`private string GenerateCode(TablePlacement placement, int seqNumber)`)
- Format: `{(int)placement}-{seqNumber:D2}` → e.g., placement Terrace (2), seq 3 → `"2-03"`
- Called inside `CreateBatchAsync` for each new table in the batch

### Sequence Continuation (`private async Task<int> GetNextSeqNumberAsync(Guid restaurantId, TablePlacement placement)`)
- Calls `GetByRestaurantAndPlacementAsync` to get all existing tables for that placement
- Parses the numeric suffix from each `Code` string (split on `-`, take last segment, parse int)
- Returns `max + 1`; returns `1` if no tables exist for that placement

### Create Batch (`private async Task CreateBatchAsync(Guid restaurantId, UpdateTableBatchDto dto)`)
- Gets next seq number from `GetNextSeqNumberAsync`
- Loops `dto.TableCount` times: creates a `Table`, adds via repository
- Derives `ReservableFrom`/`ReservableTo` as null when `dto.IsRegularTimes = true`

### Reconcile Batch (`private async Task ReconcileCountAsync(IReadOnlyList<Table> existing, int targetCount, UpdateTableBatchDto dto)`)
- If `targetCount == existing.Count`: update all via `Table.Update()` + `UpdateAsync`
- If `targetCount > existing.Count`:
  - Update all existing via `Table.Update()`
  - Create `(targetCount - existing.Count)` new tables with continued codes
- If `targetCount < existing.Count`:
  - Sort existing by code suffix descending
  - Delete `(existing.Count - targetCount)` tables with highest suffix numbers
  - Update remaining tables

### Placement Change (inside `SaveBatchAsync`)
- When `dto.BatchIds` is non-null and at least one existing record has a different `PlacedAt`
  than `dto.PlacedAt`: delete all `BatchIds` records, then call `CreateBatchAsync` for the new placement

---

## Frontend Types (already existing in `frontend/src/types/index.ts` — verify/update)

```typescript
// Already exists — verify these match new backend DTOs
export interface TableDto {
  id: string;
  restaurantId: string;
  maxGuests: number;
  minGuests: number | null;
  placedAt: number;           // integer enum value
  smokingArea: boolean;
  code: string;
  reservableFrom: string | null;   // "HH:mm:ss"
  reservableTo: string | null;
}

// Frontend-only type for accordion card display
export interface TableBatch {
  placement: number;          // TablePlacement integer value
  tableIds: string[];         // list of Table.Id values in this batch
  tableCount: number;
  maxGuests: number;
  minGuests: number | null;
  smokingArea: boolean;
  reservableFrom: string | null;
  reservableTo: string | null;
  isRegularTimes: boolean;   // derived: reservableFrom == null && reservableTo == null
}

// Existing save request type — update to align with backend UpdateTableBatchDto
export interface SaveTableBatchRequest {
  batchIds: string[] | null;
  tableCount: number;
  placedAt: number;
  maxGuests: number;
  minGuests: number | null;
  smokingArea: boolean;
  isRegularTimes: boolean;
  reservableFrom: string | null;   // "HH:mm:ss" or null
  reservableTo: string | null;
}
```

---

## Database Impact

**No new migration required.** The `Tables` table already exists with all required columns
(`Id`, `RestaurantId`, `MaxGuests`, `MinGuests`, `PlacedAt`, `SmokingArea`, `Code`,
`ReservableFrom`, `ReservableTo`).

**Unique index already created**: `(RestaurantId, Code)` — ensures no duplicate codes per restaurant.
