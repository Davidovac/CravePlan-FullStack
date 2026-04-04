# Quickstart: Owner Panel — Work Schedule Section

**Feature Branch**: `014-work-schedule-ui`

---

## What this feature adds

Section 3 of the Manage tab (previously an empty "Reservations" placeholder) is renamed to
**Work Schedule** and filled in. It is a two-panel layout:

- **Left panel**: A 7-row schedule grid (Mon–Sun), each row having Open Time, Close Time,
  and Is Day Off fields, with a continuous chromatic gradient wash flowing across columns.
- **Right panel**: An Announcement textarea (≤500 chars, max-width 40% of section).

Backend: new `GET` and `PUT` endpoints at `/api/restaurants/{id}/schedule`, a new
`IWorkScheduleService`, and an `Announcement` column on the `WorkSchedules` table.

---

## Implementation order

### Step 1 — Backend domain: add `Announcement` to `WorkSchedule`

File: `backend/src/CravePlan.Domain/Entities/WorkSchedule.cs`

Add property and setter method:

```csharp
public string? Announcement { get; private set; }

public void UpdateAnnouncement(string? value)
{
    Announcement = value;
}
```

---

### Step 2 — Add `Announcement` to `WorkScheduleDto`

File: `backend/src/CravePlan.Application/DTOs/WorkSchedules/WorkScheduleDto.cs`

```csharp
public string? Announcement { get; init; }
```

AutoMapper maps it by convention — `RestaurantMappingProfile` needs no change.

---

### Step 3 — New DTOs: `UpdateWorkScheduleDto` + `UpdateScheduleEntryRequest`

File: `backend/src/CravePlan.Application/DTOs/WorkSchedules/UpdateWorkScheduleDto.cs` (new file)

```csharp
namespace CravePlan.Application.DTOs.WorkSchedules;

public sealed class UpdateWorkScheduleDto
{
    public string? Announcement { get; init; }
    public IReadOnlyList<UpdateScheduleEntryRequest> Entries { get; init; } = [];
}

public sealed class UpdateScheduleEntryRequest
{
    public Guid EntryId { get; init; }
    public bool IsDayOff { get; init; }
    public TimeOnly? OpenTime { get; init; }
    public TimeOnly? CloseTime { get; init; }
}
```

---

### Step 4 — Domain interface: `IWorkScheduleRepository`

File: `backend/src/CravePlan.Domain/Interfaces/IWorkScheduleRepository.cs` (new file)

```csharp
namespace CravePlan.Domain.Interfaces;

public interface IWorkScheduleRepository
{
    Task<WorkSchedule?> GetByRestaurantIdAsync(Guid restaurantId);
}
```

---

### Step 5 — Update `IUnitOfWork`

File: `backend/src/CravePlan.Domain/Interfaces/IUnitOfWork.cs`

Add:

```csharp
IWorkScheduleRepository WorkSchedules { get; }
```

---

### Step 6 — Infrastructure: `WorkScheduleRepository`

File: `backend/src/CravePlan.Infrastructure/Data/Repositories/WorkScheduleRepository.cs` (new file)

```csharp
namespace CravePlan.Infrastructure.Data.Repositories;

public sealed class WorkScheduleRepository : IWorkScheduleRepository
{
    private readonly ApplicationDbContext _context;

    public WorkScheduleRepository(ApplicationDbContext context) => _context = context;

    public async Task<WorkSchedule?> GetByRestaurantIdAsync(Guid restaurantId)
        => await _context.WorkSchedules
            .Include(ws => ws.Entries)
            .FirstOrDefaultAsync(ws => ws.RestaurantId == restaurantId);
}
```

Also update the `UnitOfWork` implementation to expose `WorkSchedules`.

---

### Step 7 — Application service: `IWorkScheduleService` + `WorkScheduleService`

File: `backend/src/CravePlan.Application/Interfaces/IWorkScheduleService.cs` (new):

```csharp
public interface IWorkScheduleService
{
    Task<WorkScheduleDto?> GetByRestaurantIdAsync(Guid restaurantId);
    Task<WorkScheduleDto?> UpdateAsync(Guid restaurantId, UpdateWorkScheduleDto dto);
}
```

File: `backend/src/CravePlan.Application/Services/WorkScheduleService.cs` (new):

`GetByRestaurantIdAsync` — fetch via `_unitOfWork.WorkSchedules`, map to DTO.

`UpdateAsync` — validate count == 7, validate each entry's time range, call
`entry.Update(...)` for each, call `schedule.UpdateAnnouncement(...)`, commit.

---

### Step 8 — Controller: add schedule endpoints to `RestaurantsController`

```csharp
[Authorize(Policy = "OwnerOnly")]
[HttpGet("{id:guid}/schedule")]
public async Task<ActionResult<WorkScheduleDto>> GetSchedule(Guid id) { ... }

[Authorize(Policy = "OwnerOnly")]
[HttpPut("{id:guid}/schedule")]
public async Task<ActionResult<WorkScheduleDto>> UpdateSchedule(Guid id, [FromBody] UpdateWorkScheduleDto dto) { ... }
```

Both actions must verify the requesting user owns the restaurant
(same `CanManageRestaurantAsync` helper already in the controller).

---

### Step 9 — EF Core migration

```bash
cd backend
dotnet ef migrations add AddAnnouncementToWorkSchedule --project src/CravePlan.Infrastructure --startup-project src/CravePlan.Api
dotnet ef database update --project src/CravePlan.Infrastructure --startup-project src/CravePlan.Api
```

