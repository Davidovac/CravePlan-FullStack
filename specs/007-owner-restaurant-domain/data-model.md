# Data Model: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25

---

## Entity Relationship Overview

```
ApplicationUser (Identity)
    │
    ├── Customer (1:1, existing)
    └── Owner (1:1, NEW)
            │
            ├── OwnerPlan (N:1 Plan, join entity; at most 1 active per Owner)
            └── Restaurant (1:N)
                    ├── Address (owned entity — columns on Restaurants table)
                    ├── WorkSchedule (1:1)
                    │       └── WorkScheduleEntry (1:7, one per DayOfWeek)
                    ├── Table (1:N)
                    ├── Menu (1:N)
                    │       └── MenuSection (1:N)
                    │               └── MenuItem (1:N)
                    │                       └── Allergen (owned collection — columns on MenuItems table)
                    └── RestaurantTag (join: N:N with Tag)

Plan
Tag ──── TagType (N:1)
RestaurantTag (join: Restaurant N:N Tag)
```

---

## Entities

### Owner

Mirrors the Customer pattern exactly. Linked to one `ApplicationUser` by `UserId` (string FK to ASP.NET Identity).

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `UserId` | `string` | `nvarchar` | No | Unique FK → AspNetUsers.Id; cascade delete |
| `CreatedAt` | `DateTime` | `timestamptz` | No | UTC, set at construction |

**Constraints**:
- `UserId` is unique (one Owner per user).
- Private constructor; public `Owner(string userId)` validates non-null/whitespace userId.

**Relations**:
- One-to-many → `Restaurant`
- One-to-many → `OwnerPlan`

---

### Plan

Admin-managed subscription tier definition.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `Name` | `string` | `text` | No | e.g., "Starter", "Pro" |
| `Description` | `string` | `text` | No | Marketing description |
| `MaxRestaurants` | `int` | `integer` | No | Limit per owner |
| `MaxMenusPerRestaurant` | `int` | `integer` | No | Limit per restaurant |
| `Price` | `decimal` | `numeric(18,2)` | No | In RSD |
| `ReservationEnabled` | `bool` | `bool` | No | Default: `true` |
| `TrialDays` | `int` | `integer` | No | 0 = no trial |
| `IsActive` | `bool` | `bool` | No | Whether plan can be newly assigned |
| `CreatedAt` | `DateTime` | `timestamptz` | No | UTC |
| `Features` | `Dictionary<string, JsonElement>` | `jsonb` | No | Open-ended feature flags/values |

**Constraints**:
- `MaxRestaurants ≥ 1`, `MaxMenusPerRestaurant ≥ 1`, `TrialDays ≥ 0`, `Price ≥ 0`.
- `Features` defaults to empty dictionary `{}`.

---

### OwnerPlan

Join entity linking Owner to Plan. Holds a point-in-time snapshot of plan settings.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `OwnerId` | `Guid` | `uuid` | No | FK → Owners.Id; cascade delete |
| `PlanId` | `Guid` | `uuid` | No | FK → Plans.Id; restrict delete |
| `CreatedAt` | `DateTime` | `timestamptz` | No | When subscription record was created |
| `StartedAt` | `DateTime` | `timestamptz` | No | When subscription became active |
| `ExpiresAt` | `DateTime?` | `timestamptz` | Yes | Null = no expiry (lifetime) |
| `TrialEndsAt` | `DateTime?` | `timestamptz` | Yes | Null = no trial period |
| `MaxRestaurants` | `int` | `integer` | No | Copied from Plan at subscribe time |
| `MaxMenusPerRestaurant` | `int` | `integer` | No | Copied from Plan at subscribe time |
| `ReservationEnabled` | `bool` | `bool` | No | Copied from Plan at subscribe time |
| `IsActive` | `bool` | `bool` | No | Whether this is the in-effect subscription |
| `IsCancelled` | `bool` | `bool` | No | Whether owner cancelled |
| `CancelledAt` | `DateTime?` | `timestamptz` | Yes | UTC, set on cancellation |
| `AutoRenew` | `bool` | `bool` | No | Whether to auto-renew on expiry |
| `FeaturesSnapshot` | `Dictionary<string, JsonElement>` | `jsonb` | No | Copy of Plan.Features at subscribe time (audit) |
| `FeaturesOverrides` | `Dictionary<string, JsonElement>` | `jsonb` | No | Admin/owner-specific overrides; merged on top of snapshot |

