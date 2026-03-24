# Quickstart: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Branch**: `005-axios-auth-feedback-uow` | **Date**: 2026-03-23

This guide covers everything needed to get this feature running end-to-end from a fresh `git checkout` of `005-axios-auth-feedback-uow`.

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| .NET SDK | 9.x | `dotnet --version` |
| Node.js | 20+ | `node --version` |
| npm | 10+ | `npm --version` |
| PostgreSQL | 15+ | Running locally or via Docker |

No new prerequisites beyond feature 004. The database schema is unchanged — no new migrations.

---

## 1. Verify Backend Configuration

No new configuration keys are required for this feature. Confirm `appsettings.Development.json` in `backend/src/CravePlan.Api/` contains the settings from feature 004:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=craveplan_dev;Username=postgres;Password=yourpassword"
  },
  "Jwt": {
    "SecretKey": "change-me-at-least-32-characters-long!!",
    "Issuer": "craveplan",
    "Audience": "craveplan-spa",
    "ExpirationMinutes": 1440
  },
  "Seeding": {
    "AdminPassword": "Admin@CravePlan1!"
  }
}
```

---

## 2. Restore Backend Packages

From `backend/`:

```powershell
dotnet restore
```

No new NuGet packages are added in this feature.

---

## 3. Database Migration

**No new EF Core migrations** are required. The `Customer` entity model is unchanged. If running the database for the first time, apply existing migrations:

```powershell
cd backend
dotnet ef database update --project src/CravePlan.Infrastructure --startup-project src/CravePlan.Api
```

---

## 4. Start the Backend

From `backend/`:

```powershell
dotnet run --project src/CravePlan.Api
```

The API will be available at `https://localhost:7xxx` or `http://localhost:5xxx` (check console output). Verify it is healthy:

```powershell
curl http://localhost:<port>/health
# → {"status":"ok"}
```

---

## 5. Install Frontend Dependencies

From `frontend/`:

```powershell
npm install
```

This will install `axios` (newly added to `dependencies`) along with all existing packages.

---

## 6. Start the Frontend Dev Server

From `frontend/`:

```powershell
npm run dev
```

The SPA will be served at `http://localhost:5173`. Requests to `/api/**` proxy to the backend via the Vite proxy configuration.

---

## 7. Verify the Feature End-to-End

### Header auth-check on load

1. Open `http://localhost:5173` — header should show **Login** (not logged in).
2. Register a new account at `/register`.
3. Return to `/` — header should now show **Logout** (auto-detected via `/api/auth/me`).
4. Click **Logout** — header reverts to **Login** and a success toast appears briefly.

### Toast notifications

| Action | Expected toast |
|---|---|
| Successful registration | Green success: "Account created! You can now sign in." |
| Successful login | Green success: "Welcome back — you are now signed in." |
| Successful logout | Green success: "You have been signed out." |
| Invalid login credentials | Red error: e.g., "Invalid email or password." |
| Register with mismatched passwords | Red error: "Passwords do not match." |

Toasts auto-dismiss after 5 seconds. No `alert()` dialogs appear anywhere in these flows.

### New `/api/auth/me` endpoint

With a valid session cookie:
```powershell
# After login in the browser, copy the accessToken cookie value from DevTools → Application → Cookies
curl -H "Cookie: accessToken=<your_token>" http://localhost:<port>/api/auth/me
# → {"userId":"...","email":"...","role":"Customer"}
```

Without a session (or with an expired token):
```powershell
curl http://localhost:<port>/api/auth/me
# → 401 Unauthorized
```

---

## 8. Run Backend Tests

From `backend/`:

```powershell
dotnet test
```

All tests should pass. Updated test files:
- `CravePlan.Application.Tests/AuthServiceTests.cs` — mocks `IUnitOfWork`
- `CravePlan.Application.Tests/CustomerServiceTests.cs` — mocks `IUnitOfWork`
- `CravePlan.Api.Tests/AuthControllerTests.cs` — adds `/api/auth/me` scenarios

Expected output: all tests green, no warnings.

---

## Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Header flashes "Login" then "Logout" | `isLoading` state not used | Ensure Header reads `isLoading` from `AuthContext` and renders nothing / skeleton during load |
| Toast does not appear after login | `ToastProvider` not wrapping `RouterProvider` | Check `App.tsx` — `ToastProvider` must be an ancestor of all pages |
| `GET /api/auth/me` returns 404 | Backend not rebuilt | `dotnet build` and restart |
| `GET /api/auth/me` returns 401 unexpectedly | Cookie not sent from frontend | Ensure axios `withCredentials: true` is set on the instance; check CORS `AllowCredentials()` |
| `axios` not found error | `npm install` not run after pull | Run `npm install` in `frontend/` |
| Tests failing with `IUnitOfWork` not resolved | DI registration not updated | Confirm `Program.cs` registers `AddScoped<IUnitOfWork, UnitOfWork>()` and removes the old `ICustomerRepository` registration |
