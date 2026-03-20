# Quickstart: CravePlan — Header & Home Page with Search

**Feature**: [plan.md](plan.md)  
**Date**: 2026-03-20

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| Node.js | 22 LTS or later | `node --version` |
| npm | 10+ (bundled with Node 22) | `npm --version` |
| .NET SDK | Latest LTS (9.0+) | `dotnet --version` |
| PostgreSQL | 16+ | Running locally on port 5432 (not required for this feature — no DB work) |

---

## 1. Clone and Navigate

```bash
git clone <repository-url> craveplan
cd craveplan
git checkout 002-header-home-search
```

---

## 2. Frontend — Install Dependencies

```bash
cd frontend
npm install
```

---

## 3. Frontend — Start Dev Server

```bash
npm run dev
```

The Vite dev server starts on **http://localhost:5173**.  
Open this URL directly to develop and preview the frontend in isolation.

---

## 4. Backend — Restore & Run (optional for this feature)

> The backend is scaffolded but contains no feature code in this iteration.
> Running it is optional — the frontend works standalone via the Vite dev server.

```bash
cd backend
dotnet restore
dotnet run --project src/CravePlan.Api
```

The ASP.NET Core API starts on **https://localhost:7001** (or http://localhost:5001).  
The SpaProxy middleware proxies browser requests to the Vite dev server on port 5173.

---

## 5. Verify the Feature

Open **http://localhost:5173** (or https://localhost:7001 if running via ASP.NET) and confirm:

- [ ] CravePlan brand name is visible in the header (top-left)
- [ ] 2–3 navigation links are present in the header nav area
- [ ] Favourites and Theme toggle utility icons are visible in the top-right corner
- [ ] A Login link is visible next to the utility controls
- [ ] The hero section fills the full viewport height with a blurred food background image
- [ ] The search bar is centred in the hero with placeholder "What are you craving tonight?"
- [ ] Typing in the search bar accepts input and clears the placeholder
- [ ] Clicking the Login link navigates to `/login` (empty page — no 404)
- [ ] Resizing to mobile width (< 768 px) shows a hamburger icon instead of nav links
- [ ] Tapping the hamburger opens a drawer/overlay with all nav links and utility controls
- [ ] The drawer closes when tapping outside it or pressing Escape
- [ ] No hardcoded hex colour values — all colours visually match the design token palette

---

## 6. SCSS Design Tokens

All colour, spacing, and font tokens are defined in `frontend/src/styles/_tokens.scss`:

| Token | Value | Usage |
|---|---|---|
| `$color-primary` | `#E4572E` | CTAs, nav accents, search trigger |
| `$color-secondary` | `#1F1F1F` | Header background, strong text |
| `$color-background` | `#F4F1EE` | Page canvas, hero fallback |
| `$color-surface` | `#FFFFFF` | Search bar, cards |
| `$color-accent` | `#6B8E23` | Badges, secondary actions |
| `$color-text` | `#2A2A2A` | Body text |

Tokens are auto-injected into every `.module.scss` file via `vite.config.ts` — no manual
`@use` import required in component SCSS files.

---

## 7. Build for Production

```bash
# From /frontend
npm run build
# Output: frontend/dist/

# Copy dist output to ASP.NET wwwroot (or configure vite.config.ts outDir)
# Then run:
cd backend
dotnet publish -c Release
```