**Constraints**:
- **Partial unique index**: `(OwnerId) WHERE is_active = true` — at most one active OwnerPlan per owner (DB-enforced).
- EF Core: `.HasIndex(e => e.OwnerId).HasFilter("\"is_active\" = true").IsUnique()`

**Effective Features Resolution** (service layer, not persisted):
```csharp
var effective = new Dictionary<string, JsonElement>(ownerPlan.FeaturesSnapshot);
foreach (var kv in ownerPlan.FeaturesOverrides)
    effective[kv.Key] = kv.Value;
```

---

### Restaurant

Core content entity. Owned by one Owner.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `OwnerId` | `Guid` | `uuid` | No | FK → Owners.Id; cascade delete |
| `Name` | `string` | `text` | No | Display name |
| `PhoneNumber` | `string` | `text` | No | |
| `Description` | `string` | `text` | No | |
| `Website` | `string?` | `text` | Yes | URL |
| `Email` | `string?` | `text` | Yes | Contact email |
| `Images` | `List<string>` | `text[]` | No | Array of image URLs; default empty |
| `Thumbnail` | `string?` | `text` | Yes | URL of main image |
| `AverageRating` | `decimal` | `numeric(3,2)` | No | Default 0; computed by future feature |
| `RatingCount` | `int` | `integer` | No | Default 0; computed by future feature |
| `Coordinates` | `Point` | `geometry(Point,4326)` | Yes | NTS Point (lon=X, lat=Y); SRID 4326 |
| `IsPublished` | `bool` | `bool` | No | Default `false` |
| `IsSuspended` | `bool` | `bool` | No | Default `false` |
| `ReservationEnabled` | `bool` | `bool` | No | Default `true` |
| `CreatedAt` | `DateTime` | `timestamptz` | No | UTC |

**Address (owned entity — stored as columns on `Restaurants` table)**:

| Field | C# Type | DB Column | Nullable |
|-------|---------|-----------|----------|
| `Address.StreetAndNumber` | `string` | `address_street_and_number` | No |
| `Address.City` | `string` | `address_city` | No |
| `Address.PostalCode` | `string` | `address_postal_code` | No |
| `Address.FormattedAddress` | `string` | `address_formatted_address` | No |

EF Core config: `entity.OwnsOne(r => r.Address, a => { a.Property(...).HasColumnName(...); })`

**Navigation properties**:
- `WorkSchedule` (1:1)
- `Tables` (1:N)
- `Menus` (1:N)
- `RestaurantTags` (join → Tag)

**Validation rules**:
- Restaurant creation blocked if Owner has reached `OwnerPlan.MaxRestaurants` (FR-007c — returns 422).

---

### Address (Owned Value Object)

Stored as columns on `Restaurants` (no separate table). No PK.

| Field | C# Type | Notes |
|-------|---------|-------|
| `StreetAndNumber` | `string` | |
| `City` | `string` | |
| `PostalCode` | `string` | |
| `FormattedAddress` | `string` | Full display string |

---

### WorkSchedule

One-to-one with Restaurant. Has a collection of 7 `WorkScheduleEntry` rows.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `RestaurantId` | `Guid` | `uuid` | No | FK → Restaurants.Id; unique (1:1); cascade delete |

**Navigation**: `Entries` — `IReadOnlyList<WorkScheduleEntry>` (7 entries, one per day)

---

### WorkScheduleEntry

