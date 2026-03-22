---
description: "Task list for UI Layout & Visual Fixes — Search Bar, Mobile Menu, Hero Background"
---

# Tasks: UI Layout & Visual Fixes — Search Bar, Mobile Menu, Hero Background

**Input**: Design documents from `/specs/003-fix-ui-layout-bugs/`  
**Prerequisites**: plan.md ✅ spec.md ✅ research.md ✅ data-model.md ✅ quickstart.md ✅

**Tests**: This feature has no backend implementation. No automated test tasks are
generated (Constitution Principle III — backend-only tests; no backend code in this feature).

**Organization**: Tasks grouped by user story. All three stories edit different SCSS files
and can be implemented in parallel after Setup completes.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: Which user story (US1, US2, US3)
- All paths relative to repository root

---

## Phase 1: Setup

**Purpose**: Confirm the existing frontend project is running before making edits.

- [X] T001 Start the Vite dev server (`cd frontend && npm run dev`) and confirm the home page loads at `http://localhost:5173` with no console errors — establishes baseline before any SCSS changes

**Checkpoint**: Home page visible in browser; header, hero, and search bar render at both mobile and desktop viewports.

---

## Phase 2: User Story 1 — Mobile Menu Visibility Fix (Priority: P1) 🎯 MVP

**Goal**: The navigation drawer and overlay must appear above the hero section when the
hamburger menu is opened on mobile (≤768px). Restores navigation access for all mobile users.

**Independent Test**: Set DevTools to any ≤768px preset, tap the hamburger icon — the drawer
appears fully on top of the hero section with all links tappable. Overlay tap and Escape key
close the drawer.

### Implementation for User Story 1

- [X] T002 [US1] Add `z-index: 90` to the `.mobileOverlay` rule in `frontend/src/components/Header/Header.module.scss` — places the overlay above all page content (hero `z-index: auto`), below the fixed header bar (`z-index: 100`)
- [X] T003 [US1] Add `z-index: 95` to the `.navDrawer` rule in `frontend/src/components/Header/Header.module.scss` — places the drawer above the overlay (`z-index: 90`) and above all page content, below the fixed header bar (`z-index: 100`)

**Checkpoint**: User Story 1 independently verifiable — mobile menu drawer fully visible and
interactive at ≤768px; desktop layout (≥769px) unchanged.

---

## Phase 3: User Story 2 — Search Bar Natural Focus State (Priority: P2)

**Goal**: When the search bar receives focus (click or keyboard), the focus indicator follows
the pill shape of the bar with no rectangular corners or detached gap.

**Independent Test**: Click or Tab into the search bar at desktop — a soft orange glow ring
conforms exactly to the pill shape. Tab away — ring disappears cleanly.

### Implementation for User Story 2

- [X] T004 [P] [US2] Replace the `.wrapper:focus-within` rule in `frontend/src/components/SearchBar/SearchBar.module.scss`: remove `outline: 2px solid rgba(228, 87, 46, 0.35)` and `outline-offset: 4px`; add `outline: none` and `box-shadow: $shadow-soft, 0 0 0 3px rgba(228, 87, 46, 0.45)` — `box-shadow` conforms exactly to `border-radius: $radius-pill` while composing with the existing drop shadow token

**Checkpoint**: User Story 2 independently verifiable — pill-shaped focus glow on focus;
clean unfocused state; existing drop shadow preserved; no layout shift.

---

## Phase 4: User Story 3 — Blurred Food Imagery Restricted to Search Section (Priority: P3)

**Goal**: The blurred food background image shows through in the lower portion of the hero
(around the search bar) while the kicker, headline, and description copy read against a
clean near-solid warm background in the upper portion.

**Independent Test**: Load home page — kicker, `h1`, and description paragraph render
against clean `$color-background` off-white; the area surrounding the search shell shows
the warm blurred food photograph. Split is visible at both desktop and mobile viewports.

### Implementation for User Story 3

