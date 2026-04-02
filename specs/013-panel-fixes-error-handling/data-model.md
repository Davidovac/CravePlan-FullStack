# Data Model: Admin & Owner Panel Fixes and Error Handling

**Feature Branch**: `013-panel-fixes-error-handling`

---

## Entity Changes

### 1. ApplicationUser (Infrastructure — Identity)

No domain entity changes. `PhoneNumber` is inherited from `IdentityUser`.

**Interface change** (`IUserService`):
```
UpdateAsync(string userId, string email, string firstName, string lastName, string? phoneNumber = null)
```
`phoneNumber` is optional/nullable — allows clearing the value.

**No DB migration required.** The `AspNetUsers.PhoneNumber` column already exists.

---

### 2. OwnerPlan (Domain Entity)

**Addition**: Read-only navigation property for the related Plan.

```
OwnerPlan
├── Id                         Guid          [existing]
├── OwnerId                    Guid          [existing]
├── PlanId                     Guid          [existing]
├── Plan                       Plan?         [NEW — navigation property, EF Core only]
├── StartedAt                  DateTime      [existing]
├── ExpiresAt                  DateTime?     [existing]
├── TrialEndsAt                DateTime?     [existing]
├── MaxRestaurants             int           [existing]
├── MaxMenusPerRestaurant      int           [existing]
├── ReservationEnabled         bool          [existing]
├── IsActive                   bool          [existing]
├── IsCancelled                bool          [existing]
├── CancelledAt                DateTime?     [existing]
├── AutoRenew                  bool          [existing]
├── FeaturesSnapshot           Dictionary    [existing]
└── FeaturesOverrides          Dictionary    [existing]
```

**No DB migration required.** Navigation properties do not add columns.

---

### 3. Address (Domain Value Object / Owned Entity)

`FormattedAddress` changes from a stored field to a computed property.

```
Address
├── StreetAndNumber   string    [existing — required, stored]
├── City              string    [existing — required, stored]
├── PostalCode        string    [existing — required, stored]
└── FormattedAddress  string    [CHANGED — computed, not stored separately]
```

**Computed formula** (handles empty parts gracefully):
```
cityPostal = Trim("{City} {PostalCode}")
FormattedAddress = Join(", ", [StreetAndNumber, cityPostal].Where(not empty))
```

Examples:
| StreetAndNumber        | City    | PostalCode | Result                        |
|------------------------|---------|------------|-------------------------------|
| "Main St 1"            | "Paris" | "75001"    | "Main St 1, Paris 75001"      |
| "Main St 1"            | "Paris" | ""         | "Main St 1, Paris"            |
| ""                     | "Paris" | "75001"    | "Paris 75001"                 |
| ""                     | ""      | ""         | "" (empty string)             |

**Constructor change**: Remove the `formattedAddress` parameter. Constructor:
```
Address(string streetAndNumber, string city, string postalCode)
```

**DB note**: The `FormattedAddress` column in the owned entity table will continue to be
populated by EF Core from the computed property value on each save. No migration is required.
(The DB column can be removed in a future maintenance migration if desired.)

---

### 4. DishImageAssignment (Domain Entity)

No structural changes. Deletion of `DishImageAssignment` records is the new operation.

```
DishImageAssignment
├── Id              Guid          [existing]
├── MenuId          Guid          [existing]
├── Menu            Menu          [existing — navigation]
├── MenuItemId      Guid          [existing]
├── MenuItem        MenuItem      [existing — navigation]
├── DishImageId     Guid          [existing]
├── DishImage       DishImage     [existing — navigation]
└── Order           int           [existing]
```

**Deletion logic**:
1. Verify the Menu referenced by `MenuId` is owned by the requesting user.
2. Remove the `DishImageAssignment` record.
3. Check if the `DishImage` (by `DishImageId`) has remaining assignments.
4. If no remaining assignments → delete `DishImage` entity and the stored file.

---

### 5. MenuSection (Domain Entity)

No structural changes. Deletion of `MenuSection` records is the new operation.

```
MenuSection
├── Id               Guid                  [existing]
├── MenuId           Guid                  [existing]
├── Menu             Menu                  [existing — navigation]
├── Name             string                [existing]
├── PriorityNumber   int                   [existing]
└── Items            IReadOnlyList<MenuItem>  [existing]
```

**Deletion logic**:
1. Verify the section's parent `Menu` is owned by the requesting user.
2. Remove the `MenuSection` record.
3. DB cascade deletes associated `MenuItem` records (cascade must be configured in EF Core).

---

## DTO Changes

### UpdateUserDto (Application — Admin)

```
UpdateUserDto
├── Email        string    [existing, required, email format]
├── FirstName    string    [existing, required]
├── LastName     string    [existing, required]
└── PhoneNumber  string?   [NEW — optional, nullable]
```

---

### UserDto (Application — Admin)

```
UserDto
├── Id            string               [existing]
├── Email         string               [existing]
├── FirstName     string               [existing]
├── LastName      string               [existing]
├── Roles         IReadOnlyList<string> [existing]
├── IsDeactivated bool                 [existing]
└── PhoneNumber   string?              [NEW]
```

---

### OwnerPlanDto (Application — OwnerPlans)

```
OwnerPlanDto
├── Id                         Guid          [existing]
├── OwnerId                    Guid          [existing]
├── PlanId                     Guid          [existing]
├── PlanName                   string        [NEW — mapped from Plan.Name or "Unknown Plan"]
├── CreatedAt                  DateTime      [existing]
├── StartedAt                  DateTime      [existing]
├── ExpiresAt                  DateTime?     [existing]
├── TrialEndsAt                DateTime?     [existing]
├── MaxRestaurants             int           [existing]
├── MaxMenusPerRestaurant      int           [existing]
├── ReservationEnabled         bool          [existing]
├── IsActive                   bool          [existing]
├── IsCancelled                bool          [existing]
├── CancelledAt                DateTime?     [existing]
├── AutoRenew                  bool          [existing]
├── FeaturesSnapshot           Dictionary    [existing]
└── FeaturesOverrides          Dictionary    [existing]
```

---

### AddressDto (Application — Restaurants)

No field additions or removals. `FormattedAddress` remains in the response DTO, now sourced
from the computed property. The DTO is used for both request (sent to update endpoint) and
response (returned from get endpoints); `FormattedAddress` in update requests is **ignored
by the backend** (not mapped from request to domain) since it is computed.

---

## State Transitions

### DeleteDishImageAssignment

```
State: DishImageAssignment exists + DishImage has N assignments
Action: DELETE /menus/{menuId}/dish-images/{assignmentId}
Result A (N > 1): DishImageAssignment deleted; DishImage retained
Result B (N = 1): DishImageAssignment deleted; DishImage deleted; file deleted from storage
```

### DeleteMenuSection

```
State: MenuSection exists with 0..N MenuItems
Action: DELETE /menu-sections/{sectionId}
Result: MenuSection deleted; all child MenuItems cascade-deleted
```

---

## Validation Rules

| Field         | Entity / DTO       | Rule                                                   |
|---------------|--------------------|--------------------------------------------------------|
| PhoneNumber   | UpdateUserDto      | Optional. If provided, must not exceed 20 characters. |
| StreetAndNumber | Address          | Required (non-empty) — validation retained.            |
| City          | Address            | Required (non-empty) — validation retained.            |
| PostalCode    | Address            | Required (non-empty) — validation retained.            |
| FormattedAddress | Address         | Removed from constructor — now computed, no validation |
