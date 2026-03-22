# API Contracts: CravePlan — User Roles, Customer Entity & Auth Pages

**Branch**: `004-user-roles-auth` | **Date**: 2026-03-22  
**Base path**: `/api`  
**Auth mechanism**: JWT Bearer token passed via httpOnly cookie named `accessToken`

---

## Authentication Endpoints

### POST /api/auth/register

Register a new user account. Assigns the `Customer` role and creates a linked `Customer` record. On success, issues a JWT in an httpOnly cookie.

**Authorization**: Anonymous (no auth required)

**Request body** (`application/json`):
```json
{
  "email": "jane@example.com",
  "password": "SecurePass1!",
  "confirmPassword": "SecurePass1!"
}
```

| Field | Type | Required | Validation |
|---|---|---|---|
| `email` | `string` | Yes | Valid email format |
| `password` | `string` | Yes | ≥8 chars, ≥1 digit, ≥1 uppercase |
| `confirmPassword` | `string` | Yes | Must equal `password` |

**Success response** `200 OK`:
```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "jane@example.com",
  "role": "Customer"
}
```

Sets cookie: `accessToken=<jwt>; HttpOnly; Secure; SameSite=Strict; Path=/; Max-Age=<expiry>`

**Error responses**:

| Status | Condition | Body |
|---|---|---|
| `400 Bad Request` | Password mismatch | `{ "errors": ["Passwords do not match."] }` |
| `400 Bad Request` | Email already registered | `{ "errors": ["Email is already in use."] }` |
| `400 Bad Request` | Password policy failure | `{ "errors": ["Password must be at least 8 characters and contain a digit and uppercase letter."] }` |
| `422 Unprocessable Entity` | Model validation failure | Standard ASP.NET Core validation problem |

---

### POST /api/auth/login

Authenticate with existing credentials. On success, issues a JWT in an httpOnly cookie.

**Authorization**: Anonymous

**Request body** (`application/json`):
```json
{
  "email": "jane@example.com",
  "password": "SecurePass1!"
}
```

**Success response** `200 OK`:
```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "jane@example.com",
  "role": "Customer"
}
```

Sets cookie: `accessToken=<jwt>; HttpOnly; Secure; SameSite=Strict; Path=/; Max-Age=<expiry>`

**Error responses**:

| Status | Condition | Body |
|---|---|---|
| `401 Unauthorized` | Invalid email or password | `{ "errors": ["Invalid email or password."] }` |
| `422 Unprocessable Entity` | Model validation failure | Standard ASP.NET Core validation problem |

> Security note: The error message does not distinguish between "email not found" and "wrong password" to prevent user enumeration.

---

### POST /api/auth/logout

Clear the auth cookie, ending the session.

**Authorization**: Anonymous (works whether authenticated or not)

**Request body**: None

**Success response** `200 OK`:
```json
{ "message": "Logged out successfully." }
```

Clears cookie: `accessToken` (expires immediately)

---

## Customer Management Endpoints

All endpoints below require the **Administrator** role.

### GET /api/customers

Retrieve all Customer records.

**Authorization**: `Administrator` role required

**Response** `200 OK`:
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "userId": "some-aspnet-identity-guid-string",
    "createdAt": "2026-03-22T14:00:00Z"
  }
]
```

**Error responses**:

| Status | Condition |
|---|---|
| `401 Unauthorized` | No valid auth cookie present |
| `403 Forbidden` | Authenticated but not an Administrator |

---

### GET /api/customers/{id}

Retrieve a single Customer record by its ID.

**Authorization**: `Administrator` role required

**Path params**: `id` — `Guid`

**Response** `200 OK`:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "userId": "some-aspnet-identity-guid-string",
  "createdAt": "2026-03-22T14:00:00Z"
}
```

**Error responses**:

| Status | Condition |
|---|---|
| `401 Unauthorized` | No valid auth cookie |
| `403 Forbidden` | Not an Administrator |
| `404 Not Found` | Customer with given ID does not exist |

---

### POST /api/customers

Directly create a Customer record (admin tool use). Note: Customer records are also auto-created during registration. This endpoint is for admin provisioning scenarios.

**Authorization**: `Administrator` role required

**Request body** (`application/json`):
```json
{
  "userId": "existing-aspnet-identity-user-id"
}
```

**Response** `201 Created`:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "userId": "existing-aspnet-identity-user-id",
  "createdAt": "2026-03-22T14:00:00Z"
}
```

**Error responses**:

| Status | Condition |
|---|---|
| `400 Bad Request` | User with given `userId` does not exist |
| `409 Conflict` | A Customer for this `userId` already exists |
| `401 Unauthorized` | No valid auth cookie |
| `403 Forbidden` | Not an Administrator |

---

### PUT /api/customers/{id}

Update a Customer record. Fields are limited in this iteration (no updatable user fields yet); the endpoint is scaffolded for future attribute additions.

**Authorization**: `Administrator` role required

**Path params**: `id` — `Guid`

**Request body** (`application/json`):
```json
{}
```
*(No updatable fields in iteration 1; body is accepted but currently a no-op)*

**Response** `200 OK`:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "userId": "existing-aspnet-identity-user-id",
  "createdAt": "2026-03-22T14:00:00Z"
}
```

**Error responses**:

| Status | Condition |
|---|---|
| `401 Unauthorized` | No valid auth cookie |
| `403 Forbidden` | Not an Administrator |
| `404 Not Found` | Customer with given ID does not exist |

---

### DELETE /api/customers/{id}

Delete a Customer record. Does not delete the linked `ApplicationUser`.

**Authorization**: `Administrator` role required

**Path params**: `id` — `Guid`

**Response** `204 No Content`

**Error responses**:

| Status | Condition |
|---|---|
| `401 Unauthorized` | No valid auth cookie |
| `403 Forbidden` | Not an Administrator |
| `404 Not Found` | Customer with given ID does not exist |

---

## Common Conventions

- All timestamps are **ISO 8601 UTC** (`2026-03-22T14:00:00Z`)
- All identifiers use `Guid` format for domain entities; Identity user IDs are `string` (GUID format)
- Error responses use the shape `{ "errors": ["string", ...] }` for domain errors; ASP.NET Core `ValidationProblemDetails` for model binding failures
- Authentication is cookie-based; no `Authorization: Bearer` header is required from the frontend
- `Content-Type: application/json` required on all POST/PUT requests