- [X] T005 [P] [US3] Update the `.heroSection::after` rule background in `frontend/src/pages/Home/HomePage.module.scss` — replace the existing `linear-gradient(135deg, ...)` + `radial-gradient(circle at center, ...)` with a top-heavy vertical gradient and a repositioned radial accent:
  ```scss
  background:
    linear-gradient(
      to bottom,
      rgba(244, 241, 238, 0.97) 0%,
      rgba(244, 241, 238, 0.94) 50%,
      rgba(244, 241, 238, 0.30) 80%,
      rgba(244, 241, 238, 0.12) 100%
    ),
    radial-gradient(circle at 50% 90%, rgba(228, 87, 46, 0.14), transparent 55%);
  ```
  Top `97%–94%` opacity: near-solid cover for kicker/title/copy area. Bottom `30%–12%` opacity: blurred food image visible behind search bar. Radial accent moves to `50% 90%` to glow around search bar.

**Checkpoint**: User Story 3 independently verifiable — text region reads cleanly; search
area shows warm blurred food imagery; mobile layout remains coherent.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Manual visual regression verification across all three fixes and all breakpoints.

- [X] T006 [P] Verify US1 mobile menu fix per `quickstart.md` Fix 1 steps — open ≤768px viewport, tap hamburger, confirm drawer appears above hero and all links are tappable; confirm overlay tap and Escape key close the drawer
- [X] T007 [P] Verify US2 search bar focus ring per `quickstart.md` Fix 2 steps — click into search bar: pill-shaped glow ring appears; Tab away: ring disappears; Tab back: ring reappears; no rectangular corners at any state
- [X] T008 [P] Verify US3 hero background split per `quickstart.md` Fix 3 steps — kicker/headline/copy sit on clean warm background; search bar area shows blurred food image; split is coherent at mobile viewport
- [X] T009 Verify no desktop regression per `quickstart.md` desktop regression check at ≥769px — desktop header nav and utility buttons visible and functional; search bar appearance unchanged; hero title readable

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **User Stories (Phases 2–4)**: All depend on Setup (T001) only
  - US1 (Phase 2), US2 (Phase 3), US3 (Phase 4) edit different files — all three can proceed in parallel
- **Polish (Phase 5)**: Depends on all three user story phases being complete

### User Story Dependencies

- **User Story 1 (P1)**: Depends on T001. No dependency on US2 or US3.
- **User Story 2 (P2)**: Depends on T001. No dependency on US1 or US3. Marked [P] — can start alongside US1.
- **User Story 3 (P3)**: Depends on T001. No dependency on US1 or US2. Marked [P] — can start alongside US1 and US2.

### Within Each User Story

- US1: T002 → T003 (sequential — same file, same selector block context)
- US2: T004 (single-task story — immediately parallelizable with US1/US3)
- US3: T005 (single-task story — immediately parallelizable with US1/US2)

---

## Parallel Execution Example

```
[T001] Start dev server & confirm baseline
          │
          ├──────────────────────────────────┐─────────────────────┐
          ▼                                  ▼                     ▼
[T002] US1: Add z-index to overlay    [T004] US2: Replace     [T005] US3: Update
[T003] US1: Add z-index to drawer     focus outline with      heroSection::after
       Header.module.scss              box-shadow pill ring    gradient overlay
                                       SearchBar.module.scss   HomePage.module.scss
          │                                  │                     │
          └──────────────────────────────────┴─────────────────────┘
                                             │
                            ┌────────────────┴────────────────┐
                            ▼                                 ▼
              [T006–T008] Verify each fix          [T009] Verify desktop
              per quickstart.md steps               regression-free ≥769px
```

---

## Implementation Strategy

**MVP (Minimum Viable Delivery)**: Implement User Story 1 (T002–T003) first. The mobile menu
being hidden is a functional regression that blocks navigation — fixing it alone delivers
meaningful value and is independently shippable.

**Full Delivery**: All three fixes are small, independent SCSS edits in separate files. After
T001 completes, T002/T003, T004, and T005 can be executed by a single agent sequentially or
by parallel agents without conflict. Total estimated SCSS lines changed: ~8 lines across 3 files.
