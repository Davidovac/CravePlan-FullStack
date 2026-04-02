# API Contracts: Admin & Owner Panel Fixes and Error Handling

**Feature Branch**: `013-panel-fixes-error-handling`

All endpoints follow existing conventions: JSON request/response bodies, Bearer token
authentication, RFC 7807 `ProblemDetails` error responses.

---

## Modified Endpoints

### PUT /api/admin/users/{id}

**Change**: Request body gains optional `phoneNumber` field. Response body gains `phoneNumber`.

**Request body** (`UpdateUserDto`):
```json
{
  "email": "user@example.com",
  "firstName": "Alice",
  "lastName": "Smith",
  "phoneNumber": "+1 555 0100"
}
```
- `phoneNumber`: optional; `null` or absent clears the field; max 20 characters if present.

**Response body** (`UserDto`):
```json
{
  "id": "abc123",
  "email": "user@example.com",
  "firstName": "Alice",
  "lastName": "Smith",
  "roles": ["Owner"],
  "isDeactivated": false,
  "phoneNumber": "+1 555 0100"
}
```

**Error responses**:
- `400` — invalid email format or firstName/lastName missing
- `404` — user not found
- `409` — email already in use by another user

---

### GET /api/admin/owners (and related owner read endpoints)

**Change**: `OwnerPlanDto` in the `activePlan` and `planHistory` fields now includes
`planName`.

**OwnerPlanDto** (new shape within `AdminOwnerDto`):
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "ownerId": "...",
  "planId": "...",
  "planName": "Professional",
  "startedAt": "2026-01-15T00:00:00Z",
  "expiresAt": null,
  "isActive": true,
  "isCancelled": false,
  "maxRestaurants": 5,
  "maxMenusPerRestaurant": 10,
  "reservationEnabled": true,
  "autoRenew": true,
  "featuresSnapshot": {},
  "featuresOverrides": {}
}
```

**Notes**:
- `planName` will be `"Unknown Plan"` if the referenced plan no longer exists.
- No new endpoint — this change affects the response shape of existing admin owner read endpoints.

---

## New Endpoints

### DELETE /api/menus/{menuId}/dish-images/{assignmentId}

**Authorization**: `OwnerOnly` — the requesting user must own the restaurant that owns the menu.

**Path parameters**:
- `menuId` (Guid) — the menu to which the image assignment belongs
- `assignmentId` (Guid) — the `DishImageAssignment.Id` to delete

**Request body**: none

**Response**:
- `204 No Content` — on success

**Error responses**:
- `404` — assignment not found or menu not found
- `403` — the menu does not belong to the requesting owner

**Side effects**:
- Removes the `DishImageAssignment` record.
- If the associated `DishImage` has no remaining assignments after deletion, the `DishImage`
  entity is also deleted and the underlying file is removed from storage.

---

### DELETE /api/menu-sections/{sectionId}

**Authorization**: `OwnerOnly` — the requesting user must own the restaurant that owns the
menu that owns the section.

**Path parameters**:
- `sectionId` (Guid) — the `MenuSection.Id` to delete

**Request body**: none

**Response**:
- `204 No Content` — on success

**Error responses**:
- `404` — section not found
- `403` — the section's parent menu does not belong to the requesting owner

**Side effects**:
- Removes the `MenuSection` record.
- DB cascade deletes all `MenuItem` records within this section.

---

## Unchanged Address Contract

The `AddressDto` shape in responses is unchanged — `formattedAddress` remains present but
is now computed on the backend rather than stored as input:

```json
{
  "streetAndNumber": "Rue de Rivoli 1",
  "city": "Paris",
  "postalCode": "75001",
  "formattedAddress": "Rue de Rivoli 1, Paris 75001"
}
```

**Update request**: `formattedAddress` in the request payload is accepted but **ignored**.
The backend computes it from the other three fields. Frontend should stop sending it.

---

## Error Contract (unchanged — existing middleware)

All error responses conform to RFC 7807 `ProblemDetails`:

```json
{
  "type": "errors.bad-request",
  "title": "Bad Request",
  "status": 400,
  "detail": "Human-readable error message",
  "instance": "/api/admin/users/abc123",
  "traceId": "00-abc-def-00"
}
```

HTTP status → `type` mapping:
| Status | Type                             |
|--------|----------------------------------|
| 400    | `errors.bad-request`             |
| 403    | `errors.forbidden`               |
| 404    | `errors.not-found`               |
| 409    | `errors.conflict`                |
| 422    | `errors.business-rule-violation` |
| 500    | `errors.internal`                |

The axios interceptor normalizes this into `{ errors: string[] }` for the frontend
using `detail` (or `title` as fallback) as the error string.
