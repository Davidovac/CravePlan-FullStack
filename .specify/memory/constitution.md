<!--
SYNC IMPACT REPORT
==================
Version change: 1.0.0 → 1.1.0 (MINOR — material expansion of Principle VI with
  mandatory design token palette and visual design direction)
Modified principles:
  - VI. Calibrated UX → materially expanded: color palette, layered page style,
    card design direction added
Added sections: none
Removed sections: none
Templates updated:
  - .specify/templates/tasks-template.md ✅ (no additional changes required)
  - .specify/templates/plan-template.md ✅ (no additional changes required)
  - .specify/templates/spec-template.md ✅ (no changes required)
Follow-up TODOs: none — all placeholders resolved.
-->

# Restaurant Booking Constitution

## Core Principles

### I. Technology Stack Consistency

The established technology stack MUST be used for every feature. Dependencies MUST NOT be
swapped for alternatives unless a formal constitution amendment is made. The approved stack is:

- **Frontend**: React (latest stable), SCSS for all styling
- **Backend**: ASP.NET Core (latest LTS), C#
- **Primary database**: PostgreSQL
- **Optional database**: MongoDB integration path MUST remain open at all times

New packages MUST be consistent with existing ones. If an existing dependency already covers
a need, no additional library serving the same purpose may be introduced.

### II. Layered Backend Architecture (NON-NEGOTIABLE)

The backend MUST follow clean, layered architecture. Each logical layer MUST be implemented
as a separate .NET project within the solution:

- **Domain** project: entities, value objects, domain events, repository interfaces —
  zero external dependencies
- **Application** project: use cases, DTOs, service interfaces, orchestration logic
- **Infrastructure** project: EF Core DbContext (PostgreSQL), repository implementations,
  external service adapters
- **API** project: controllers, middleware, request/response mapping, startup configuration

Dependency direction MUST flow inward only: `API → Application → Domain`;
`Infrastructure → Domain`. Cross-layer shortcuts are strictly forbidden (e.g., calling
Infrastructure directly from API, or referencing API from Application).

### III. Backend-Only Testing

Automated tests MUST be written exclusively for the backend. Frontend code MUST NOT have
automated tests in this project. Backend test coverage MUST include:

- **Unit tests**: Domain logic, Application services (use cases), business rule validation
- **Integration tests**: Repository implementations, API endpoint behaviour end-to-end

Tests MUST reside in dedicated `.Tests` projects per layer
(e.g., `RestaurantBooking.Application.Tests`, `RestaurantBooking.Api.Tests`).
No test code is permitted inside non-test projects.

### IV. Clean Code Standards

All code MUST adhere to the following rules:

- Methods and functions MUST do one thing and do it well
- Names MUST be descriptive and unambiguous; abbreviations are forbidden unless
  industry-standard (e.g., `Id`, `Dto`, `Api`)
- No commented-out code or dead code MUST be committed to the repository
- Cyclomatic complexity per method MUST be kept low (target ≤ 10)
- Classes MUST follow single-responsibility principle; God-objects are forbidden
- Magic numbers and strings MUST be replaced with named constants or configuration values

### V. Database Abstraction & Future Flexibility

PostgreSQL MUST be the primary relational data store. All data access MUST go through
repository interfaces defined in the Domain layer, with implementations in Infrastructure.
This abstraction MUST be maintained so that a MongoDB store can be introduced without
altering Domain or Application layers:

- Repository interfaces MUST expose no ORM-specific or database-specific types
- EF Core types (`DbContext`, `IQueryable`, etc.) MUST NOT appear outside Infrastructure
- Aggregates that could plausibly be stored in a document store MUST be modelled without
  hard relational join dependencies in the Domain layer

### VI. Calibrated UX & Design System

Frontend UX MUST be polished and purposeful — above minimal, below complex.
The visual style MUST feel warm, layered, and food-forward without being overwhelming.

**Design Token Palette (MUST be defined as SCSS variables — no hardcoded hex values anywhere):**

