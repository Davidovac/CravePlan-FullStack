# Frontend Routing Contract

**Phase**: 1  
**Feature**: [plan.md](../plan.md)  
**Date**: 2026-03-20

Defines the client-side route table for CravePlan's React SPA. Implemented via
React Router v7 Data Mode (`createBrowserRouter`) in `frontend/src/router.tsx`.

## Route Table

| Route | Component | Status | Notes |
|---|---|---|---|
| `/` | `HomePage` | Active | Home page with hero + search bar |
| `/login` | `LoginPage` | Stub | Empty page — no auth logic in this iteration |

## Details

### `GET /`
- **Component**: `HomePage`
- **Layout**: No shared layout wrapper in this iteration (Header is rendered inside HomePage)
- **Loader**: None — no data fetching in this iteration
- **Error boundary**: Default React Router error boundary

### `GET /login`
- **Component**: `LoginPage`
- **Layout**: No shared layout wrapper in this iteration
- **Loader**: None
- **Content**: Blank or minimal placeholder text; no form elements

## Catch-All (404)
All unmatched routes fall through to React Router's default `ErrorBoundary`. No custom 404
page in this iteration.

## ASP.NET Core SPA fallback
`CravePlan.Api` MUST be configured to serve `index.html` for all non-API, non-static routes
so that React Router handles client-side navigation correctly on hard refresh:

```
GET /          → serve index.html (React Router renders HomePage)
GET /login     → serve index.html (React Router renders LoginPage)
GET /anything  → serve index.html (React Router renders 404/error)
GET /api/*     → ASP.NET Core API controllers (future features)
```

## Future Routes (informational — out of scope)

| Route | Anticipated Feature |
|---|---|
| `/explore` | Restaurant search & browse |
| `/restaurants/:id` | Restaurant detail page |
| `/book/:id` | Booking flow |
| `/profile` | User profile & bookings |
| `/about` | About page |
| `/contact` | Contact page |