One per day of the week, owned by one WorkSchedule.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `WorkScheduleId` | `Guid` | `uuid` | No | FK → WorkSchedules.Id; cascade delete |
| `DayOfWeek` | `DayOfWeek` | `integer` | No | 0=Sunday … 6=Saturday (System.DayOfWeek) |
| `IsDayOff` | `bool` | `bool` | No | When true, OpenTime/CloseTime are null |
| `OpenTime` | `TimeOnly?` | `time` | Yes | Null when IsDayOff = true |
| `CloseTime` | `TimeOnly?` | `time` | Yes | Null when IsDayOff = true |

**Constraints**:
- Unique index on `(WorkScheduleId, DayOfWeek)` — one entry per day per schedule.
- `OpenTime < CloseTime` must hold when both are set (application-level validation).
- Created automatically (all 7 entries) when a Restaurant is created; IsDayOff defaults to `false`, times default to null (owner must configure).

---

### Table

Physical seating location within a Restaurant.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `RestaurantId` | `Guid` | `uuid` | No | FK → Restaurants.Id; cascade delete |
| `MaxGuests` | `int` | `integer` | No | ≥ 1 |
| `MinGuests` | `int?` | `integer` | Yes | See derivation rule |
| `PlacedAt` | `TablePlacement` | `integer` | No | Enum value |
| `SmokingArea` | `bool` | `bool` | No | Default `false` |
| `Code` | `string` | `text` | No | Auto-generated; unique per restaurant |
| `ReservableFrom` | `TimeOnly?` | `time` | Yes | Daily start restriction; null = no restriction |
| `ReservableTo` | `TimeOnly?` | `time` | Yes | Daily end restriction; null = no restriction |

**`MinGuests` derivation** (applied at service layer on create):
```
if (minGuests has value) → use provided value
else if (maxGuests ≤ 4)  → null
else                     → maxGuests - 1
```

**`Code` generation** (applied at service layer on create):
```
placementIndex = (int)PlacedAt           // e.g., 0 for Indoor
sequence       = COUNT(existing tables in restaurant WHERE PlacedAt = this.PlacedAt) + 1
Code           = $"{placementIndex}-{sequence:D2}"  // e.g., "0-01", "1-02"
```

**Unique index**: `(RestaurantId, Code)` — ensures no duplicate codes within a restaurant.

**`TablePlacement` enum**:
```csharp
public enum TablePlacement
{
    Indoor = 0,
    Bar = 1,
    Terrace = 2,
    Patio = 3,
    Rooftop = 4,
    Outdoor = 5,
    PrivateRoom = 6,
    Lounge = 7,
}
```

---

### Menu

A named menu within a Restaurant (e.g., "Dinner Menu", "Drinks Menu").

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `RestaurantId` | `Guid` | `uuid` | No | FK → Restaurants.Id; cascade delete |
| `Name` | `string` | `text` | No | |

**Navigation**: `Sections` — `IReadOnlyList<MenuSection>`

**Validation**: Creating a Menu blocked if Restaurant already has `OwnerPlan.MaxMenusPerRestaurant` menus (FR-007d — returns 422).

---

### MenuSection

A named grouping within a Menu (e.g., "Starters", "Mains").

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `MenuId` | `Guid` | `uuid` | No | FK → Menus.Id; cascade delete |
| `Name` | `string` | `text` | No | |

**Navigation**: `Items` — `IReadOnlyList<MenuItem>`

---

### MenuItem

A single dish, drink, or product within a MenuSection.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `MenuSectionId` | `Guid` | `uuid` | No | FK → MenuSections.Id; cascade delete |
| `Name` | `string` | `text` | No | |
| `Description` | `string?` | `text` | Yes | |
| `Price` | `decimal` | `numeric(18,2)` | No | In RSD; ≥ 0 |
| `IsAvailable` | `bool` | `bool` | No | Default `true` |
| `Images` | `List<string>` | `text[]` | No | Array of image URLs; default empty |
| `DietaryFlags` | `List<string>` | `text[]` | No | e.g., ["vegan", "gluten-free"]; default empty |
| `SKU` | `string?` | `text` | Yes | Stock-keeping unit; optional |

