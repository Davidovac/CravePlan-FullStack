# Data Model: Owner Panel — Menus Section Dashboard

**Branch**: `012-owner-menus-dashboard`  
**Phase**: 1 — Design & Contracts

---

## New Entities

### DishImage
*New entity — `CravePlan.Domain/Entities/DishImage.cs`*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `Url` | `string` | Required — relative URL served by static files middleware |
| `FileName` | `string` | Required — original upload file name (sanitised) |
| `UploadedAt` | `DateTime` | Required — UTC timestamp set on creation |

**Constructor**:
```csharp
DishImage(string url, string fileName)
// Id = Guid.NewGuid(); UploadedAt = DateTime.UtcNow;
```

**Validation**: `Url` and `FileName` must not be null or whitespace.

**Navigation**: `IReadOnlyList<DishImageAssignment> Assignments` (for EF Core; not exposed directly in queries — accessed via the join entity).

---

### DishImageAssignment
*New join entity with payload — `CravePlan.Domain/Entities/DishImageAssignment.cs`*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK (surrogate) |
| `MenuId` | `Guid` | FK → `Menu` (cascade delete) |
| `MenuItemId` | `Guid` | FK → `MenuItem` (cascade delete) |
| `DishImageId` | `Guid` | FK → `DishImage` (cascade delete) |
| `Order` | `int` | Display order; default = count of existing records for `MenuItemId` + 1, assigned server-side |

**Unique constraint**: `{MenuId, MenuItemId, DishImageId}` — prevents duplicate assignments.

**Constructor**:
```csharp
DishImageAssignment(Guid menuId, Guid menuItemId, Guid dishImageId, int order)
```

**Rationale for surrogate PK**: Carries a payload column (`Order`), which disqualifies it from being
an EF Core implicit skip-navigation join. A surrogate `Guid` PK is the standard approach (Research
Decision 5).

---

## Modified Entities

### Menu
*Exists — `CravePlan.Domain/Entities/Menu.cs`*

**New property**:

| Field | Type | Notes |
|-------|------|-------|
| `PhotosPriority` | `bool` | Default `false`. When `true`, the Photos gallery is displayed before the ordered `MenuSection` list on the public restaurant page. |

**New navigation**:

| Field | Type | Notes |
|-------|------|-------|
| `DishImageAssignments` | `IReadOnlyList<DishImageAssignment>` | Used by the Photos gallery query; exposed via private backing field `_dishImageAssignments`. |

**New method**:
```csharp
public void SetPhotosPriority(bool value)
{
    PhotosPriority = value;
}
```

**Existing `Update(string name)` method**: unchanged.

**DB migration required**: Add `PhotosPriority BOOLEAN NOT NULL DEFAULT FALSE` column to `Menus` table.

---

### MenuSection
*Exists — `CravePlan.Domain/Entities/MenuSection.cs`*

**New property**:

| Field | Type | Notes |
|-------|------|-------|
| `PriorityNumber` | `int` | Governs section display order on the public restaurant page (lower = shown first). Assigned server-side at creation; updated atomically on drag-reorder. |

**Constructor change**: `PriorityNumber` is accepted as a required parameter.
```csharp
MenuSection(Guid menuId, string name, int priorityNumber)
```

**New method**:
```csharp
public void SetPriorityNumber(int value)
{
    if (value < 1) throw new ArgumentOutOfRangeException(nameof(value));
    PriorityNumber = value;
}
```

**DB migration required**: Add `PriorityNumber INTEGER NOT NULL DEFAULT 0` column to `MenuSections` table; backfill existing rows with sequential values (1, 2, 3 … per `MenuId` ordered by row creation order).

---

## Existing Entities Referenced (No Schema Change)

### MenuItem
*`CravePlan.Domain/Entities/MenuItem.cs` — no schema change*

Existing `Images: List<string>` (stored as `text[]`) remains untouched. The new `DishImage`/
`DishImageAssignment` flow is additive; the existing images list is not removed. For this feature
iteration the "add photo" button on item rows exclusively creates `DishImage` + `DishImageAssignment`
records; the legacy `images` array on `MenuItem` is not populated by this flow.

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `MenuSectionId` | `Guid` | FK → `MenuSection` |
| `Name` | `string` | Shown in Photos gallery tile |
| `Price` | `decimal` | Editable in item row |

