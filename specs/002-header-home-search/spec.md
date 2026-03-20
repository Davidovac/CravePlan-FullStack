# Feature Specification: CravePlan — Header & Home Page with Search

**Feature Branch**: `002-header-home-search`  
**Created**: 2026-03-20  
**Status**: Draft  
**Input**: User description: "This application should be restaurants booking web app. Its name is CravePlan. Make a header — It should contain app name and not more than 2 to 3 links to future pages and at the side/corner 2 to 3 small functionalities buttons/links and a login link. Home page should have large search bar with placeholder: 'What are you craving tonight?' Background could include some blurred food imagery. The home page will also have second section in the future but not in this iteration."

## Clarifications

### Session 2026-03-20

- Q: How should the header handle nav links and corner controls on narrow/mobile viewports? → A: Hamburger menu — nav links + utility controls collapse into a toggled drawer/overlay
- Q: Should the header be fixed or sticky? → A: Fixed — always locked to the top of the viewport, sits above page content
- Q: What should the hero section height be? → A: Full viewport height (100vh) — hero fills the entire screen on first load
- Q: What should the Login link do in this iteration? → A: Navigates to a stub `/login` route — page exists but has no content yet
- Q: How many food background images should be used in the hero? → A: Single static image

## User Scenarios & Testing *(mandatory)*

### User Story 1 - First-Time Visitor Orientation (Priority: P1)

A first-time visitor lands on the CravePlan home page. They immediately understand what the
app does from the header branding and the atmosphere set by the blurred food-imagery
background. The dominant search bar with its inviting placeholder draws them in to start
searching for a restaurant.

**Why this priority**: This is the entry point of the entire product. Without a functioning,
recognisable home page and header, no other feature can be meaningfully demonstrated.
It delivers full standalone value as the app's public-facing shell.

**Independent Test**: Open the home page in a browser without logging in — the CravePlan
brand, all header links and corner controls, and the large search bar are visible and
correctly styled. The page is complete without any other feature being implemented.

**Acceptance Scenarios**:

1. **Given** a user opens the CravePlan URL, **When** the page loads, **Then** the header displays the CravePlan logo/name, 2–3 navigation links, 2–3 corner utility controls, and a login link
2. **Given** the home page is loaded, **When** the user views the hero area, **Then** a blurred food-imagery background is visible behind a large, centred search bar
3. **Given** the home page is loaded, **When** the user focuses on the search bar, **Then** the placeholder text "What are you craving tonight?" is displayed
4. **Given** the page is viewed on a mobile viewport, **When** the user scrolls, **Then** header and hero remain properly composed with no broken layout

---

### User Story 2 - Navigation Awareness (Priority: P2)

A visitor scans the header to understand what sections CravePlan offers. They can see the
application name used as a home link, and discover up to 3 clearly labelled navigation
links pointing to future pages (e.g., Explore, About, Contact). Corner utility
controls (e.g., favourites, language toggle, theme) are visible but unobtrusive.

**Why this priority**: Navigation gives context to the whole product even before individual
pages exist. It sets expectations and lets stakeholders validate the information architecture
early.

**Independent Test**: Render only the Header component in isolation — all nav links, corner
controls, and login link are visible, correctly positioned, and respond to hover/focus states.

**Acceptance Scenarios**:

1. **Given** the header is rendered, **When** the user looks at the left/centre area, **Then** the CravePlan name is prominently displayed and acts as a home link
2. **Given** the header is rendered, **When** the user looks at the navigation area, **Then** between 2 and 3 labelled links are visible (e.g., Explore, About, Contact)
3. **Given** the header is rendered, **When** the user looks at the right corner, **Then** 2–3 small utility buttons/links are present alongside a Login link
4. **Given** the header is rendered on a narrow viewport, **When** the user views it, **Then** a hamburger menu icon is shown; tapping it reveals a drawer/overlay containing all nav links and utility controls

---

### User Story 3 - Search Intent Entry (Priority: P3)

A user wants to find a restaurant. They see the large search bar on the home page, read the
inviting placeholder, and type a query. The bar accepts their input. (Search execution and
results are out of scope for this iteration — only the input experience is in scope.)

**Why this priority**: The search bar is the core action surface of the home page. Even as a
pure UI shell with no backend wiring, it validates the interaction design and visual hierarchy.

**Independent Test**: Click into the search bar — placeholder disappears, typing is accepted,
the bar has visible focus styling, and a search submission control (button or enter key)
is present.

