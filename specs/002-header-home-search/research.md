# Research: CravePlan — Header & Home Page with Search

**Phase**: 0  
**Feature**: [plan.md](plan.md)  
**Date**: 2026-03-20

All NEEDS CLARIFICATION items from Technical Context are resolved below.

---

## R-001: React Project Scaffolding

**Decision**: Vite (`npm create vite@latest -- --template react-ts`)  
**Rationale**: CRA is officially deprecated. Vite is the canonical 2026 choice for React + TypeScript SPAs — faster HMR, smaller config surface, native ESM. Official React docs direct new projects to Vite.  
**Alternatives considered**: Next.js / Remix rejected — they assume server-side rendering ownership which conflicts with ASP.NET Core owning the server; CRA rejected — deprecated.

---

## R-002: React Router Version & Mode

**Decision**: React Router v7, **Data Mode** (`createBrowserRouter`)  
**Rationale**: v7 is stable as of March 2026. Data Mode adds loaders and actions while leaving HTTP routing fully to ASP.NET Core — exactly what a SPA backend by ASP.NET Core needs. Framework Mode is rejected because it assumes Vite/React controls all HTTP routing decisions, which conflicts with ASP.NET Core's SPA serving.  
**Alternatives considered**: Declarative Mode (BrowserRouter) rejected — no data loader support, insufficient for future booking flows; Framework Mode rejected — assumes Vite owns routing layer.

---

## R-003: SCSS Strategy in Vite

**Decision**: **Hybrid** — CSS Modules (`.module.scss`) per component + global design token partial (`_tokens.scss`) injected via `vite.config.ts` `css.preprocessorOptions.scss.additionalData`  
**Rationale**: CSS Modules provide scoped styles per component (no class name collisions). The global token partial is auto-injected into every SCSS file via Vite config, eliminating manual `@use` imports everywhere while enforcing the constitution's design token requirement. Dart Sass `@use`-based namespacing is the modern standard.  
**Alternatives considered**: Global BEM only — doesn't scale, collision-prone; inline CSS / CSS-in-JS — rejected (constitution requires SCSS).

---

## R-004: Hero Background Blur Technique

**Decision**: `filter: blur()` applied to a CSS `::before` pseudo-element containing the `background-image`; pseudo-element is `position: absolute`, `inset: 0`, `z-index: -1`  
**Rationale**: Near-universal browser support. The foreground search bar content stays sharp because the blur is isolated to the pseudo-element layer. The `z-index: -1` on the pseudo-element and `position: relative` on the hero container create the correct stacking context without overflow artifacts.  
**Alternatives considered**: `backdrop-filter: blur()` on a content overlay — rejected as support is still uneven and requires additional compositing overhead; blurring the `<img>` directly — rejected as it would also blur the content overlay.

---

## R-005: Fixed Header + Full-Viewport Hero Layout

**Decision**: Hero height = `calc(100dvh - var(--header-height))`. CSS custom property `--header-height` defined on `:root` in `global.scss` (default: `64px`). No `margin-top` on hero.  
**Rationale**: `100dvh` (dynamic viewport height) correctly accounts for mobile browser chrome (address bar) collapsing/expanding — avoids the classic `100vh` overflow problem on iOS Safari. Subtracting `--header-height` via a CSS variable means changes to header size propagate automatically without touching hero styles. `margin-top` approach rejected — causes layout jumps on scroll in some browsers.  
**Alternatives considered**: `padding-top` on `<main>` — rejected as it would push hero down rather than shrink it; `100vh` (static) — rejected due to iOS Safari address bar issue.

---

## R-006: Hamburger Menu Implementation

**Decision**: Custom React component: `useState(false)` toggle + conditional CSS class on `<nav>` + click-outside detection via `useRef` + `document.addEventListener` + `Escape` key handler in `useEffect`  
**Rationale**: No third-party UI library permitted (Constitution Principle VI). The pattern is minimal (~30 lines), fully accessible with correct ARIA attributes, and straightforward to test visually.  
**Accessibility requirements**:
- Toggle button: `aria-expanded={isOpen}`, `aria-controls="nav-drawer"`, `aria-label="Open navigation"`
- Nav drawer: `id="nav-drawer"`, `role="navigation"`
- Dismiss: outside click, Escape key, link selection  
**Alternatives considered**: Radix UI, Headless UI — rejected (unapproved third-party UI libraries per constitution).

---

## R-007: ASP.NET Core SPA Integration

**Decision**: `Microsoft.AspNetCore.SpaProxy` NuGet package  
**Rationale**: Standard Microsoft-provided middleware that proxies browser requests to the Vite dev server (port 5173) during development, enabling HMR. In production, the Vite `dist/` output is copied to `CravePlan.Api/wwwroot/` and served as static files.  
**Configuration**:
- Dev: `CravePlan.Api` proxies to `http://localhost:5173`
- Prod: Vite builds to `frontend/dist/`, copied to `backend/src/CravePlan.Api/wwwroot/`  
**Alternatives considered**: Manual reverse proxy (Nginx/IIS) — rejected as over-engineering for development; standalone SPA separate from ASP.NET — rejected as it complicates deployment for this project size.

---

## R-008: Utility Corner Controls Selection

**Decision**: 2 utility controls — **Favourites** (heart icon, `aria-label="Favourites"`) and **Theme toggle** (sun/moon icon, `aria-label="Toggle theme"`). Both are UI placeholders in this iteration.  
**Rationale**: 2 satisfies the spec's "2–3" requirement; keeps the header uncluttered. Favourites is directly relevant to a booking app; theme toggle is a universally expected utility. Both are icon-only at small viewports, retaining label text on desktop.  
**Alternatives considered**: Language selector — deferred (internationalisation is out of scope for this iteration).

---

## Resolution Summary

| ID | Unknown | Resolved As |
|---|---|---|
| R-001 | Scaffolding tool | Vite + `react-ts` template |
| R-002 | React Router mode | v7 Data Mode (`createBrowserRouter`) |
| R-003 | SCSS strategy | CSS Modules + `_tokens.scss` via `additionalData` |
| R-004 | Hero blur technique | `::before` pseudo-element with `filter: blur()` |
| R-005 | Fixed header + 100vh hero | `calc(100dvh - var(--header-height))` |
| R-006 | Hamburger menu | Custom `useState` + ARIA + click-outside |
| R-007 | ASP.NET SPA integration | `Microsoft.AspNetCore.SpaProxy` |
| R-008 | Utility controls | Favourites + Theme toggle (2 controls) |

All NEEDS CLARIFICATION items resolved. Phase 1 design may proceed.