| Token | Value | Usage |
|---|---|---||
| `$color-primary` | `#E4572E` | CTAs, key highlights, dominant accent — the "food craving" colour |
| `$color-secondary` | `#1F1F1F` | Headers, strong text, footer areas |
| `$color-background` | `#F4F1EE` | Page background — warm off-white base |
| `$color-surface` | `#FFFFFF` | Cards only — creates lift against background |
| `$color-accent` | `#6B8E23` | Success states, badges, secondary actions |
| `$color-text` | `#2A2A2A` | Body text throughout |

**Page & Layout Rules:**

- Pages MUST use `$color-background` as the canvas; `$color-primary` MUST appear as a
  warm dominant accent (hero, section dividers, interactive elements) — never as a
  full-page background fill
- Layouts MUST feel layered: depth is achieved through subtle shadows, slightly elevated
  cards, and restrained use of the primary colour — not through heavy borders or flat fills
- Section transitions MUST use warm, natural breaks (e.g., subtle background tone shifts,
  soft dividers) rather than hard colour blocks

**Card Rules:**

- Cards MUST use `$color-surface` (`#FFFFFF`) to distinguish them from the page background
- Cards MUST have a soft shadow and slightly rounded corners to look clean and "edible" —
  inviting to interact with, visually coherent with the food theme
- Card typography and imagery MUST reinforce appetite appeal: generous whitespace inside,
  clear hierarchy (name → detail → action)

**General UX Rules:**

- Components MUST provide clear affordance (users know what is interactive)
- SCSS MUST follow the design-token approach above; no hardcoded colour, spacing,
  or font values outside the token file
- Third-party UI component libraries MUST NOT be introduced unless explicitly approved;
  custom SCSS components are preferred
- Animations and transitions MUST be subtle and purposeful; decorative-only animations
  are forbidden
- Responsive design MUST be addressed from the start; layouts MUST NOT break at common
  viewport sizes (mobile, tablet, desktop)

### VII. Dependency Discipline

Every external dependency introduced MUST be justified:

- The need MUST NOT be met by existing dependencies or the standard library
- The same package version MUST be used across all projects in the solution, enforced
  via `Directory.Packages.props` (Central Package Management) or equivalent
- Deprecated or unmaintained packages MUST NOT be added

## Technology Stack

| Layer | Technology | Version Policy |
|---|---|---|
| Frontend framework | React | Latest stable |
| Frontend styling | SCSS (Sass) | Latest stable |
| Backend framework | ASP.NET Core | Latest LTS |
| Backend language | C# | Matches .NET LTS |
| ORM | Entity Framework Core | Matches .NET LTS |
| Primary database | PostgreSQL | Latest stable |
| Optional database | MongoDB | Integration-ready; not required initially |
| Backend test runner | xUnit | Latest stable |
| Mocking library | NSubstitute | Consistent across solution |

Version updates MUST be applied uniformly across the entire solution in a single
coordinated change.

## Development Workflow & Quality Gates

Before any feature branch is merged, all of the following gates MUST pass:

1. All backend unit and integration tests pass with no failures
2. No compiler warnings in any project (treat warnings as errors in CI)
3. No commented-out code or untracked TODO markers remain
4. Constitution Check section in plan.md is confirmed for the feature

**Backend architecture compliance** is verified by:

- Dependency graph matches the inward-only rule (automated via ArchUnitNET if available)
- No EF Core or infrastructure-specific types leaked into Domain or Application projects

**Frontend quality** is verified by:

- Manual UX review against Principle VI (Calibrated UX)
- SCSS compiles without errors; design tokens are used consistently

## Governance

This constitution supersedes all other documented practices and informal conventions.

**Amendment procedure**:

1. Propose the amendment in a pull request with a clear description and rationale
2. Increment the version following semantic versioning:
   - MAJOR — backward-incompatible removals or redefinitions of existing principles
   - MINOR — new principle or section added, or material expansion of existing guidance
   - PATCH — clarifications, wording fixes, non-semantic refinements
3. Update `LAST_AMENDED_DATE` and record the change in the Sync Impact Report comment
4. Re-validate all dependent templates and update them if required

**Compliance review**: Every feature plan MUST include a Constitution Check section that
gates the plan before implementation begins.

**Version**: 1.1.0 | **Ratified**: 2026-03-20 | **Last Amended**: 2026-03-20
