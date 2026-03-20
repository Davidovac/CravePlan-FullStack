# Implementation Plan: CravePlan — Header & Home Page with Search

**Branch**: `002-header-home-search` | **Date**: 2026-03-20 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/002-header-home-search/spec.md`

## Summary

CravePlan's initial public-facing shell: a fixed navigation header (hamburger menu on mobile)
with brand link, 2–3 nav links, a Login link, and 2–3 utility controls — plus a full-viewport
hero section featuring a single blurred food background image and a centred search bar with the
placeholder "What are you craving tonight?". This feature also establishes the React + Vite SPA
project structure, the SCSS design token foundation, and the backend .NET solution scaffold
(no backend feature code is written in this iteration).

## Technical Context

**Language/Version**: C# / .NET (latest LTS) — backend scaffold only; TypeScript 5 / React 19 — frontend SPA  
**Primary Dependencies**: ASP.NET Core (backend scaffold); React, React Router v7 (Data Mode), Sass/SCSS (frontend)  
**Storage**: N/A — this feature has no data layer  
**Testing**: No automated tests in this feature (no backend implementation; frontend tests excluded per Constitution Principle III)  
**Target Platform**: Browser SPA served by ASP.NET Core (SpaProxy in dev; `wwwroot/` static files in prod)  
**Project Type**: Full-stack web application — this feature covers the frontend SPA shell and backend solution scaffold  
**Performance Goals**: Hero background image must not block First Contentful Paint; FCP < 2s on a standard connection; CSS fallback colour renders in < 100 ms when image fails  
**Constraints**: 3 responsive breakpoints (mobile ≤ 768 px, tablet 769–1024 px, desktop > 1024 px); fixed header offset via `calc(100dvh - var(--header-height))`; no third-party UI component libraries  
**Scale/Scope**: 2 pages (Home, Login stub) + 1 shared Header component; ~6 React components total for this feature

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] **I. Stack Consistency** — React + SCSS + React Router v7 (frontend); ASP.NET Core scaffold (backend); no unapproved libraries
- [x] **II. Layered Architecture** — Backend solution scaffold establishes Domain / Application / Infrastructure / API project structure with correct inward dependency direction; no backend feature code written in this iteration (N/A for implementation gate)
- [x] **III. Backend-Only Tests** — No backend implementation in this feature → no test tasks required or created; frontend test tasks absent
- [x] **IV. Clean Code** — Components follow SRP: Header, SearchBar, HeroSection, HomePage, LoginPage; no magic values (all colours via SCSS tokens, header height via CSS custom property)
- [x] **V. DB Abstraction** — N/A: no data layer touched in this feature; repository interface pattern deferred to first backend feature
- [x] **VI. Calibrated UX & Design System** — SCSS `_tokens.scss` establishes all 6 constitution colour tokens; hero is layered and warm (blurred image + `$color-background` fallback); search bar uses `$color-surface`; no third-party UI libraries; hamburger menu is custom
- [x] **VII. Dependency Discipline** — Three new frontend packages: `react-router` v7 (routing — no alternative in React SPA), `sass` (SCSS compilation — required by constitution); both justified and version-pinned in `package.json`

**Post-design re-check**: All gates confirmed PASS after Phase 1 design. No violations.

## Project Structure

### Documentation (this feature)

```text
specs/002-header-home-search/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output (N/A — no entities this feature)
├── quickstart.md        # Phase 1 output
├── contracts/
│   ├── component-contracts.md   # Frontend component prop APIs
│   └── routing-contract.md      # Frontend route definitions
└── tasks.md             # Phase 2 output (/speckit.tasks — not created here)
```

### Source Code (repository root)

```text
backend/                                  # .NET solution root (scaffold established this feature)
├── CravePlan.sln
├── Directory.Packages.props              # Central Package Management
├── src/
│   ├── CravePlan.Domain/                 # Entities, repo interfaces — no dependencies
│   ├── CravePlan.Application/            # Use cases, DTOs — depends on Domain
│   ├── CravePlan.Infrastructure/         # EF Core, PostgreSQL — depends on Domain
│   └── CravePlan.Api/                    # Controllers, SpaProxy config — depends on Application
└── tests/
    ├── CravePlan.Domain.Tests/
    ├── CravePlan.Application.Tests/
    └── CravePlan.Api.Tests/

frontend/                                 # Vite + React 19 SPA (feature implementation here)
├── package.json
├── vite.config.ts                        # SpaProxy port + SCSS additionalData token injection
├── tsconfig.json
├── index.html
├── public/
│   └── images/
│       └── hero-food.jpg                 # Single static blurred food hero image
└── src/
    ├── main.tsx
    ├── App.tsx
    ├── router.tsx                        # createBrowserRouter (React Router v7 Data Mode)
    ├── styles/
    │   ├── _tokens.scss                  # Constitution design token variables (all 6 colours)
    │   ├── _reset.scss                   # Box-sizing, margin reset
    │   └── global.scss                   # Body, typography, CSS custom property --header-height
    ├── components/
    │   ├── Header/
    │   │   ├── Header.tsx                # Fixed header: brand, nav, hamburger, utility controls, login
    │   │   └── Header.module.scss
    │   └── SearchBar/
    │       ├── SearchBar.tsx             # Controlled input + submit trigger
    │       └── SearchBar.module.scss
    └── pages/
        ├── Home/
        │   ├── HomePage.tsx              # Hero section (HeroSection) + reserved empty Section2
        │   └── HomePage.module.scss
        └── Login/
            └── LoginPage.tsx             # Empty stub — no content
```

**Structure Decision**: Web application layout (Option 2 variant). `backend/` holds the .NET
layered architecture solution; `frontend/` holds the Vite SPA. The SpaProxy in `CravePlan.Api`
proxies to the Vite dev server in development and serves the built output from `wwwroot/` in
production. This clean separation allows frontend and backend to evolve independently.

## Complexity Tracking

> No constitution violations in this feature — section intentionally left empty.
