# API Contracts: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow`  
**Date**: 2026-03-23

---

## New Endpoints

### GET /api/auth/me

Returns the currently authenticated user's identity claims. Used by the frontend `AuthContext` on app load to determine session state.

**Route**: `GET /api/auth/me`  
**Auth**: Required (`[Authorize]`)  
**Request body**: none  
**Cookies**: Reads `accessToken` (HttpOnly) via the existing JWT Bearer middleware

**Responses**:

| Status | Body | Condition |
|---|---|---|
| `200 OK` | `{ "userId": "string", "email": "string", "role": "string" }` | Valid authenticated session |
| `401 Unauthorized` | no body | No cookie or expired/invalid JWT |

**Response example (200)**:
```json
{
  "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "email": "jane@example.com",
  "role": "Customer"
}
```

**Implementation note**: Reads `UserId`, `Email`, and `Role` directly from `HttpContext.User` claims. No database call. This endpoint MUST respond under 100ms p95.

**Error cases**:
- Cookie absent → ASP.NET Core returns `401` automatically (no handler code needed)
- Cookie present but expired → `401` returned by JWT validation middleware
- Cookie present and valid → `200` with claims

---

## Existing Endpoints (unchanged contracts)

The following endpoints are unchanged in behaviour from [feature 004](../../004-user-roles-auth/contracts/api-contracts.md). They are listed here for reference because the implementation routes through the updated Unit of Work.

### POST /api/auth/register

**Behaviour**: Unchanged. Creates Identity user + Customer entity + issues JWT cookie. Now commits via `IUnitOfWork.CommitAsync()` instead of per-repository `SaveChangesAsync`.

**Response (200)**:
```json
{ "userId": "...", "email": "...", "role": "Customer" }
```

**Response (400)**:
```json
{ "errors": ["string", ...] }
```

---

### POST /api/auth/login

**Behaviour**: Unchanged. Validates credentials + issues JWT cookie.

**Response (200)**:
```json
{ "userId": "...", "email": "...", "role": "..." }
```

**Response (401)**:
```json
{ "errors": ["Invalid email or password."] }
```

---

### POST /api/auth/logout

**Behaviour**: Unchanged. Deletes `accessToken` cookie server-side.

**Response (200)**:
```json
{ "message": "Logged out successfully." }
```

---

### Customer CRUD (GET/POST/PUT/DELETE /api/customers)

**Behaviour**: Unchanged from the caller's perspective. Internal implementation now routes through `IUnitOfWork`. Write operations commit once per request.

---

## Error Response Contract

All error responses across the API conform to:

```json
{ "errors": ["Human-readable error message", ...] }
```

The frontend axios interceptor normalises any non-2xx response to this shape. The caller always receives `{ errors: string[] }` regardless of the underlying HTTP status code.
