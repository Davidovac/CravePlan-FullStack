# API Contracts: Owner Panel

**Feature**: Owner Panel, Plan Subscription & Seed Data (`010-owner-panel-plans-tags`)  
**Base URL**: `/api`  
**Auth**: Cookie-based session (existing pattern). All Owner Panel endpoints require `[Authorize(Roles = "Owner")]`.

---

## Existing Endpoints Modified / Extended

### `GET /api/plans` ← unchanged
Continues to return all plans (admin use). No change.

### `GET /api/plans/active` ← NEW endpoint on existing controller

**Purpose**: Return all active plans sorted by price ascending, for display on the owner plan-selection screen.  
**Authorization**: None (public — plans are public information for the selection screen).

**Request**:
```
GET /api/plans/active
```

**Response** `200 OK`:
```json
[
  {
    "id": "550e8400-e29b-41d4-a716-446655440001",
    "name": "Origin",
    "description": "Getting started but need a little push? We'll give you the momentum—the wind at your back.",
    "maxRestaurants": 1,
    "maxMenusPerRestaurant": 2,
    "price": 3000.00,
    "trialDays": 7,
    "reservationEnabled": true,
    "isActive": true,
    "features": { "trialDays": 7 }
  },
  {
    "id": "550e8400-e29b-41d4-a716-446655440002",
    "name": "Rising Force",
    ...
    "price": 6000.00,
    "trialDays": 14
  },
  {
    "id": "550e8400-e29b-41d4-a716-446655440003",
    "name": "Empire Builder",
    ...
    "price": 11000.00,
    "trialDays": 30
  }
]
```

**Error responses**: None expected (empty array `[]` if no active plans).

---

## New Endpoints

### `GET /api/owner/panel`

**Purpose**: Return the owner's current panel status — whether they have an active plan, and if so, its summary. Used by the frontend gate to decide which view to show.  
**Authorization**: `Owner` role required.

**Request**:
```
GET /api/owner/panel
Authorization: (cookie session)
```

**Response** `200 OK` — no active plan:
```json
{
  "hasActivePlan": false,
  "activePlan": null
}
```

**Response** `200 OK` — active plan present:
```json
{
  "hasActivePlan": true,
  "activePlan": {
    "id": "4f2a9c10-...",
    "planId": "550e8400-...",
    "planName": "Rising Force",
    "status": "Trial",
    "trialEndsAt": "2026-04-13T14:22:00Z",
    "startedAt": "2026-03-30T14:22:00Z",
    "maxRestaurants": 3,
    "maxMenusPerRestaurant": 3
  }
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `401 Unauthorized` | No valid session cookie |
| `403 Forbidden` | Authenticated user is not in Owner role |
| `404 Not Found` | No `Owner` record exists for the authenticated user (account state error) |

---

### `POST /api/owner/panel/subscribe`

**Purpose**: Owner self-subscribes to a plan. Creates an `OwnerPlan` record with `TrialEndsAt` set based on the plan's `TrialDays`. Rejects if an active plan already exists.  
**Authorization**: `Owner` role required.

**Request**:
```
POST /api/owner/panel/subscribe
Content-Type: application/json

{
  "planId": "550e8400-e29b-41d4-a716-446655440002"
}
```

**Response** `201 Created`:
```json
{
  "id": "4f2a9c10-...",
  "planId": "550e8400-...",
  "planName": "Rising Force",
  "status": "Trial",
  "trialEndsAt": "2026-04-13T14:22:00Z",
  "startedAt": "2026-03-30T14:22:00Z",
  "maxRestaurants": 3,
  "maxMenusPerRestaurant": 3
}
```

**Error responses**:

| Status | Condition | Response body |
|--------|-----------|---------------|
| `400 Bad Request` | `planId` is empty/invalid UUID | `{ "errors": ["PlanId is required."] }` |
| `401 Unauthorized` | No valid session | |
| `403 Forbidden` | Not in Owner role | |
| `404 Not Found` | Plan with given `planId` not found or not active | `{ "errors": ["Plan not found."] }` |
| `409 Conflict` | Owner already has an active plan | `{ "errors": ["Owner already has an active subscription."] }` |

---

## Unchanged Endpoints Used by This Feature

| Endpoint | Used for |
|----------|---------|
| `GET /api/auth/me` | Already used; returns `{ userId, email, role }` — no change |
| `GET /api/owners/...` | Admin management of owners — unchanged |
| `POST /owners/{ownerId}/plans` | Admin-only assign flow — unchanged; NOT used by owner self-subscribe |

---

## Frontend Service Additions

### `planService.ts`

```typescript
// New function
export async function getActivePlans(): Promise<PlanDto[]> {
  const response = await apiClient.get<PlanDto[]>('/plans/active');
  return response.data;
}
```

### New `ownerPanelService.ts`

```typescript
export async function getOwnerPanelStatus(): Promise<OwnerPanelStatusDto> {
  const response = await apiClient.get<OwnerPanelStatusDto>('/owner/panel');
  return response.data;
}

export async function subscribeToPlan(planId: string): Promise<ActivePlanDto> {
  const response = await apiClient.post<ActivePlanDto>('/owner/panel/subscribe', { planId });
  return response.data;
}
```
