# Quickstart: Thin Controllers, Error Middleware & Admin Panel

**Branch**: `008-thin-controllers-admin-panel` | **Date**: 2026-03-26

This quickstart describes how to verify all five user stories after implementation is complete.

---

## Prerequisites

- PostgreSQL running locally with PostGIS extension
- `dotnet ef` tool installed: `dotnet tool install --global dotnet-ef`
- Node.js ≥ 20 and npm installed
- Connection string set in `backend/src/CravePlan.Api/appsettings.Development.json`

---

## 1. Database Migration

Run from `backend/`:

```bash
dotnet ef database update \
  --project src/CravePlan.Infrastructure \
  --startup-project src/CravePlan.Api
```

This applies the `AddAdminUserFields` migration (adds `FirstName`, `LastName`, `IsDeactivated` to `AspNetUsers`).

---

## 2. Build & Run Backend

```bash
cd backend
dotnet build CravePlan.sln
dotnet run --project src/CravePlan.Api
```

Backend starts on `https://localhost:7001` (or as configured).

---

## 3. Build & Run Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend starts on `http://localhost:5173`.

---

## 4. Smoke Test: Error Middleware (US1)

Verify that a bad request returns a structured ProblemDetails body — **no controller switch logic involved**.

```bash
# Try assigning a non-existent plan to an owner (requires auth token)
curl -s -X POST https://localhost:7001/api/owners/{ownerId}/plans \
  -H "Content-Type: application/json" \
  -H "Cookie: accessToken=<your-token>" \
  -d '{"planId":"00000000-0000-0000-0000-000000000000"}' | jq .
```

**Expected response** (`404`):
```json
{
  "type": "errors.not-found",
  "title": "Not Found",
  "status": 404,
  "detail": "Plan with id '00000000-...' was not found.",
  "traceId": "..."
}
```

Verify the matching controller action contains **no switch expression** and **no if/return error logic** — just a service call and `return Ok(result)`.

---

## 5. Smoke Test: OwnerPlan Assignment — planId Only (US2)

```bash
# Login and get cookie first, then:
curl -s -X POST https://localhost:7001/api/owners/{ownerId}/plans \
  -H "Content-Type: application/json" \
  -H "Cookie: accessToken=<owner-token>" \
  -d '{"planId":"<valid-plan-guid>"}' | jq .
```

**Verify**:
1. Response `201 Created` with an `OwnerPlanDto` body.
2. `startedAt` in the response equals approximately `DateTime.UtcNow` (set by service, not client).
3. Sending additional fields like `"startedAt": "2020-01-01"` in the body has **no effect** — the value in the response reflects server-set time.

---

## 6. Smoke Test: Admin User Management (US3)

### Log in as admin

Use the seeded admin credentials from `IdentitySeeder`. Capture the cookie.

### Search users

```bash
curl -s "https://localhost:7001/api/admin/users?query=jane" \
  -H "Cookie: accessToken=<admin-token>" | jq .
```

Expected: returns users whose `FirstName`, `LastName`, or `Email` contains "jane" (case-insensitive).

### Create user (invite flow)

```bash
curl -s -X POST https://localhost:7001/api/admin/users \
  -H "Content-Type: application/json" \
  -H "Cookie: accessToken=<admin-token>" \
  -d '{"email":"newuser@test.com","firstName":"Test","lastName":"User"}' | jq .
```

Expected: `201 Created` with `UserDto`. In the backend console log, you should see the invite URL printed (stub email service in dev).

### Promote to Owner

```bash
curl -s -X POST https://localhost:7001/api/admin/users/{userId}/promote-owner \
  -H "Cookie: accessToken=<admin-token>" | jq .
```

Expected: `201 Created` with `OwnerDto`. Promoting again returns `409 Conflict`.

### Deactivate user

```bash
curl -s -X POST https://localhost:7001/api/admin/users/{userId}/deactivate \
  -H "Cookie: accessToken=<admin-token>" | jq .
```

Expected: `200 OK` with `{"isDeactivated": true}`.

Verify deactivated user cannot log in:
```bash
curl -s -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"newuser@test.com","password":"..."}' | jq .
```
Expected: `403 Forbidden` with message "Account has been deactivated."

---

## 7. Smoke Test: Admin Owner Management (US4)

### List owners

```bash
curl -s "https://localhost:7001/api/admin/owners" \
  -H "Cookie: accessToken=<admin-token>" | jq .
```

### Assign plan to owner (admin)

```bash
curl -s -X POST "https://localhost:7001/api/admin/owners/{ownerId}/plans" \
  -H "Content-Type: application/json" \
  -H "Cookie: accessToken=<admin-token>" \
  -d '{"planId":"<plan-guid>"}' | jq .
```

### Add feature override

```bash
curl -s -X POST "https://localhost:7001/api/admin/owners/{ownerId}/plans/{ownerPlanId}/feature-overrides" \
  -H "Content-Type: application/json" \
  -H "Cookie: accessToken=<admin-token>" \
  -d '{"key":"maxRestaurants","value":10}' | jq .
```

Expected: `200 OK` with updated plan. Sending an unknown key returns `422`.

### Cancel plan

```bash
curl -s -X POST "https://localhost:7001/api/admin/owners/{ownerId}/plans/{ownerPlanId}/cancel" \
  -H "Cookie: accessToken=<admin-token>" | jq .
```

---

## 8. Smoke Test: Admin Dashboard Frontend (US5)

1. Log in at `http://localhost:5173` with admin credentials.
2. Navigate to `/admin` — the dashboard shell should load with sidebar entries: **Users**, **Owners**, **Analytics**, **Feedback**, **Reports**.
3. Navigate to **Analytics** — a clearly labeled "Coming Soon" card should render with no errors.
4. In **Users**, type "test" in the search box — results should filter approximately 300–400 ms after you stop typing (no button click needed).
5. Click **Promote to Owner** on any Customer user — a success toast notification should appear within 2 seconds.
6. Click **Deactivate** on a user — confirm the dialog, then a success toast should appear and the user's row should update.

---

## 9. Run All Tests

```bash
cd backend
dotnet test CravePlan.sln
```

All tests should pass. Key test classes that verify this feature:
- `AdminUserServiceTests` — invite, promote, deactivate, search
- `AdminControllerTests` — endpoint auth, 404/409/422 responses via middleware
- `ErrorHandlingMiddlewareTests` — exception-to-HTTP status mapping
- Updated `RestaurantsControllerTests`, `OwnersControllerTests`, etc. — verify switch expressions are gone

---

## 10. Verify .gitignore Coverage

```bash
cd ../
git status --short | grep -E "bin/|obj/"
```

Expected: no `bin/` or `obj/` entries in git status (build outputs must not be tracked).
