# Feature Specification: UI Layout & Visual Fixes — Search Bar, Mobile Menu, Hero Background

**Feature Branch**: `003-fix-ui-layout-bugs`  
**Created**: March 22, 2026  
**Status**: Draft  
**Input**: User description: "1st, Fix search bar layout style. When clicked on it, it doesn't look natural, its not an appropriate shape. 2nd, Mobile menu is not able to be seen it sits behind main element for some reason, fix it. 3rd, Blured food imagery should be a background of search section, and not the text in the description above it."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Mobile Menu Visibility Fix (Priority: P1)

A visitor on a mobile device taps the hamburger menu button. The navigation drawer should slide into view and remain fully visible above all other page content. Currently the drawer is obscured by the page's main content area, making the menu inaccessible on small screens.

**Why this priority**: The mobile menu is completely non-functional. Users on mobile devices — a significant portion of the audience — cannot access navigation at all. This is a critical usability break.

**Independent Test**: Can be fully tested by opening the site on a mobile viewport, tapping the hamburger icon, and verifying the navigation drawer appears on top of all page content with its items tappable.

**Acceptance Scenarios**:

1. **Given** a user is on a mobile viewport (≤768px wide), **When** they tap the hamburger menu button, **Then** the navigation drawer appears fully visible above all other page elements
2. **Given** the navigation drawer is open, **When** the user taps any drawer link or the overlay, **Then** the drawer closes correctly and the user can interact with the underlying page
3. **Given** the navigation drawer is open, **When** the user scrolls or interacts with the page background, **Then** the drawer remains on top without being clipped or hidden

---

### User Story 2 - Search Bar Focus State Feels Natural (Priority: P2)

A visitor clicks or taps into the search bar to begin typing. The bar should visually respond in a way that feels polished and consistent with its pill-shaped design — the focus indicator should match the rounded shape and not appear as a jarring rectangular outline.

**Why this priority**: First impressions matter. The search bar is the primary call-to-action on the home page. A mis-shaped or visually awkward focus state undermines perceived quality and may discourage interaction.

**Independent Test**: Can be fully tested by clicking into the search bar on desktop and tapping it on mobile, verifying the active/focused state looks visually consistent with the bar's natural pill shape.

**Acceptance Scenarios**:

1. **Given** a user clicks or taps on the search bar, **When** the bar receives focus, **Then** a focus indicator appears that follows the pill-shaped contour of the search bar (no sharp corners or mismatched geometry)
2. **Given** the search bar is focused, **When** the user looks at it, **Then** the active state looks intentional and harmonious with the bar's design at both desktop and mobile sizes
3. **Given** the search bar is unfocused, **When** the user moves focus away, **Then** the bar returns to its default appearance without any visual residue

---

### User Story 3 - Blurred Food Imagery as Search Section Background (Priority: P3)

A visitor lands on the home page and sees the hero section. The blurred food photograph should serve as the atmospheric background specifically behind the search bar area (lower portion of the hero), while the headline text and description copy above sit against a cleaner, less visually busy backdrop.

**Why this priority**: This is a visual hierarchy and aesthetics improvement. The text and descriptive copy above the search bar should be easy to read. Reserving the blurred food imagery for the search area creates a clear focal point and prevents the background from competing with the text.

**Independent Test**: Can be fully tested by loading the home page and visually confirming that the hero text and description appear against a clean or lightly treated background, while the search bar's surrounding area retains the warm blurred food imagery.

**Acceptance Scenarios**:

1. **Given** a user loads the home page, **When** they view the hero section, **Then** the blurred food background is visible in the area surrounding the search bar, not as a full-bleed backdrop behind the headline text and description copy
2. **Given** a user views the hero section, **When** they read the headline and description, **Then** the text is clearly legible against a clean or lightly tinted background without the blurred imagery competing for attention
3. **Given** a user is on a mobile viewport, **When** they view the hero, **Then** the visual split between text area and blurred search area remains coherent and readable

---

### Edge Cases

- What happens when the mobile menu is open and the viewport is resized to desktop width? The drawer should dismiss automatically or gracefully adapt.
- What happens if the food hero image fails to load? The search section background should still be presentable using a fallback color or gradient.
- What happens if the search bar is focused and the user also opens the mobile menu at the same time? Both states should render correctly without visual conflicts.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The mobile navigation drawer MUST render above all other page elements when open, including the page's main content area
- **FR-002**: The mobile navigation drawer MUST remain fully interactive (tappable links, closeable) once visible
- **FR-003**: The search bar focus indicator MUST follow the pill-shaped outline of the search bar with no sharp rectangular corners
- **FR-004**: The search bar MUST display a visually natural active state on both pointer (click) and touch (tap) interactions
- **FR-005**: The blurred food imagery MUST be used as the background of the search bar's containing section only, not as the background of the text content area above it
- **FR-006**: The hero text (headline and description copy) MUST be displayed against a clear or lightly tinted surface that ensures comfortable readability
- **FR-007**: All three visual fixes MUST NOT introduce regressions on desktop layouts (≥769px)

### Assumptions

- "Search section" refers to the lower portion of the hero area that contains the search bar component
- "Text above it" refers to the kicker badge, headline (`h1`), and description paragraph (`p`) that sit above the search bar within the hero
- The blurred food image itself is already present and functioning; the change is about which visual zone it applies to
- The mobile menu z-index issue is caused by a missing or insufficient stacking order on the drawer/overlay elements relative to the main content

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: On a mobile viewport (≤768px), the navigation drawer is fully visible and all its links are tappable after opening the menu — verified by manual testing on at least two common mobile screen sizes
- **SC-002**: The search bar focus ring visually matches the pill shape of the input — verified by visual inspection on click and keyboard focus (Tab key navigation)
- **SC-003**: The hero headline and description text achieve a contrast ratio that meets WCAG AA (4.5:1 for normal text) against their background after the imagery is restricted to the search section
- **SC-004**: All fixes are confirmed regression-free on desktop (≥769px) — the desktop layout of the header, hero, and search bar must function identically before and after the changes
