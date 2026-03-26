# API Contract: OwnerPlan Assignment (Updated)

**Base URL**: `/api/owners/{ownerId}/plans`  
**Auth requirement**: Owner role (own assignment) or Administrator role (admin panel).

---

## Breaking Change from Spec 007

The `CreateOwnerPlanDto` previously accepted the following fields from the client:

```json
{
  "ownerId": "guid",
  "planId": "guid",
  "startedAt": "2026-01-01T00:00:00Z",
  "expiresAt": null,
  "trialEndsAt": null,
  "autoRenew": true
}
```

**This contract is replaced.** The client now sends only:

```json
{
  "planId": "guid"
}
```

All other properties are backend-controlled:
- `OwnerId` — resolved from authenticated user's identity claim (not accepted from request body)
- `StartedAt` — `DateTime.UtcNow` (set by service)
- `ExpiresAt` — `null` (time limits deferred)
- `TrialEndsAt` — `null`
- `AutoRenew` — `true` (default)
- Plan limits, features — resolved from the `Plan` record by the service

---

## `POST /api/owners/{ownerId}/plans`
Assign a plan to the authenticated owner.

**Auth**: Owner role; the authenticated user must be the owner identified by `{ownerId}`.

**Request body**:
```json
{
  "planId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

**Response `201 Created`**: `OwnerPlanDto`  
**Location**: `/api/owners/{ownerId}/plans/{ownerPlanId}`

**Errors**:

| Status | Condition |
|---|---|
| `403` | Authenticated user is not the owner identified by `{ownerId}` |
| `404` | `planId` not found |
| `409` | Owner already has an active plan |

---

## Frontend migration

**Before** (`ownerPlanService.ts`):
```typescript
export async function assignPlan(ownerId: string, dto: CreateOwnerPlanDto) {
  const response = await apiClient.post<OwnerPlanDto>(`/owners/${ownerId}/plans`, dto);
  return response.data;
}
```

**After**:
```typescript
export async function assignPlan(ownerId: string, planId: string) {
  const response = await apiClient.post<OwnerPlanDto>(`/owners/${ownerId}/plans`, { planId });
  return response.data;
}
```

The `CreateOwnerPlanDto` TypeScript type is replaced by `AssignPlanDto { planId: string }`.
