# Data Model: Owner Panel, Plan Subscription & Seed Data

**Branch**: `010-owner-panel-plans-tags`
**Phase**: 1 — Design & Contracts

---

## Existing Entities (Referenced, Not Modified)

### Plan
*Already exists in `CravePlan.Domain/Entities/Plan.cs`*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `Name` | `string` | e.g., "Origin" |
| `Description` | `string` | Marketing copy |
| `MaxRestaurants` | `int` | Limit per owner |
| `MaxMenusPerRestaurant` | `int` | Limit per restaurant |
| `Price` | `decimal` | Stored in RSD as integer-value decimal (e.g., 3000.00) |
| `ReservationEnabled` | `bool` | Always `true` for seeded plans |
| `TrialDays` | `int` | 7 / 14 / 30 per plan |
| `IsActive` | `bool` | `true` for all seeded plans |
| `CreatedAt` | `DateTime` | UTC |
| `Features` | `Dictionary<string, JsonElement>` | jsonb; seed value: `{ "trialDays": <N> }` |

**New behaviour**: `IPlanRepository.GetAllActiveAsync()` — returns Plans where `IsActive = true`, `ORDER BY Price ASC`. No entity schema changes.

**Seed data**:

| Name | MaxRestaurants | MaxMenusPerRestaurant | Price (RSD) | TrialDays | ReservationEnabled |
|------|---------------|----------------------|-------------|------------|-------------------|
| Origin | 1 | 2 | 3000 | 7 | true |
| Rising Force | 3 | 3 | 6000 | 14 | true |
| Empire Builder | 7 | 4 | 11000 | 30 | true |

---

### TagType
*Already exists in `CravePlan.Domain/Entities/TagType.cs`*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `Name` | `string` | Unique index; display name |

**Seed data** (7 records):

| Name |
|------|
| Amenity |
| Cuisine |
| Descriptor |
| Dietary |
| Occasion |
| Price Range |
| Custom |

---

### Tag
*Already exists in `CravePlan.Domain/Entities/Tag.cs`*

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `TagTypeId` | `Guid` | FK → TagType |
| `Name` | `string` | Display name |
| `Slug` | `string` | Unique index; URL-safe identifier |
| `Icon` | `string?` | Nullable; not used in seed |
| `IsActive` | `bool` | `true` for all seed tags |
| `CreatedAt` | `DateTime` | UTC |

**Seed data**: 40 tag records. See `research.md → Decision 7` for full slug mapping.

---

### OwnerPlan
*Already exists in `CravePlan.Domain/Entities/OwnerPlan.cs`* — the owner's subscription record.

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | PK |
| `OwnerId` | `Guid` | FK → Owner |
| `PlanId` | `Guid` | FK → Plan |
| `CreatedAt` | `DateTime` | UTC |
| `StartedAt` | `DateTime` | UTC; set to `UtcNow` on subscribe |
| `ExpiresAt` | `DateTime?` | null for trial-only; future billing use |
| `TrialEndsAt` | `DateTime?` | `StartedAt + Plan.TrialDays` days; set by owner self-subscribe |
| `MaxRestaurants` | `int` | Snapshot from Plan at subscribe time |
| `MaxMenusPerRestaurant` | `int` | Snapshot from Plan at subscribe time |
| `ReservationEnabled` | `bool` | Snapshot from Plan at subscribe time |
| `IsActive` | `bool` | `true` on create; set to `false` on cancel |
| `IsCancelled` | `bool` | `false` on create; `true` on cancel |
| `CancelledAt` | `DateTime?` | null on create |
| `AutoRenew` | `bool` | `false` for trial subscriptions |
| `FeaturesSnapshot` | `Dictionary<string, JsonElement>` | jsonb; copy of `Plan.Features` at subscribe time |
| `FeaturesOverrides` | `Dictionary<string, JsonElement>` | jsonb; empty on create |

**DB constraint** (already in place): Unique partial index on `(OwnerId) WHERE IsActive = true` — enforces one active plan per owner at the DB level.