EF column config needed in `ApplicationDbContext.OnModelCreating`:

```csharp
builder.Entity<WorkSchedule>(entity =>
{
    // ... existing config ...
    entity.Property(ws => ws.Announcement).HasMaxLength(500);
});
```

---

### Step 10 — SCSS tokens

File: `frontend/src/styles/tokens.scss`

Append at the end:

```scss
// Work Schedule chromatic column tokens
$color-schedule-open:  #00BFFF;
$color-schedule-close: #FF8C00;
$color-schedule-off:   #8B00FF;
```

---

### Step 11 — Frontend types

File: `frontend/src/types/index.ts`

1. Add `announcement: string | null;` to `WorkScheduleDto`.
2. Add new types:
   ```typescript
   export interface UpdateScheduleEntryRequest {
     entryId: string;
     isDayOff: boolean;
     openTime: string | null;
     closeTime: string | null;
   }
   export interface UpdateWorkScheduleDto {
     announcement: string | null;
     entries: UpdateScheduleEntryRequest[];
   }
   ```

---

### Step 12 — Update `scheduleService.ts`

File: `frontend/src/services/scheduleService.ts`

Replace the existing `updateScheduleEntry` function with a batch update:

```typescript
export async function updateSchedule(restaurantId: string, dto: UpdateWorkScheduleDto) {
  const response = await apiClient.put<WorkScheduleDto>(
    `/restaurants/${restaurantId}/schedule`,
    dto
  );
  return response.data;
}
```

Keep `getSchedule` as-is (it already calls `GET /restaurants/{id}/schedule`).

---

### Step 13 — Create `WorkScheduleSection` component

New folder: `frontend/src/pages/Owner/ManageTab/WorkScheduleSection/`

Files to create:
- `WorkScheduleSection.tsx` — main component
- `WorkScheduleSection.module.scss` — styles
- `WorkScheduleRow.tsx` (optional sub-component per row)

**Component outline** (`WorkScheduleSection.tsx`):

```tsx
type Props = { restaurantId: string | null; schedule: WorkScheduleDto | null };

export default function WorkScheduleSection({ restaurantId, schedule }: Props) {
  const [entries, setEntries] = useState<ScheduleRowState[]>([]);
  const [announcement, setAnnouncement] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  // Populate from prop on restaurantId / schedule change
  // Handle Save → call updateSchedule(restaurantId, { announcement, entries })
  // Validate: closeTime > openTime per row
}
```

The component receives the pre-loaded `schedule` from `ManageTab` (which gets the full
`RestaurantDetailDto` including `workSchedule`). No extra GET call is needed on mount — the
data is already available in the `RestaurantDetailDto.workSchedule` field.

**Column gradient SCSS** (`WorkScheduleSection.module.scss`):

```scss
@use "@/styles/tokens" as *;

.grid {
  display: grid;
  grid-template-columns: 1fr 1fr 1fr auto;
  // ...
}

.cell {
  padding: 0.5rem 0.75rem;
}

.cell-day   { background: linear-gradient(90deg, #fff 0%, rgba($color-schedule-open, 0.85) 100%); }
.cell-open  { background: linear-gradient(90deg, rgba($color-schedule-open, 0.85) 0%, $color-schedule-open 50%, rgba($color-schedule-close, 0.55) 100%); }
.cell-close { background: linear-gradient(90deg, rgba($color-schedule-close, 0.55) 0%, $color-schedule-close 50%, rgba($color-schedule-off, 0.5) 100%); }
.cell-off   { background: linear-gradient(90deg, rgba($color-schedule-off, 0.5) 0%, $color-schedule-off 48%, rgba(40, 0, 80, 0.97) 100%); }
```

---

### Step 14 — Rename Section 3 in `ManageTab.tsx`

File: `frontend/src/pages/Owner/ManageTab/ManageTab.tsx`

Replace:

```tsx
<section className={`${styles.contentSection} ${styles.placeholderSection}`}>
  <div className={styles.placeholderHeader}>
    <p className={styles.eyebrow}>Section 3</p>
    <h2>Reservations</h2>
  </div>
</section>
```

With:

```tsx
<section className={`${styles.contentSection} ${styles.workScheduleSection}`}>
  <div className={styles.sectionHeader}>
    <p className={styles.eyebrow}>Section 3</p>
    <h2>Work Schedule</h2>
  </div>
  <WorkScheduleSection
    restaurantId={activeRestaurant?.id ?? null}
    schedule={activeRestaurant?.workSchedule ?? null}
  />
</section>
```

---

### Step 15 — Backend unit tests

Files:
- `backend/tests/CravePlan.Domain.Tests/WorkScheduleTests.cs` — test `UpdateAnnouncement` sets the value
- `backend/tests/CravePlan.Application.Tests/WorkScheduleServiceTests.cs` — test `UpdateAsync` validates
  entry count, validates time ranges, commits, and returns updated DTO

---

## Key design decisions recap

| Decision | Choice |
|---|---|
| Save mechanism | Batch PUT `/schedule` (all 7 + announcement in one call) |
| `Announcement` location | On `WorkSchedule` aggregate root |
| Column gradients | Per-cell `linear-gradient` using SCSS tokens |
| Right panel max-width | `max-width: 40%` via flexbox |
| Textarea height | `height: 100%` within `align-self: stretch` container |
| Character limit enforcement | `maxLength={500}` + inline counter `{n} / 500` |
| IsDayOff dramatic right edge | Gradient ends at `rgba(40, 0, 80, 0.97)` (dark deep violet) |