**Allergens (owned collection)**:

Stored as a JSON array column on `MenuItems` (EF Core `OwnsMany` → JSON column, or as a `jsonb` column mapping to `List<Allergen>`).

| Field | C# Type | Notes |
|-------|---------|-------|
| `Allergen.Name` | `string` | e.g., "Gluten" |
| `Allergen.Ingredient` | `string` | e.g., "Wheat flour" |

> **Implementation note**: Use `.OwnsMany(i => i.Allergens, a => { ... }).ToJson()` (EF Core 7+ owned entity JSON) so allergens are stored as a JSONB column on the MenuItems row — no separate join table needed for such a small, non-queryable collection.

---

### Tag

Reusable discovery label.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `TagTypeId` | `Guid` | `uuid` | No | FK → TagTypes.Id; restrict delete |
| `Name` | `string` | `text` | No | Display name |
| `Slug` | `string` | `text` | No | URL-friendly identifier; unique |
| `Icon` | `string?` | `text` | Yes | Emoji or icon code |
| `IsActive` | `bool` | `bool` | No | Default `true` |
| `CreatedAt` | `DateTime` | `timestamptz` | No | UTC |

**Constraints**:
- `Slug` is unique across all Tags.
- `TagTypeId` is required (FR-020: each tag belongs to exactly one TagType).
- No multi-TagType join table (resolved in clarification Q1 — Option A).

---

### TagType

Category classifier for Tags.

| Field | C# Type | DB Type | Nullable | Notes |
|-------|---------|---------|----------|-------|
| `Id` | `Guid` | `uuid` | No | PK |
| `Name` | `string` | `text` | No | Unique; e.g., "cuisine", "amenity" |

**Seeded values** (via migration / data seeder):
`amenity`, `cuisine`, `descriptor`, `dietary`, `occasion`, `priceRange`, `custom`

---

### RestaurantTag (Join Table)

Many-to-many between Restaurant and Tag.

| Field | C# Type | DB Type | Notes |
|-------|---------|---------|-------|
| `RestaurantId` | `Guid` | `uuid` | FK → Restaurants.Id; cascade delete |
| `TagId` | `Guid` | `uuid` | FK → Tags.Id; cascade delete |

**PK**: Composite `(RestaurantId, TagId)`

---

## State Transitions

### Restaurant Lifecycle
```
Created (IsPublished=false, IsSuspended=false)
    → Published (IsPublished=true)       [Owner action]
    → Suspended (IsSuspended=true)       [Admin action; takes precedence over IsPublished]
    → Unsuspended (IsSuspended=false)    [Admin action]
    → Unpublished (IsPublished=false)    [Owner action]
```

### OwnerPlan Lifecycle
```
Created (IsActive=true, IsCancelled=false)
    → Expired (IsActive=false, IsCancelled=false)  [System: ExpiresAt passed, AutoRenew=false]
    → Cancelled (IsActive=false, IsCancelled=true)  [Owner/Admin action]
    → Renewed (new OwnerPlan row created, old IsActive→false) [System: AutoRenew=true]
```

---

## Database Indexes Summary

| Table | Index | Type | Purpose |
|-------|-------|------|---------|
| `Owners` | `owner_userid_unique` | Unique | One owner per user |
| `OwnerPlans` | `ownerplan_active_per_owner` | Partial unique (`WHERE is_active = true`) | One active plan per owner |
| `Restaurants` | `restaurant_ownerid` | Non-unique | Owner's restaurants query |
| `WorkScheduleEntries` | `(WorkScheduleId, DayOfWeek)` | Unique | One entry per day per schedule |
| `Tables` | `(RestaurantId, Code)` | Unique | Duplicate code prevention |
| `Tags` | `tag_slug_unique` | Unique | Slug uniqueness |
| `TagTypes` | `tagtype_name_unique` | Unique | Name uniqueness |
| `RestaurantTags` | PK composite | Unique | De-dup association |