**No schema changes required.** The only change is in `OwnerPanelService.SubscribeAsync` which correctly populates `TrialEndsAt = DateTime.UtcNow.AddDays(plan.TrialDays)` (the existing admin-path `OwnerPlanService.CreateAsync` was passing `null`).

---

## Computed / Derived Concept: Subscription Status

No new DB column. Status is derived in the service layer from existing fields:

| Condition | Status String | Unlocks Dashboard? |
|-----------|--------------|-------------------|
| No `OwnerPlan` with `IsActive = true` | — (no subscription) | No |
| `IsActive = true` AND `TrialEndsAt > UtcNow` | `"Trial"` | Yes |
| `IsActive = true` AND (`TrialEndsAt == null` OR `TrialEndsAt <= UtcNow`) | `"Active"` | Yes |

The `OwnerPanelStatusDto.ActivePlan.Status` field carries this string to the frontend.

---

## New DTOs

### `OwnerPanelStatusDto`

Returned by `GET /api/owner/panel`.

| Field | Type | Notes |
|-------|------|-------|
| `HasActivePlan` | `bool` | `true` if owner has an `IsActive = true` OwnerPlan |
| `ActivePlan` | `ActiveOwnerPlanSummaryDto?` | null when no active plan |

### `ActiveOwnerPlanSummaryDto`

Nested inside `OwnerPanelStatusDto`.

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | OwnerPlan ID |
| `PlanId` | `Guid` | Plan ID |
| `PlanName` | `string` | e.g., "Rising Force" |
| `Status` | `string` | `"Trial"` or `"Active"` |
| `TrialEndsAt` | `DateTime?` | null if status is Active |
| `StartedAt` | `DateTime` | UTC |
| `MaxRestaurants` | `int` | from snapshot |
| `MaxMenusPerRestaurant` | `int` | from snapshot |

### `SubscribeToPlanDto`

Input to `POST /api/owner/panel/subscribe`.

| Field | Type | Notes |
|-------|------|-------|
| `PlanId` | `Guid` | ID of the plan to subscribe to |

### `ActivePlanDto` (frontend type, new in `types/index.ts`)

| Field | Type | Notes |
|-------|------|-------|
| `id` | `string` | OwnerPlan ID (uuid as string) |
| `planId` | `string` | |
| `planName` | `string` | |
| `status` | `"Trial" \| "Active"` | |
| `trialEndsAt` | `string \| null` | ISO date string |
| `startedAt` | `string` | |
| `maxRestaurants` | `number` | |
| `maxMenusPerRestaurant` | `number` | |

### `OwnerPanelStatusDto` (frontend type, new in `types/index.ts`)

| Field | Type | Notes |
|-------|------|-------|
| `hasActivePlan` | `boolean` | |
| `activePlan` | `ActivePlanDto \| null` | |

---

## New C# Enum

### `SubscriptionStatus` (Domain layer, `CravePlan.Domain/Enums/SubscriptionStatus.cs`)

```
Trial   = 0   // within trial window
Active  = 1   // post-trial or permanent
```

Not persisted. Used in service layer for computing `ActiveOwnerPlanSummaryDto.Status`.

---

## Entity Relationship Summary (this feature)

```
Owner (1) ──────── (0..1) OwnerPlan  ── (FK) ── Plan
                                                  │
                          Plans sorted by Price ASC for
                          GetAllActive endpoint
                                                  │
TagType (1) ─────── (0..*) Tag
```

All tables already exist in the DB schema. This feature only adds:
1. Seed rows in `Plans`, `TagTypes`, `Tags`
2. New query path `GetAllActiveAsync` on `IPlanRepository`
3. New `OwnerPlanController` writes to `OwnerPlans` (existing table)

---

## State Transitions

```
Owner (no plan)  ──[Subscribe]──►  OwnerPlan { IsActive: true, TrialEndsAt: now+N }
                                      │
                         [Admin Cancel / future: trial expiry]
                                      │
                                      ▼
                              OwnerPlan { IsActive: false, IsCancelled: true }
                              → Owner sees plan selection screen again
```
