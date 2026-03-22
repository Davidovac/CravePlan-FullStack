# Research: UI Layout & Visual Fixes

**Branch**: `003-fix-ui-layout-bugs`  
**Date**: March 22, 2026  
**Status**: Complete — all unknowns resolved

---

## Bug 1 — Mobile Menu Hidden Behind Page Content

### Decision
Set explicit `z-index` values on `.mobileOverlay` and `.navDrawer` in `Header.module.scss`.

### Root Cause
`position: fixed` elements that have no explicit `z-index` participate in the root stacking context with `z-index: auto`. In the root stacking context, `auto`-z-index elements are painted in **DOM order** — later elements paint on top. In the current DOM, the `<Header>` component renders its fragment output (header → overlay → drawer) *before* the `<main>` element in `HomePage.tsx`. The `heroSection` inside `<main>` has `position: relative`, which also participates in the root stacking context as a positioned element with `z-index: auto`. Since `<main>` comes after `<Header>` in the DOM, the hero section paints on top of the overlay and drawer — hiding them.

### Fix
Add explicit z-index values in `Header.module.scss`:
- `.mobileOverlay`: `z-index: 90` — above all page content, below the fixed header bar
- `.navDrawer`: `z-index: 95` — above the overlay, below the fixed header bar (which is `z-index: 100`)

The drawer starts visually at `top: calc(var(--header-height) + 0.4rem)`, so it is naturally positioned below the header bar regardless of z-index comparison — the z-index values only need to beat the page content.

### Alternatives Considered
- **Rendering the drawer as a portal (React Portal)**: Appends to `document.body`, bypassing stacking context issues. However, this is an over-engineered solution for a simple z-index gap — it introduces complexity without benefit.
- **Adding `z-index: -1` to `main`**: Would demote page content below everything, causing other layout issues with sticky/fixed future elements.
- **Raising header z-index to 1000**: Doesn't fix the drawer — only raises the bar, not the drawer sibling elements.

---

## Bug 2 — Search Bar Focus State Looks Unnatural

### Decision
Replace `outline` + `outline-offset` on `.wrapper:focus-within` with a `box-shadow` ring in `SearchBar.module.scss`.

### Root Cause
Modern browsers (Chrome 94+, Firefox 88+) do render `outline` following `border-radius`. However, `outline-offset: 4px` creates a physical gap between the pill and the focus ring. On a `border-radius: 999px` pill, that gap means the ring appears slightly detached from the shape and can look oval rather than conforming cleanly to the input capsule. In addition, `outline` is painted as a UA-styled accessibility ring which sits outside the element's visual box — it does not blend with `box-shadow` layering or the backdrop blur of the component.

### Fix
Replace focus styles in `SearchBar.module.scss`:
```scss
/* BEFORE */
.wrapper:focus-within {
  outline: 2px solid rgba(228, 87, 46, 0.35);
  outline-offset: 4px;
}

/* AFTER */
.wrapper:focus-within {
  outline: none;
  box-shadow: $shadow-soft, 0 0 0 3px rgba(228, 87, 46, 0.45);
}
```
`box-shadow` always follows `border-radius` exactly — it conforms to the pill shape with no gap. Composing it with `$shadow-soft` preserves the existing drop shadow while adding the focus ring as an outer glow layer.

### Alternatives Considered
- **`outline` with `outline-offset: 0`**: Closes the gap but the outline sits directly on the border, making the pill appear to grow unexpectedly in focused state.
- **`border` change on focus**: Would shift layout (border affects box model) and is visually heavier than a soft glow ring.
- **Using `:focus-within` on inner `input` instead of wrapper**: Would only highlight the input field, not the whole pill — inconsistent with the submit button being part of the same unit.

---

## Bug 3 — Blurred Food Image Covers Full Hero Instead of Search Section Only

### Decision
Adjust the `heroSection::after` gradient overlay in `HomePage.module.scss` to apply a heavy opaque cover over the top portion (text/title area) while allowing the blurred image to show through in the lower portion (search bar area). No DOM restructuring required.

### Root Cause
The current `heroSection::before` pseudo-element renders the blurred food image as a full-bleed background behind the entire hero section — covering kicker, headline, body copy, and search bar equally. The `heroSection::after` overlay is an even-distribution gradient + radial accent that doesn't distinguish between the text region and the search region. The user wants the warm blurred food atmosphere to be concentrated behind the search input, while the text reads against a clean, unencumbered background.

### Fix
Update `heroSection::after` in `HomePage.module.scss` to use a top-heavy gradient mask:
```scss
/* BEFORE */
.heroSection::after {
  background:
    linear-gradient(135deg, rgba(244, 241, 238, 0.82), rgba(244, 241, 238, 0.45)),
    radial-gradient(circle at center, rgba(228, 87, 46, 0.16), transparent 55%);
}

/* AFTER */
.heroSection::after {
  background:
    linear-gradient(
      to bottom,
      rgba(244, 241, 238, 0.97) 0%,
      rgba(244, 241, 238, 0.94) 50%,
      rgba(244, 241, 238, 0.30) 80%,
      rgba(244, 241, 238, 0.12) 100%
    ),
    radial-gradient(circle at 50% 90%, rgba(228, 87, 46, 0.14), transparent 55%);
}
```
- The top `97%–94%` opacity covers the kicker, `h1`, and `.heroCopy` with near-solid `$color-background`, making text read against the warm off-white.
- The bottom-to-`12%` opacity lets the blurred food imagery show through fully behind the search shell.
- The `radial-gradient` accent is repositioned to `50% 90%` (bottom-center) to create a subtle warm orange glow around the search bar rather than at the page center.
- Hardcoded `rgba(244, 241, 238, ...)` values are acceptable here because SCSS `rgba()` with variables like `rgba($color-background, 0.97)` requires SCSS 3.x+ — the existing codebase uses the hex form directly in `::after`. Consistency with the existing pattern is maintained.

### Alternatives Considered
- **Split into two separate sections (text section + search section)**: Most semantically clean but requires significant DOM and layout restructuring, changing component structure and SCSS grid layout. Disproportionate effort for a visual fix.
- **CSS `mask-image` gradient on `::before`**: `mask-image: linear-gradient(to bottom, transparent 0%, black 70%)` would make the blurred image appear only in the lower portion. Works well in modern browsers but has uneven support in combination with `backdrop-filter` + `filter: blur()` on `::before`. The `::after` overlay approach is more reliable.
- **JavaScript-based scroll parallax to reveal image gradually**: Overkill, adds JS dependency for a visual-only concern.
