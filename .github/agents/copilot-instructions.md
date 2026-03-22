# restaurant-booking Development Guidelines

Auto-generated from all feature plans. Last updated: 2026-03-22

## Active Technologies
- TypeScript 5 / React 19 (frontend only — no backend changes) + Sass/SCSS (already present); no new packages (003-fix-ui-layout-bugs)
- N/A — no data layer touched (003-fix-ui-layout-bugs)
- C# .NET 9.0 (backend); React 18 + TypeScript (frontend) + ASP.NET Core Identity (EF Core), Microsoft.AspNetCore.Authentication.JwtBearer, Npgsql.EntityFrameworkCore.PostgreSQL, xUnit, NSubstitute (backend); React, SCSS (frontend — no new packages) (004-user-roles-auth)
- PostgreSQL via EF Core (primary); MongoDB integration path left open per Constitution (004-user-roles-auth)

- C# / .NET (latest LTS) — backend scaffold only; TypeScript 5 / React 19 — frontend SPA + ASP.NET Core (backend scaffold); React, React Router v7 (Data Mode), Sass/SCSS (frontend) (002-header-home-search)

## Project Structure

```text
backend/
frontend/
tests/
```

## Commands

npm test; npm run lint

## Code Style

C# / .NET (latest LTS) — backend scaffold only; TypeScript 5 / React 19 — frontend SPA: Follow standard conventions

## Recent Changes
- 004-user-roles-auth: Added C# .NET 9.0 (backend); React 18 + TypeScript (frontend) + ASP.NET Core Identity (EF Core), Microsoft.AspNetCore.Authentication.JwtBearer, Npgsql.EntityFrameworkCore.PostgreSQL, xUnit, NSubstitute (backend); React, SCSS (frontend — no new packages)
- 003-fix-ui-layout-bugs: Added TypeScript 5 / React 19 (frontend only — no backend changes) + Sass/SCSS (already present); no new packages

- 002-header-home-search: Added C# / .NET (latest LTS) — backend scaffold only; TypeScript 5 / React 19 — frontend SPA + ASP.NET Core (backend scaffold); React, React Router v7 (Data Mode), Sass/SCSS (frontend)

<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->
