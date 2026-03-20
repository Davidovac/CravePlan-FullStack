# Frontend Component Contracts

**Phase**: 1  
**Feature**: [plan.md](../plan.md)  
**Date**: 2026-03-20

These contracts define the public prop interfaces for all React components introduced in this
feature. They are technology-agnostic descriptions; TypeScript interfaces are the implementation
vehicle but are derived from these contracts, not the other way around.

---

## Header

**File**: `frontend/src/components/Header/Header.tsx`  
**Role**: Fixed top-of-viewport navigation bar. Contains brand link, primary nav links,
utility controls, and login link. Manages hamburger menu open/close state internally.

### Props

| Prop | Type | Required | Description |
|---|---|---|---|
| `navLinks` | `NavLink[]` | Yes | 2–3 primary navigation links to render in the nav area |
| `utilityControls` | `UtilityControl[]` | Yes | 2–3 utility buttons to render in the corner area |
| `loginHref` | `string` | Yes | Destination route for the Login link (e.g., `/login`) |
| `onSearchNavigate` | `() => void` | No | Optional callback when the brand logo is clicked (defaults to `/`) |

### Supporting Types

**`NavLink`**
| Field | Type | Description |
|---|---|---|
| `label` | `string` | Visible link text (e.g., "Explore") |
| `href` | `string` | Route path (e.g., `/explore`) — may be a stub for now |
| `disabled` | `boolean?` | If true, renders visually but non-interactive |

**`UtilityControl`**
| Field | Type | Description |
|---|---|---|
| `id` | `string` | Unique identifier (e.g., `"favourites"`, `"theme-toggle"`) |
| `ariaLabel` | `string` | Accessible label for screen readers |
| `icon` | `ReactNode` | Icon element to render (SVG or icon component) |
| `onClick` | `() => void` | Click handler (stub in this iteration) |

### Behaviour
- Internal `isMenuOpen: boolean` state controls hamburger drawer visibility
- Hamburger icon visible only at mobile breakpoint (≤ 768 px); nav links visible inline at tablet+
- Drawer closes on: outside click, `Escape` key, nav link selection
- `aria-expanded` on toggle button reflects `isMenuOpen` state

---

## SearchBar

**File**: `frontend/src/components/SearchBar/SearchBar.tsx`  
**Role**: Controlled text input with submit trigger. Used inside `HomePage`'s hero section.

### Props

| Prop | Type | Required | Description |
|---|---|---|---|
| `value` | `string` | Yes | Current input value (controlled) |
| `onChange` | `(value: string) => void` | Yes | Called on every keystroke |
| `onSubmit` | `(query: string) => void` | Yes | Called on Enter key or search button click |
| `placeholder` | `string` | No | Placeholder text (default: `"What are you craving tonight?"`) |
| `disabled` | `boolean` | No | Disables input and submit trigger when true |

### Behaviour
- Controlled component — does not manage its own `value` state
- Submit fires when the user presses Enter or clicks the search icon button
- Submit does **not** navigate in this iteration — handler is called, parent decides behaviour

---

## HomePage (Page component)

**File**: `frontend/src/pages/Home/HomePage.tsx`  
**Role**: Route-level component for `/`. Composes the hero section and reserves the second section.

### Props
None — page components receive no external props; they source route context via React Router.

### Composition
- Renders `<Header>` with hard-coded nav links and utility control stubs
- Renders `<HeroSection>` containing `<SearchBar>`
- Renders `<section aria-label="Coming soon" />` — empty, reserved for future second section

### Internal State
| State | Type | Description |
|---|---|---|
| `searchQuery` | `string` | Bound to `SearchBar.value`; on submit, emits a console log in this iteration |

---

## LoginPage (Stub page component)

**File**: `frontend/src/pages/Login/LoginPage.tsx`  
**Role**: Empty stub route for `/login`. No content. Exists only so the Login link in the header does not 404.

### Props
None.

### Behaviour
Renders a blank page (or minimal "Coming soon" message). No forms, no auth logic.
