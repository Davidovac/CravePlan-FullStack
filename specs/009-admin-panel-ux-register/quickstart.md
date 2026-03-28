# Quickstart: Admin Panel UX Improvements and Registration Fields

**Feature Branch**: 009-admin-panel-ux-register
**Created**: 2026-03-27

## Prerequisites

- .NET 9 SDK installed
- Node.js >= 18 installed
- PostgreSQL running with the CravePlan database (use existing dev connection string)
- No new DB migration required (PhoneNumber column already exists in AspNetUsers)

## Run Backend

  cd backend
  dotnet run --project src/CravePlan.Api

Backend runs at https://localhost:7001 (or as configured in appsettings.Development.json).

## Run Frontend

  cd frontend
  npm install
  npm run dev

Frontend runs at http://localhost:5173.

## Verify New Features

### 1. Toggle buttons (Activate/Deactivate and Promote/Demote)

1. Log in as admin.
2. Navigate to Admin Panel > Users tab.
3. Find an active user. Verify the Deactivate button has a red background.
4. Click Deactivate. Verify the button becomes Activate (green background) and Status shows Deactivated.
5. Click Activate. Verify the button returns to Deactivate (red) and Status shows Active.
6. Click Promote on any user. Verify the button becomes Demote.
7. Click Demote. Verify the button returns to Promote.

### 2. Disabled Cancel Plan button

1. Navigate to Admin Panel > Owners tab.
2. Select an owner with no active plan.
3. Verify Cancel Plan button appears gray and cursor shows not-allowed.
4. Verify clicking has no effect.

### 3. Hover effects

1. Hover over any action button. Verify a visible lift/opacity transition plays.
2. Hover over a table row. Verify a background highlight appears.

### 4. Table truncation and alignment

1. On the Users table, ensure at least one email is long enough to potentially overflow.
2. Verify all row heights are equal.
3. Verify long cell text shows ellipsis (...).
4. Hover over a truncated cell. Verify the full text appears in a tooltip.
5. Verify all cells from Email to Status are vertically centered.

### 5. Admin panel header icon

1. While logged in as admin, verify a third header icon (Admin Panel link) is visible.
2. Click it. Verify navigation to the admin panel.
3. Log out and log in as a non-admin user. Verify the icon is absent.

### 6. Registration with name and phone

1. Navigate to /register.
2. Verify First Name, Last Name (marked required), and Phone Number (optional) fields are present.
3. Submit without entering First Name. Verify a validation error blocks submission.
4. Fill all required fields and submit. Verify registration succeeds.
5. Log in as admin, find the new user, verify FirstName and LastName are stored correctly.

## Run Backend Tests

  cd backend
  dotnet test

All existing tests should pass. New tests cover ActivateAsync, DemoteToUserAsync, and RegisterAsync with name fields.
