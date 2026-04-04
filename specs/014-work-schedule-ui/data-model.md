# Data Model: Owner Panel — Work Schedule Section

**Feature Branch**: `014-work-schedule-ui`

---

## Entity Changes

### 1. WorkSchedule (Domain Entity — `CravePlan.Domain`)

**Addition**: nullable `Announcement` string property + `UpdateAnnouncement` method.

```
WorkSchedule
├── Id                  Guid                        [existing]
├── RestaurantId        Guid                        [existing]
├── Restaurant          Restaurant                  [existing — navigation]
├── Entries             IReadOnlyList<WorkScheduleEntry>  [existing]
└── Announcement        string? (max 500 chars)     [NEW]
```

**New method**:
```csharp
public void UpdateAnnouncement(string? value)
```
Simple setter — no domain business rule beyond accepting null/empty.

**DB migration required**: Yes — add nullable `varchar(500)` column `Announcement` to
the `WorkSchedules` table.

---

### 2. WorkScheduleDto (Application DTO — `CravePlan.Application`)

**Addition**: `Announcement` property to the existing read DTO.

```
WorkScheduleDto
├── Id                  Guid                            [existing]
├── RestaurantId        Guid                            [existing]
├── Entries             IReadOnlyList<WorkScheduleEntryDto>  [existing]
└── Announcement        string?                         [NEW]
```

AutoMapper rule: `WorkSchedule → WorkScheduleDto` auto-maps `Announcement` by convention
(same name, same type). No change to `RestaurantMappingProfile` required.

---

### 3. UpdateWorkScheduleDto (New Application DTO — `CravePlan.Application`)

New wrapper DTO for the batch-save endpoint.

```
UpdateWorkScheduleDto
├── Announcement        string? (max 500 chars)         [NEW]
└── Entries             IReadOnlyList<UpdateScheduleEntryRequest>  [NEW]
```

**UpdateScheduleEntryRequest** (nested DTO in the same file or its own file):
```
UpdateScheduleEntryRequest
├── EntryId             Guid        [identifies which WorkScheduleEntry to update]
├── IsDayOff            bool
├── OpenTime            TimeOnly?
└── CloseTime           TimeOnly?
```

`UpdateScheduleEntryDto` existing class is **retained unchanged** — no existing callers
are broken.

---

### 4. IWorkScheduleRepository (Domain Interface — `CravePlan.Domain/Interfaces`)

New repository interface.

```csharp
public interface IWorkScheduleRepository
{
    Task<WorkSchedule?> GetByRestaurantIdAsync(Guid restaurantId);
}
```

`WorkSchedule` does **not** need `AddAsync` or `DeleteAsync` — it is always created
by the `Restaurant` constructor and cascades on restaurant deletion.

---

### 5. IUnitOfWork (Domain Interface — updated)

Add property:
```csharp
IWorkScheduleRepository WorkSchedules { get; }
```

---

### 6. IWorkScheduleService (Application Interface — new)

```csharp
public interface IWorkScheduleService
{
    Task<WorkScheduleDto?> GetByRestaurantIdAsync(Guid restaurantId);
    Task<WorkScheduleDto?> UpdateAsync(Guid restaurantId, UpdateWorkScheduleDto dto);
}
```

---

### 7. Frontend TypeScript types (`frontend/src/types/index.ts`)

**Updated**:
```typescript
export interface WorkScheduleDto {
  id: string;
  restaurantId: string;
  announcement: string | null;   // NEW
  entries: WorkScheduleEntryDto[];
}
```

**New types**:
```typescript
export interface UpdateScheduleEntryRequest {
  entryId: string;
  isDayOff: boolean;
  openTime: string | null;    // "HH:mm:ss" to match TimeOnly JSON format
  closeTime: string | null;
}

export interface UpdateWorkScheduleDto {
  announcement: string | null;
  entries: UpdateScheduleEntryRequest[];
}
```

---

## SCSS Design Tokens (`frontend/src/styles/tokens.scss`)

Three new schedule-specific colour tokens added at the end of `tokens.scss`:

```scss
// Work Schedule chromatic column tokens
$color-schedule-open:  #00BFFF;   // cyan — active / open hours
$color-schedule-close: #FF8C00;   // warm amber — closing / evening
$color-schedule-off:   #8B00FF;   // violet — rest / day off
```

These are consumed **only** in `WorkScheduleSection.module.scss`. No other file uses them.

---

## Database Migration Summary

| Table | Column | Type | Nullable | Default |
|---|---|---|---|---|
| `WorkSchedules` | `Announcement` | `varchar(500)` | YES | NULL |

Migration name suggestion: `AddAnnouncementToWorkSchedule`
