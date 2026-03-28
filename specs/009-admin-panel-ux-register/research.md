# Research: Admin Panel UX Improvements and Registration Fields

**Feature Branch**: 009-admin-panel-ux-register
**Created**: 2026-03-27

## RQ-001: Do activate/demote API endpoints already exist?

**Decision**: They do NOT exist. Must be created.
**Finding**: IAdminUserService exposes DeactivateAsync and PromoteToOwnerAsync but has no ActivateAsync or DemoteToUserAsync. AdminController has POST /admin/users/{id}/deactivate and POST /admin/users/{id}/promote-owner with no inverse equivalents.
**Rationale**: Creating symmetrical activate/demote endpoints is the minimal change satisfying the toggle requirement without restructuring the existing design.
**Alternatives considered**: Consolidating into PATCH /admin/users/{id}/status - rejected because it would change the existing deactivate contract and require retesting existing callers.

## RQ-002: Does ApplicationUser already have PhoneNumber?

**Decision**: No migration needed. IdentityUser base class already declares PhoneNumber.
**Finding**: ApplicationUser inherits from IdentityUser (ASP.NET Core Identity). IdentityUser includes PhoneNumber mapped to AspNetUsers.PhoneNumber column. ApplicationUser adds FirstName and LastName as custom properties.
**Rationale**: Only the application-layer save path in AuthService.RegisterAsync needs updating to write the field. No schema migration required.
**Alternatives considered**: Adding a separate PhoneNumber property to ApplicationUser - rejected as it duplicates a field already on IdentityUser.

## RQ-003: Does RegisterRequestDto expose FirstName/LastName?

**Decision**: No. Must be added.
**Finding**: RegisterRequestDto only has Email, Password, ConfirmPassword. ApplicationUser already stores FirstName and LastName (used by admin-invite flow via CreateUserInviteDto) but the public registration path never sets them.
**Rationale**: Add FirstName ([Required]), LastName ([Required]) and PhoneNumber (optional) to RegisterRequestDto, pass all three through RegisterAsync in AuthService.
**Alternatives considered**: A separate PATCH /auth/profile after register - rejected: adds unnecessary round-trips and UX friction.

## RQ-004: How should Promote/Demote toggle work in AdminUsersPage?

**Decision**: Check user.roles.includes('Owner') to determine which button to render.
**Finding**: UserDto.roles is string[] already populated by the API. After promoting, roles includes 'Owner'. Table reloads via loadUsers() after each action so button state stays server-authoritative.
**Rationale**: Server-driven state avoids local-state drift. No optimistic update needed because the table already reloads after each action.
**Alternatives considered**: Local React state flip before API response - rejected; shows incorrect state if API fails. Admin operations must reflect authoritative server state.

## RQ-005: Where are utilityControls constructed for the Header?

**Decision**: Conditionally add admin panel entry to utilityControls array inside HomePage.tsx based on user.role === 'Administrator'.
**Finding**: Header receives utilityControls as a prop. Only call site is HomePage.tsx. Role is available via useAuth().user?.role from AuthContext.
**Rationale**: Keeps Header as a pure presentational component. Role-conditional logic belongs in the parent that constructs the props.
**Alternatives considered**: Role-awareness inside Header component - rejected: couples Header to auth logic, violating separation of concerns.

## RQ-006: How should disabled action buttons (Cancel Plan) be styled?

**Decision**: Add CSS rule targeting button[disabled] in admin.scss for gray background and cursor: not-allowed.
**Finding**: AdminOwnersPage already uses disabled attribute on Cancel Plan button, which blocks clicks. But the ghost style still looks clickable. The HTML disabled attribute is already present - only CSS is missing.
**Rationale**: A universal [disabled] CSS selector in admin.scss handles all current and future disabled buttons without any JSX changes. Zero impact on existing functionality.
**Alternatives considered**: Separate CSS class per button - rejected; requires changes to every disabled call site.

## RQ-007: What colour tokens are needed for the new button states?

**Decision**: Add color-danger: #C0392B to tokens.scss. Map button states:
- Deactivate = color-danger (red, destructive action)
- Activate = color-accent (olive green, restorative)
- Promote = color-primary (orange, upgrade CTA)
- Demote = color-secondary (#1F1F1F, downgrade neutral)
**Finding**: No explicit danger/error colour in the palette. color-primary (#E4572E) is orange not red, so it is ambiguous for destructive actions. Adding color-danger is the minimal change satisfying the no-hardcoded-hex constitution rule.
**Rationale**: Reusing color-primary for Deactivate would make Deactivate and Promote look identical (both use orange). Semantic distinction is required for admin safety.
**Alternatives considered**: Reusing color-primary for Deactivate - rejected: identical visual for two opposing actions.

## RQ-008: CSS technique for table row height stability and text truncation?

**Decision**: Use table-layout: fixed on the table, fixed height on tr, and max-width + overflow: hidden + white-space: nowrap + text-overflow: ellipsis on cells. Add title attribute for native browser tooltip.
**Finding**: Current admin-table td uses vertical-align: top. Row expansion was observed when status text changed. Setting table-layout: fixed with an explicit row height prevents rows from growing. The title HTML attribute provides a native tooltip at zero implementation cost.
**Rationale**: table-layout: fixed is the standard CSS mechanism for stable column widths. Combined with text-overflow: ellipsis and white-space: nowrap, it prevents wrapping row expansion. Native title tooltip avoids any third-party library (constitution forbids unapproved UI libraries).
**Alternatives considered**: Custom React tooltip - rejected as over-engineering; native title attribute is universally supported.

## RQ-009: How should button hover effects be implemented?

**Decision**: Use CSS transition on transform: translateY(-2px) and opacity on admin-action-button. Add background highlight on table row hover.
**Finding**: Existing buttons have no transition property. The ghost-style deactivate button had cursor change only. Table rows have no hover state.
**Rationale**: translateY lift + box-shadow on hover is a purposeful affordance pattern showing an element is interactive. It satisfies FR-004 (visible non-cursor change) and FR-005 (smooth CSS animation). It avoids decorative-only animation (constitution VI).
**Alternatives considered**: translateX slide - rejected; typically used for list items, not action buttons. Scale - rejected; can feel excessive on small pill buttons.