---

## DTO Extensions

### MenuDto *(Application layer)*
New fields:

| Field | Type | Notes |
|-------|------|-------|
| `PhotosPriority` | `bool` | Mapped from `Menu.PhotosPriority` |

### MenuSectionDto *(Application layer)*
New fields:

| Field | Type | Notes |
|-------|------|-------|
| `PriorityNumber` | `int` | Mapped from `MenuSection.PriorityNumber` |

### New DTOs

#### `DishImageDto`
| Field | Type |
|-------|------|
| `Id` | `string` |
| `Url` | `string` |
| `FileName` | `string` |
| `UploadedAt` | `string` (ISO 8601) |

#### `DishImageAssignmentDto`
| Field | Type | Notes |
|-------|------|-------|
| `Id` | `string` | Assignment PK |
| `MenuId` | `string` | |
| `MenuItemId` | `string` | |
| `MenuItemName` | `string` | Denormalised for gallery display |
| `DishImage` | `DishImageDto` | Nested image details |
| `Order` | `int` | |

#### `UpdateMenuDto` *(PATCH body)*
| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string?` | If non-null, renames the menu |
| `PhotosPriority` | `bool?` | If non-null, sets PhotosPriority |

#### `ReorderSectionsDto`
| Field | Type | Notes |
|-------|------|-------|
| `SectionIds` | `IReadOnlyList<Guid>` | Ordered list of section IDs; backend assigns PriorityNumber 1..n in this order |

#### `UpdateMenuSectionDto` *(PATCH body)*
| Field | Type | Notes |
|-------|------|-------|
| `Name` | `string` | Required — new section name |

#### `SaveMenuItemsDto` *(PUT body — batch save all items in a section)*
| Field | Type | Notes |
|-------|------|-------|
| `Items` | `IReadOnlyList<SaveMenuItemRowDto>` | Full ordered list of item rows (upsert semantics) |

#### `SaveMenuItemRowDto`
| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid?` | Null for new items; existing ID for updates |
| `Name` | `string` | Required |
| `Price` | `decimal` | Required, ≥ 0 |

---

## Database Migrations Required

| Migration Name | Change |
|----------------|--------|
| `AddMenuPhotoPriority` | Add `PhotosPriority BOOLEAN NOT NULL DEFAULT FALSE` to `Menus` |
| `AddMenuSectionPriorityNumber` | Add `PriorityNumber INTEGER NOT NULL DEFAULT 0` to `MenuSections`; backfill with `ROW_NUMBER() OVER (PARTITION BY "MenuId" ORDER BY ctid)` |
| `AddDishImageAndAssignment` | Create `DishImages` table; create `DishImageAssignments` table with FKs and unique index |

---

## State Transitions

### Menu lifecycle from UI perspective

```
No menus
  ↓ owner clicks "+" tab, types name, 1s debounce fires
  ↓ POST /restaurants/{id}/menus  (creates Menu + "Main" MenuSection)
Named menu tab appears + horizontal section bar initialises
  ↓ owner renames tab
  ↓ PATCH /menus/{menuId}  { name: "..." }
Name updated

### Section lifecycle

Menu selected
  ↓ horizontal bar shows: [Photos] [Main] [+]
  ↓ owner clicks "+"
  ↓ types section name, 1s debounce fires
  ↓ POST /menus/{menuId}/sections  { name: "...", priorityNumber: <max+1> }
Named section tab appears + fresh "+" to its right

### Item row lifecycle

Section tab clicked
  ↓ renders item rows (name, price, "+ add photo")
  ↓ owner edits rows
  ↓ owner clicks Save
  ↓ PUT /menu-sections/{sectionId}/items  (batch upsert)
Items persisted

### Drag reorder

Owner drags section tab to new position
  ↓ optimistic UI reorder (React state)
  ↓ on drop: PUT /menus/{menuId}/sections/reorder  { sectionIds: [...ordered] }
PriorityNumbers updated server-side
```