**Acceptance Scenarios**:

1. **Given** the home page is loaded, **When** the user views the hero, **Then** the search bar is the largest and most prominent interactive element on the page
2. **Given** the search bar is empty, **When** the user looks at it, **Then** the placeholder text "What are you craving tonight?" is shown
3. **Given** the search bar has focus, **When** the user types a query, **Then** the input is accepted and the placeholder is replaced
4. **Given** the user has typed a query, **When** they press Enter or click the search trigger, **Then** a submission event is captured (result handling deferred to a future iteration)

---

### Edge Cases

- What happens when the browser window is resized between mobile and desktop mid-session? The header and hero layout MUST reflow responsively without a page reload.
- What happens when the search bar receives an extremely long input (200+ characters)? The bar MUST constrain overflow gracefully without breaking layout.
- What happens when no food background images have loaded (slow connection)? The hero section MUST remain usable with a solid fallback background colour using `$color-background`.
- What happens when the user navigates to a header link that has no page yet? Links MUST render as disabled or navigate to a placeholder — broken 404s MUST NOT appear in this iteration.

## Requirements *(mandatory)*

### Functional Requirements

**Header**

- **FR-001**: The header MUST display the CravePlan application name/logo as a link to the home page
- **FR-002**: The header MUST contain between 2 and 3 primary navigation links pointing to planned future pages (e.g., Explore, About, Contact)
- **FR-003**: The header MUST display a Login link in a visually distinct position (corner / right side); in this iteration it navigates to a stub `/login` route that is an empty page — no authentication logic is implemented
- **FR-004**: The header MUST contain between 2 and 3 small utility controls in the same corner area as the Login link (e.g., favourites toggle, language selector, or theme toggle)
- **FR-005**: The header MUST be fixed-positioned at the top of the viewport at all times; page content MUST have sufficient top padding/offset so it is not obscured by the header
- **FR-006**: On mobile and narrow viewports, the header MUST collapse all primary navigation links and utility controls behind a hamburger menu icon; activating the icon MUST reveal a drawer or overlay containing all hidden items
- **FR-006a**: The hamburger drawer/overlay MUST close when the user taps outside it, presses Escape, or selects a link

**Home Page — Hero Section**

- **FR-007**: The home page hero MUST occupy the full viewport height (`100vh`), displaying a single static blurred food image as its background that fills the entire hero area; the search bar MUST be vertically and horizontally centred within it
- **FR-008**: The background MUST fall back gracefully to `$color-background` when images are unavailable
- **FR-009**: The hero section MUST contain a single, large, centred search bar as its dominant element
- **FR-010**: The search bar MUST display the placeholder text "What are you craving tonight?" when empty
- **FR-011**: The search bar MUST accept free-text input from the user
- **FR-012**: The search bar MUST include a visible search trigger (button or icon) that captures the submit event (result handling is out of scope for this iteration)
- **FR-013**: The home page layout MUST include a clearly reserved — but empty — second section below the hero, with no visible content in this iteration

**Visual Design**

- **FR-014**: All colours MUST reference the constitution's SCSS design tokens — no hardcoded hex values
- **FR-015**: The page style MUST be layered and warm: `$color-background` as canvas, `$color-primary` used as accent highlights (not full-page fills)
- **FR-016**: The search bar and any card-like surfaces on the home page MUST use `$color-surface` to create lift against the background

### Assumptions

- Navigation links in this iteration may be placeholder links (href="#" or a stub route) since the target pages do not yet exist
- The blurred food background will be a single static image asset for this iteration; multiple images, rotation, or dynamic imagery from an API are future concerns
- Utility corner controls (FR-004) are UI placeholders in this iteration — their full functionality is deferred

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A first-time visitor can identify the application name, locate the navigation links, and find the search bar within 5 seconds of the page loading
- **SC-002**: The search bar placeholder text "What are you craving tonight?" is visible on 100% of supported viewport sizes without truncation
- **SC-003**: The home page hero renders correctly at three standard breakpoints (mobile ≤ 768 px, tablet 769–1024 px, desktop > 1024 px) with no layout overflow or broken elements
- **SC-004**: The header remains correctly positioned and fully usable after scrolling the page at least 500 px on any supported viewport
- **SC-005**: Background image load failure results in a visually acceptable fallback — the page remains fully readable and the search bar remains accessible
- **SC-006**: All header links, corner controls, and the search trigger are reachable via keyboard navigation alone (Tab / Enter), with visible focus indicators
