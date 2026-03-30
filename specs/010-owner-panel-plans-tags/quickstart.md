# Quickstart: Owner Panel, Plan Subscription & Seed Data

**Feature Branch**: `010-owner-panel-plans-tags`
**Created**: 2026-03-30

---

## Prerequisites

- .NET 9 SDK installed
- Node.js ≥ 18 installed
- PostgreSQL running with the CravePlan database (existing dev connection string in `appsettings.Development.json`)
- At least one user promoted to the **Owner** role (via Admin Panel → Owners, or via a direct API call)

> If you do not have an Owner account yet:  
> 1. Register a new account.  
> 2. Log in to the admin panel as Administrator.  
> 3. Navigate to Admin → Users, find the account, click **Promote to Owner**.

---

## Run Backend

```bash
cd backend
dotnet run --project src/CravePlan.Api
```

On first run after pulling this branch, EF Core will **not** auto-migrate. Apply the new migration manually:

```bash
cd backend
dotnet ef database update --project src/CravePlan.Infrastructure --startup-project src/CravePlan.Api
```

This runs the `SeedPlansTagsAndTagTypes` migration which inserts 3 Plans, 7 TagTypes, and 40 Tags. The migration is idempotent — running it twice is safe.

Backend runs at `https://localhost:7001` (or as configured in `appsettings.Development.json`).

---

## Run Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at `http://localhost:5173`.

---

## Verify New Features

### 1. Seed data present in database

After running the migration, query the database to confirm:

```sql
SELECT COUNT(*) FROM "Plans";        -- expect 3
SELECT COUNT(*) FROM "TagTypes";     -- expect 7
SELECT COUNT(*) FROM "Tags";         -- expect 40
SELECT "Name", "Price" FROM "Plans" ORDER BY "Price" ASC;
-- expect: Origin (3000), Rising Force (6000), Empire Builder (11000)
```

Or via the API:
```
GET https://localhost:7001/api/plans/active
```
Should return 3 plan objects sorted by price ascending.

---

### 2. Owner Panel header link

1. Log in as an **Owner** account.
2. Confirm the header shows the **Owner Panel** icon (between existing icons).
3. Log out and log in as an **Admin** or **Customer**.
4. Confirm the Owner Panel icon is **not** visible.

---

### 3. Plan selection screen (owner without a plan)

1. Log in as an Owner who has **no active plan** (freshly promoted user, or one whose plan was cancelled).
2. Click the **Owner Panel** icon in the header.
3. Confirm you land on the plan selection screen — not the dashboard.
4. Confirm three plan cards are visible with:
   - Plan name, description
   - MaxRestaurants and MaxMenusPerRestaurant limits
   - Price formatted as RSD (e.g., "3.000 RSD")
   - "X-day free trial" label (e.g., "7-day free trial")
   - A **Subscribe** button on each card
5. Confirm **no dashboard tabs** are visible on this screen.

---

### 4. Subscribe to a plan

1. On the plan selection screen, click **Subscribe** on any plan card (e.g., "Origin").
2. Confirm you are redirected into the **Owner Dashboard**.
3. Confirm the plan selection screen is **no longer shown**.
4. Confirm the dashboard shows a horizontal tab bar with **Manage** and **Analytics** tabs.
5. Confirm **Manage** tab is active by default.
6. Attempt to navigate back to the owner panel URL — confirm the plan selection screen does NOT appear again.

---

### 5. Double-subscribe prevention

1. While logged in as an Owner with an active plan, open the browser console.
2. Call `POST /api/owner/panel/subscribe` directly with a different `planId`.
3. Confirm the API returns `409 Conflict` with the message `"Owner already has an active subscription."`.
4. Confirm the existing subscription is unchanged (the active plan shown in the dashboard is the original one).

---

### 6. Owner Dashboard shell

1. Log in as an Owner with an active plan.
2. Navigate to the Owner Panel.
3. Confirm the horizontal tab bar shows **Manage** and **Analytics**.
4. Click **Manage** — confirm it is active and the content area shows a placeholder (empty in this iteration).
5. Click **Analytics** — confirm it becomes active and the content area shows a placeholder.
6. Confirm the dashboard style looks visually distinct from the Admin Panel (horizontal tabs, warm card style vs admin's dark sidebar).

---

### 7. Route protection

1. While logged in as an **Admin** or **Customer**, navigate directly to `/owner` in the browser.
2. Confirm you are redirected to `/login` (or an access-denied message is shown) — not shown the owner dashboard.

---

## Run Backend Tests

```bash
cd backend
dotnet test
```

All existing tests should continue to pass. New tests cover:
- `PlanService.GetAllActiveAsync` — returns only active plans, sorted by price
- `OwnerPanelService.SubscribeAsync` — happy path, conflict guard, plan-not-found
- `GET /api/plans/active` integration test — status 200, correct order
- `POST /api/owner/panel/subscribe` integration test — 201, 409 conflict, 404 plan not found
