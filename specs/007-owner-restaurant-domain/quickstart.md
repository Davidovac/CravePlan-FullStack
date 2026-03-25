# Quickstart: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25

---

## Prerequisites

- .NET 9 SDK
- Node.js 20+ / npm 10+
- PostgreSQL 16+ with PostGIS extension available
- Existing `backend/` solution building cleanly on `main`

---

## 1. PostGIS Extension

The new `Restaurant.Coordinates` column requires the PostGIS extension in your PostgreSQL database. Run once against your dev database:

```sql
CREATE EXTENSION IF NOT EXISTS postgis;
```

If you use a Docker-based Postgres, use the `postgis/postgis` image instead of plain `postgres`:

```yaml
# docker-compose.yml snippet
services:
  db:
    image: postgis/postgis:16-3.4
    environment:
      POSTGRES_DB: craveplan
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
    ports:
      - "5432:5432"
```

---

## 2. New NuGet Packages

Two new packages are added to the solution:

| Package | Project | Purpose |
|---------|---------|---------|
| `AutoMapper` `13.0.1` | `CravePlan.Application` | Entity ↔ DTO mapping profiles |
| `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` `9.0.3` | `CravePlan.Infrastructure` | PostGIS `Point` type for coordinates |

Both versions are added to `backend/Directory.Packages.props`.

Restore packages:

```powershell
cd backend
dotnet restore
```

---

## 3. Apply Migrations

A new EF Core migration is generated for all new entities. Apply it:

```powershell
cd backend

# Generate migration (do this once after implementing entities and DbContext changes)
dotnet ef migrations add AddOwnerRestaurantDomain `
  --project src/CravePlan.Infrastructure `
  --startup-project src/CravePlan.Api

# Apply to dev database
dotnet ef database update `
  --project src/CravePlan.Infrastructure `
  --startup-project src/CravePlan.Api
```

> **Note**: The migration will include a `migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS postgis;")` call in `Up()` to ensure PostGIS is enabled even in fresh CI databases.

---

## 4. Seed Data

TagType records must be seeded before Tags can be created. A data seeder (or migration seed) inserts the default TagTypes on startup if they do not exist:

```
amenity, cuisine, descriptor, dietary, occasion, priceRange, custom
```

The seeder is triggered at startup in `Program.cs` (development + production).

---

## 5. Build & Run Backend

```powershell
cd backend
dotnet build
dotnet run --project src/CravePlan.Api
```

AutoMapper validates all profiles at startup. If any `CreateMap` is missing, the app will throw and log the missing mapping configuration — fix it before proceeding.

---

## 6. Frontend Changes

### Install / verify Axios is present

Axios was installed in feature 005. No new npm package is required.

```powershell
cd frontend
npm install   # ensures lockfile is consistent
```

### Environment variable

Ensure `frontend/.env.development` (or `.env.local`) contains:

```env
VITE_API_BASE_URL=/api
```

If targeting a different host during development, set the full URL here.

### Run frontend dev server

```powershell
cd frontend
npm run dev
```

---

## 7. Verify axiosConfig Migration

After implementing `axiosConfig.ts`:

1. Open `frontend/src/services/authService.ts` — the local `apiClient` definition should be **removed** and replaced with an import from `./axiosConfig`.
2. Make a login request → inspect the browser Network tab → observe the `accessToken` HttpOnly cookie is sent automatically (no `Authorization` header needed).
3. Manually clear the cookie or let it expire → make any API call → observe that the 401 interceptor fires, clears the auth state, and redirects to `/login`.

---

## 8. Verify AutoMapper Profiles

Start the backend in development mode and check the startup log. You should **not** see:

```
AutoMapper.AutoMapperConfigurationException
```

If you do, a mapping profile is incomplete. The exception message will identify the missing `CreateMap<Source, Destination>()` pair.

---

## 9. Smoke Test Sequence

After all migrations and seeds are applied, run through this sequence manually or via integration tests:

1. **Register as owner** (new registration flow TBD — for now, use the admin endpoint to create an Owner record for an existing user).
2. **Assign a plan**: `POST /api/owners/{ownerId}/plans` with a valid `planId`.
3. **Create a restaurant**: `POST /api/owners/{ownerId}/restaurants` — should succeed and return `isPublished: false`.
4. **Add tables**: `POST /api/restaurants/{id}/tables` with a few different `placedAt` values — verify codes are generated as `0-01`, `1-01`, etc.
5. **Add a menu** and a section with items including allergens.
6. **Configure schedule**: `PUT /api/restaurants/{id}/schedule/entries/{entryId}` for Monday – Friday with times; mark Saturday/Sunday as day-off.
7. **Associate tags**: `POST /api/restaurants/{id}/tags` with a `tagId`.
8. **Publish restaurant**: `POST /api/restaurants/{id}/publish`.
9. **Verify public listing**: `GET /api/restaurants` — restaurant appears in list; `GET /api/restaurants/{id}` — full detail with address and tags.
10. **Hit plan limit**: attempt to create more restaurants than `maxRestaurants` → expect 422.

---

## 10. Running Tests

```powershell
cd backend
dotnet test
```

New test projects / test classes covering:
- `OwnerServiceTests` — unit tests (Create, GetById, Delete, duplicate user check)
- `PlanServiceTests` — unit tests (admin CRUD, 422 on plan limit)
- `OwnerPlanServiceTests` — unit tests (activate plan, active uniqueness check, feature merge)
- `RestaurantServiceTests` — unit tests (Create with plan limit check, publish/suspend state)
- `TableServiceTests` — unit tests (code generation, minGuests derivation)
- `OwnersControllerTests` (integration) — endpoint-level tests behind `AdminOnly` policy
- `RestaurantsControllerTests` (integration) — endpoint-level tests for public + owner-auth paths
