# API Contract: Admin Endpoints

**Base URL**: `/api/admin`  
**Auth requirement**: All endpoints require `Authorization: Bearer <token>` with the `Administrator` role (`AdminOnly` policy).  
**Error format**: RFC 7807 ProblemDetails (from `ErrorHandlingMiddleware`).

---

## Users

### `GET /api/admin/users`
List all users with optional search filter.

**Query params**:
| Param | Type | Required | Description |
|---|---|---|---|
| `query` | `string` | No | Partial match on FirstName, LastName, or Email (case-insensitive contains) |
| `page` | `int` | No (default 1) | |
| `pageSize` | `int` | No (default 20) | |

**Response `200 OK`**:
```json
[
  {
    "id": "string",
    "email": "user@example.com",
    "firstName": "Jane",
    "lastName": "Doe",
    "roles": ["Customer"],
    "isDeactivated": false
  }
]
```

**Notes**: Deactivated users are included in results (admin can see and re-activate). Blank `query` returns all users.

---

### `GET /api/admin/users/{id}`
Get a single user by identity ID.

**Response `200 OK`**: `UserDto`  
**Error `404`**: User not found.

---

### `POST /api/admin/users`
Create a new user account and trigger the invite flow.

**Request body**:
```json
{
  "email": "newuser@example.com",
  "firstName": "John",
  "lastName": "Smith"
}
```

**Response `201 Created`**: `UserDto`  
**Location**: `/api/admin/users/{id}`  
**Error `409`**: Email already exists.

**Side effect**: `IEmailService.SendInviteAsync` is called with the password-reset token URL. In development, the invite URL is logged to console.

---

### `PUT /api/admin/users/{id}`
Update a user's first name, last name, and email.

**Request body**:
```json
{
  "email": "updated@example.com",
  "firstName": "Jane",
  "lastName": "Updated"
}
```

**Response `200 OK`**: `UserDto`  
**Error `404`**: User not found.  
**Error `409`**: Email already taken by another user.

---

### `POST /api/admin/users/{id}/deactivate`
Soft-delete a user (sets `IsDeactivated = true`).

**Response `200 OK`**:
```json
{ "isDeactivated": true }
```

**Error `404`**: User not found.  
**Error `422`**: User is an Owner with active restaurants or an active plan.

---

### `POST /api/admin/users/{id}/promote-owner`
Promote a user to the Owner role and create an Owner record.

**Response `201 Created`**: `OwnerDto`  
**Error `404`**: User not found.  
**Error `409`**: User is already an Owner.

---

## Owners

### `GET /api/admin/owners`
List all owners with denormalized user details and active plan.

**Response `200 OK`**:
```json
[
  {
    "id": "guid",
    "userId": "string",
    "email": "owner@example.com",
    "firstName": "Marco",
    "lastName": "Rossi",
    "activePlan": { ... } | null,
    "planHistory": [ ... ],
    "createdAt": "2026-01-15T10:00:00Z"
  }
]
```

---

### `GET /api/admin/owners/{ownerId}`
Get a single owner with full plan history.

**Response `200 OK`**: `AdminOwnerDto`  
**Error `404`**: Owner not found.

---

### `POST /api/admin/owners/{ownerId}/plans`
Assign a plan to an owner (admin-initiated).

**Request body**:
```json
{
  "planId": "guid"
}
```

**Response `201 Created`**: `OwnerPlanDto`  
**Location**: `/api/owners/{ownerId}/plans/{ownerPlanId}`  
**Error `404`**: Owner or Plan not found.  
**Error `409`**: Owner already has an active plan.

---

### `POST /api/admin/owners/{ownerId}/plans/{ownerPlanId}/cancel`
Cancel an owner's active plan.

**Response `200 OK`**:
```json
{ "isCancelled": true }
```

**Error `404`**: OwnerPlan not found.

---

### `POST /api/admin/owners/{ownerId}/plans/{ownerPlanId}/feature-overrides`
Add or update a feature override on an owner's active plan.

**Request body**:
```json
{
  "key": "maxLocations",
  "value": 10
}
```

**Response `200 OK`**: Updated `OwnerPlanDto` (includes merged effective features).  
**Error `404`**: OwnerPlan not found.  
**Error `422`**: Key not in the plan's feature key space.

---

## Error Response Shape (all endpoints)

```json
{
  "type": "errors.not-found",
  "title": "Not Found",
  "status": 404,
  "detail": "Owner with id 'abc123' was not found.",
  "traceId": "00-..."
}
```
