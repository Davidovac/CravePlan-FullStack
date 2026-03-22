# Quickstart: CravePlan — User Roles, Customer Entity & Auth Pages

**Branch**: `004-user-roles-auth` | **Date**: 2026-03-22

This guide covers everything needed to get this feature running end-to-end from a fresh `git checkout`.

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| .NET SDK | 9.x | `dotnet --version` |
| Node.js | 18+ | `node --version` |
| npm | 10+ | `npm --version` |
| PostgreSQL | 15+ | Running locally or via Docker |

---

## 1. Configure Connection String & JWT Secret

Edit `backend/src/CravePlan.Api/appsettings.Development.json` (create the keys if they don't exist; do **not** commit real secrets):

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

> The `SecretKey` must be at least 256 bits (32 characters). Use a randomly generated string in any non-development environment.

---

## 2. Install NuGet Packages

From `backend/`:

```powershell
dotnet restore
```

The new packages (`Identity`, `JwtBearer`, `Npgsql`, `NSubstitute`) are declared in `Directory.Packages.props` and will be restored automatically.

---

## 3. Apply EF Core Migrations

From `backend/`:

```powershell
dotnet ef migrations add InitialIdentityAndCustomer `
  --project src/CravePlan.Infrastructure `
  --startup-project src/CravePlan.Api `
  --output-dir Data/Migrations
```

Then apply:

```powershell
dotnet ef database update `
  --project src/CravePlan.Infrastructure `
  --startup-project src/CravePlan.Api
```

This creates the `AspNetUsers`, `AspNetRoles`, and `Customers` tables in the `craveplan_dev` database.

> The `IdentitySeeder` hosted service will create the `Customer` and `Administrator` roles and the default admin user (`admin@craveplan.com` / configured password) on the **first** application startup.

---

## 4. Install Frontend Dependencies

From `frontend/`:

```powershell
npm install
```

No new npm packages are introduced by this feature.

---

## 5. Run the Application

**Option A — Run both together** (from `backend/src/CravePlan.Api/`):

```powershell
dotnet run
```

The SPA proxy starts the Vite dev server on `http://localhost:5173` automatically. The API runs on `https://localhost:7138`.

**Option B — Run separately**:

Frontend (`frontend/`):
```powershell
npm run dev
```

Backend (`backend/src/CravePlan.Api/`):
```powershell
dotnet run
```

---

## 6. Verify the Feature is Working

### Registration

1. Open `http://localhost:5173/register`
2. Enter a new email address, password (≥8 chars, digit, uppercase), and matching confirm password
3. Submit — you should be redirected to `/`
4. Verify in the database: `SELECT * FROM "Customers";` — a customer row for your new user should exist

### Login

1. Open `http://localhost:5173/login`
2. Enter the credentials you just registered with
3. Submit — you should be redirected to `/`
4. Verify the `accessToken` cookie is set (browser DevTools → Application → Cookies → httpOnly flag set)

### Admin Login

1. Open `http://localhost:5173/login`
2. Email: `admin@craveplan.com` | Password: value from `Seeding:AdminPassword` in config
3. Submit — you should be redirected to `/`

### Customer CRUD (API)

Use a tool like curl or Postman (with cookies enabled):

```bash
# List customers (requires admin cookie)
curl -X GET https://localhost:7138/api/customers \
  -b "accessToken=<your_admin_jwt>"
```

---

## 7. Run Tests

From `backend/`:

```powershell
dotnet test
```

Unit tests cover:
- `AuthService.RegisterAsync` — role assignment, customer creation
- `AuthService.LoginAsync` — credential validation
- `CustomerService` CRUD operations

Integration tests cover:
- `POST /api/auth/register` — full round trip
- `POST /api/auth/login` — full round trip
- `GET /api/customers` — authorization enforcement

---

## Common Issues

| Problem | Solution |
|---|---|
| `connection refused` on PostgreSQL | Ensure PostgreSQL is running and the connection string host/port/credentials are correct |
| `JWT SecretKey too short` | The key must be ≥32 characters (256 bits); update `appsettings.Development.json` |
| Migrations fail with "relation already exists" | The database already has Identity tables from a prior migration; run `dotnet ef database drop` in dev and re-apply |
| `IdentitySeeder` fails | Check that EF migrations have been applied before starting the app; the seeder depends on the Identity tables existing |
| CORS `credentials` error in browser | Ensure the frontend is on `localhost:5173` (the allowed origin in dev CORS policy) |
