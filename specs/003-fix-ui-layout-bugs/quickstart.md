# Quickstart: UI Layout & Visual Fixes

**Branch**: `003-fix-ui-layout-bugs`  
**Date**: March 22, 2026

## Prerequisites

- Node.js 20+ installed
- Dependencies installed: `cd frontend && npm install`

## Running the Dev Server

```bash
cd frontend
npm run dev
```

The Vite dev server starts at `http://localhost:5173` (default). SCSS token injection is handled automatically via `vite.config.ts` — no manual import of `_tokens.scss` is needed in component files.

## Verifying Each Fix

### Fix 1 — Mobile Menu Visibility

1. Open the app in a browser and open DevTools
2. Set the viewport to ≤768px (e.g., iPhone SE or any mobile preset)
3. Click the hamburger button (top-right of header)
4. **Expected**: The navigation drawer slides into view and appears fully above the hero section and all page content
5. **Expected**: All drawer links are tappable and the drawer closes on overlay tap or Escape key

### Fix 2 — Search Bar Focus State

1. On the home page, click into the search bar
2. **Expected**: A soft orange glow ring appears that conforms to the pill shape — no rectangular corners, no gap between the glow and the bar
3. Tab away from the search bar — **Expected**: the glow ring disappears cleanly
4. Tab back to the search bar using the keyboard — **Expected**: same pill-shaped glow appears

### Fix 3 — Blurred Food Background in Search Section Only

1. Load the home page at full desktop width
2. **Expected**: The kicker badge, headline (`h1`), and description paragraph render against a clean warm off-white background (`$color-background`) — no food imagery visible behind them
3. **Expected**: The search bar area (bottom of the hero) visibly shows the warm blurred food image as its atmospheric background
4. Resize to mobile viewport — **Expected**: the visual split remains coherent

## Checking Desktop Regression

After implementing fixes, verify at ≥769px that:
- The desktop header nav and utility buttons are visible and functional
- The search bar looks identical to its pre-fix state on desktop (focus ring is the only change)
- The hero text is readable against the clean upper-hero background
