# restaurant-booking Development Guidelines

Auto-generated from all feature plans. Last updated: 2026-04-04

## Active Technologies
- TypeScript 5 / React 19 (frontend only — no backend changes) + Sass/SCSS (already present); no new packages (003-fix-ui-layout-bugs)
- N/A — no data layer touched (003-fix-ui-layout-bugs)
- C# .NET 9.0 (backend); React 18 + TypeScript (frontend) + ASP.NET Core Identity (EF Core), Microsoft.AspNetCore.Authentication.JwtBearer, Npgsql.EntityFrameworkCore.PostgreSQL, xUnit, NSubstitute (backend); React, SCSS (frontend — no new packages) (004-user-roles-auth)
- PostgreSQL via EF Core (primary); MongoDB integration path left open per Constitution (004-user-roles-auth)
- C# .NET 9.0 (backend); React 19 + TypeScript (frontend) + ASP.NET Core Identity, EF Core, Npgsql, JwtBearer, xUnit, NSubstitute (backend); React, SCSS, axios (1 new npm package — see research.md) (frontend) (005-axios-auth-feedback-uow)
- PostgreSQL via EF Core (primary); MongoDB integration path kept open per Constitution (005-axios-auth-feedback-uow)
- C# / .NET (latest LTS) for backend; React (latest stable) for frontend + ASP.NET Core, Entity Framework Core, xUnit (backend); React, SCSS (frontend) (007-owner-restaurant-domain)
- PostgreSQL (primary); MongoDB integration path kept open (007-owner-restaurant-domain)
- C# / .NET 9 (backend); React 18 + TypeScript (frontend) + ASP.NET Core 9, Entity Framework Core 9, Npgsql 9 + NetTopologySuite, AutoMapper 13.0.1, ASP.NET Core Identity, xUnit + NSubstitute (backend); React, SCSS (frontend) (008-thin-controllers-admin-panel)
- C# / .NET 9 (backend); React 19 + TypeScript (frontend) + ASP.NET Core Identity, Entity Framework Core (backend); React, SCSS (frontend) (009-admin-panel-ux-register)
- PostgreSQL primary; `ApplicationUser` inherits `IdentityUser` which already has `PhoneNumber` — no new column migration needed for the property, only the save path through `RegisterAsync` (009-admin-panel-ux-register)
- C# 13 / .NET 9 (backend); React 19 + TypeScript (frontend) + ASP.NET Core Identity, EF Core 9, Npgsql, AutoMapper, xUnit + NSubstitute (backend); React, SCSS, React Router v7 (frontend) (010-owner-panel-plans-tags)
- PostgreSQL (primary); MongoDB integration path kept open (Constitution V) (010-owner-panel-plans-tags)
- C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend + ASP.NET Core, EF Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend) (013-panel-fixes-error-handling)
- C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend + ASP.NET Core, Entity Framework Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend) (015-owner-panel-tables)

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
- 015-owner-panel-tables: Added C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend + ASP.NET Core, Entity Framework Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)
- 014-work-schedule-ui: Added C# / .NET (latest LTS) for backend; React (latest stable) for frontend + ASP.NET Core, Entity Framework Core, xUnit (backend); React, SCSS (frontend)
- 013-panel-fixes-error-handling: Added C# / .NET 9 (LTS) backend; React 18 (TypeScript) frontend + ASP.NET Core, EF Core, AutoMapper, xUnit, NSubstitute (backend); React, SCSS, Axios (frontend)


<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->
