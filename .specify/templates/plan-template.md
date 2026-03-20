# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# / .NET (latest LTS) for backend; React (latest stable) for frontend  
**Primary Dependencies**: ASP.NET Core, Entity Framework Core, xUnit (backend); React, SCSS (frontend)  
**Storage**: PostgreSQL (primary); MongoDB integration path kept open  
**Testing**: xUnit + NSubstitute — backend only (no frontend tests per Constitution Principle III)  
**Target Platform**: [e.g., Linux server + browser or NEEDS CLARIFICATION]
**Project Type**: Full-stack web application (ASP.NET Core API + React SPA)  
**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]  
**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]  
**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [ ] **I. Stack Consistency** — Feature uses only React + SCSS (frontend) and ASP.NET Core +
  EF Core + PostgreSQL (backend); no unapproved new libraries introduced
- [ ] **II. Layered Architecture** — Backend split into Domain / Application / Infrastructure / API
  projects; dependency direction flows inward only
- [ ] **III. Backend-Only Tests** — Test tasks created for backend (unit + integration);
  no frontend test tasks present
- [ ] **IV. Clean Code** — No God-objects, magic values, or dead code planned; methods scoped
  to single responsibility
- [ ] **V. DB Abstraction** — Repository interfaces defined in Domain; EF Core types confined
  to Infrastructure; MongoDB integration path left open
- [ ] **VI. Calibrated UX & Design System** — UX is polished but not over-engineered; all
  colours reference SCSS design tokens (`$color-primary`, `$color-secondary`, etc.);
  page uses layered warm style; cards use `$color-surface` with soft shadow; no
  unapproved third-party UI libraries
- [ ] **VII. Dependency Discipline** — All new packages justified and version-pinned via
  Central Package Management

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
├── contract/
├── integration/
└── unit/

# [REMOVE IF UNUSED] Option 2: Web application (when "frontend" + "backend" detected)
backend/
├── src/
│   ├── models/
│   ├── services/
│   └── api/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
