# Feature Specification: Thin Controllers, Error Middleware & Admin Panel

**Feature Branch**: `008-thin-controllers-admin-panel`  
**Created**: 2026-03-25  
**Status**: Draft  
**Input**: User description: "Move domain and business-rule checks into the service/domain and keep controllers thin. Controllers should only handle HTTP concerns. Implement middleware and use it to thin out controllers even more. Go over bin and obj folders and files and delete whats unnecessary/duplicate/not compatible etc. During OwnerPlan creation workflow, front is sending a dto of a plan, that is not needed. Just send planId instead of it and backend should manage the logic picking up that plan from database and creating/updating whats needed. Make an admin panel dashboard for: 1. manage users (CRUD, search by firstname/lastname/email using contains), 2. manage owners (view plans, add plan/feature by admin, cancel plans), 3. promote user to owner. Add placeholder sections for analytics/feedback/reports. Every meaningful action should provide feedback to the admin."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Error-Handling Middleware & Thin Controllers (Priority: P1)

A developer on the team should be able to confidently trace any server error to a single centralized location rather than hunting through individual controller switch statements. Domain exceptions thrown by services bubble up to a global exception-handling middleware that maps them to the correct HTTP status codes and structured error responses, keeping controllers focused solely on HTTP contract translation.

**Why this priority**: This is the foundational infrastructure change. All subsequent service/controller work depends on this pattern being in place. It also improves maintainability, testability, and security by preventing business logic from leaking into the HTTP layer.

**Independent Test**: Can be tested by triggering a known business error (e.g., assigning a plan to a non-existent owner) and verifying the correct HTTP status code and structured error body is returned — without any conditional error logic in the controller.

**Acceptance Scenarios**:

1. **Given** the service reports a not-found condition, **When** the request reaches the middleware, **Then** HTTP 404 is returned with a structured body containing a human-readable message.
2. **Given** the service reports a forbidden condition, **When** the request reaches the middleware, **Then** HTTP 403 is returned with a descriptive message.
3. **Given** a business rule is violated (e.g., plan limit reached, duplicate active plan), **When** the service reports the violation, **Then** HTTP 422 is returned with a user-readable error message.
4. **Given** an unexpected runtime error occurs, **When** it propagates through the middleware, **Then** HTTP 500 is returned and the error is logged server-side; no internal details are exposed to the client.
5. **Given** a request completes without error, **When** the controller returns a result, **Then** the middleware does not alter the response.

---

### User Story 2 - OwnerPlan Assignment with planId Only (Priority: P1)

When assigning a plan to an owner, the client no longer constructs or sends plan details. Only the plan's identifier is provided; the backend resolves the full plan from the database, enforces assignment rules (e.g., no duplicate active plan), and creates the OwnerPlan record with verified data.

**Why this priority**: This closes a security gap — clients must not dictate plan properties. It simplifies the client contract and removes coupling between the frontend's view of a plan and the backend's authoritative data.

**Independent Test**: Can be tested by sending a request with only `{ planId }` and verifying the OwnerPlan is created with backend-resolved details; and by sending an invalid planId and receiving a descriptive error.

**Acceptance Scenarios**:

1. **Given** a valid `planId` is sent, **When** the backend receives the assignment request, **Then** it resolves the full Plan from storage and creates the OwnerPlan with the correct plan details.
2. **Given** an invalid or non-existent `planId` is sent, **When** the backend processes the request, **Then** it returns a not-found error with a descriptive message.
3. **Given** the owner already has an active plan, **When** an assignment is attempted, **Then** the backend returns a business rule violation error explaining that only one active plan is permitted at a time.
4. **Given** the request originates from the client, **When** the payload is inspected, **Then** it contains only `planId` and no other plan fields.

---

### User Story 3 - Admin: User Management (Priority: P1)

An administrator can view all registered users, search by first name, last name, or email using partial text matching, create new users, update existing user details, delete users, and promote a user to the Owner role — all from a dedicated Users section of the admin panel.

**Why this priority**: User management is the most fundamental admin capability. Promoting users to owners is the entry point for all owner-specific features and commercial flows.

**Independent Test**: Can be tested by navigating to the Users section, typing a partial email in the search box, updating a user's first name, and promoting a user to Owner — verifying each action shows a visible confirmation.

**Acceptance Scenarios**:

1. **Given** the admin is on the Users page, **When** they type part of a first name, last name, or email and pause for 300–400 ms, **Then** the list filters to show only matching users (partial match, case-insensitive) without requiring a button press; a blank search shows all users.
2. **Given** the admin creates a new user with valid details, **When** the form is submitted, **Then** the account is created, an invitation email is sent to the new user to set their password, the user appears in the list, and a success notification is shown.
3. **Given** the admin edits a user's details, **When** changes to first name, last name, or email are saved, **Then** the updated details are reflected in the list and a confirmation notification is shown; the role field is not present in the edit form.
4. **Given** the admin deactivates a user who has no active owner resources, **When** the deactivation is confirmed, **Then** the user is removed from the active list, their record is retained, and a success notification is shown.
5. **Given** the admin tries to deactivate a user who has active owner resources (restaurants, active plan), **When** the deactivation is attempted, **Then** the action is blocked and a descriptive error explains why.
6. **Given** the admin promotes a user to Owner, **When** the action is confirmed, **Then** the user gains the Owner role, a corresponding Owner record is created, and a success notification is shown.
7. **Given** the admin tries to promote a user who is already an Owner, **When** the action is attempted, **Then** a clear error message is shown instead of a silent failure.
8. **Given** no users match the search filter, **When** the admin views the list, **Then** an empty-state message is displayed.

---

### User Story 4 - Admin: Owner Management (Priority: P2)

An administrator can view the list of all owners, inspect each owner's full plan history (active and past), assign a new plan to an owner, add individual feature/permission overrides to an owner's plan, and cancel an owner's active plan.

**Why this priority**: Owner plan management is critical for business operations (onboarding, upgrades, manual adjustments). It builds on user management (US3) being in place.

**Independent Test**: Can be tested by navigating to the Owners section, selecting an owner, assigning a plan, adding a feature override, and canceling the plan — verifying plan state changes and that success/error feedback is shown for each action.

**Acceptance Scenarios**:

1. **Given** the admin selects an owner, **When** the owner detail view loads, **Then** the full plan history (past and active) is displayed with dates and associated features.
2. **Given** the owner has no active plan, **When** the admin assigns a plan by selecting from the available plans, **Then** a new OwnerPlan is created with backend-resolved plan data and a success notification is shown.
3. **Given** the admin adds an individual feature override to an owner's active plan, **When** it is saved, **Then** the effective features for the owner are updated to include the override and a confirmation is shown.
4. **Given** the owner has an active plan, **When** the admin cancels it, **Then** the plan is marked as cancelled, the owner no longer has an active plan, and a success notification is shown.
5. **Given** a plan assignment would conflict (owner already has an active plan), **When** the admin attempts to assign, **Then** a clear error message explains the conflict.

---

### User Story 5 - Admin Dashboard Shell with Placeholder Sections (Priority: P3)

An administrator sees a structured dashboard with clearly labeled sections. Core sections (Users, Owners) are fully functional. Analytics, Feedback, and Reports sections exist as navigable placeholders indicating future availability, so the layout communicates the product roadmap without breaking the user experience.

**Why this priority**: The shell and navigation structure can be built in parallel with core sections, providing context and reducing future refactoring.

**Independent Test**: Can be tested by logging in as an administrator and verifying all navigation sections render, core sections work, and placeholder sections display a "coming soon" or equivalent indicator without errors.

**Acceptance Scenarios**:

1. **Given** the admin logs in, **When** the dashboard loads, **Then** navigation entries for Users, Owners, Analytics, Feedback, and Reports are all visible.
2. **Given** the admin navigates to Analytics, Feedback, or Reports, **When** the view opens, **Then** a clearly labeled placeholder indication is shown (not a blank page or error).
3. **Given** the admin completes any meaningful action, **When** the action succeeds or fails, **Then** a notification appears with a clear, action-specific message within 2 seconds.

---

### Edge Cases

- What happens when an admin creates a user with an email that already exists in the system? (should return a conflict error with a descriptive message)
- What happens when an admin searches with a blank query? (should show all users with no filter applied)
- What happens when an admin tries to deactivate a user who is an Owner with active restaurants or an active plan? (should be blocked with a descriptive error)
- What happens when an admin tries to promote a user who is already an Owner? (should return a clear error, not a silent failure)
- What happens when an admin tries to assign a plan to an owner who already has an active plan? (should be blocked with a descriptive conflict error)
- What happens when the middleware receives an unrecognized exception type? (should fall back to a generic 500 error and log the details server-side)
- What happens when the `planId` provided points to a plan that no longer exists? (should return a not-found error with a descriptive message)

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The backend MUST provide a global exception-handling middleware that maps domain-level error conditions to standard HTTP status codes and structured error response bodies.
- **FR-002**: Controllers MUST NOT contain business rule validation logic; all domain and business checks MUST reside in services or domain entities.
- **FR-003**: Controllers MUST handle only HTTP concerns: authorization attributes, input model binding, input shape validation (required fields, type coercion), and translating service outcomes to HTTP responses.
- **FR-004**: The OwnerPlan assignment endpoint MUST accept only a `planId` from the client; the backend MUST resolve the full plan from storage and enforce all assignment rules (active plan uniqueness, plan existence).
- **FR-005**: Stale and conflicting build output folders MUST be removed from the repository to ensure a clean, reproducible build from a fresh checkout without duplicate or incompatible artifacts.
- **FR-006**: The admin panel MUST be accessible only to users with the Administrator role; all admin endpoints MUST be protected accordingly.
- **FR-007**: Admin user search MUST filter by first name, last name, and email using partial text matching (contains, case-insensitive); exact equality MUST NOT be the matching strategy.
- **FR-008**: Admin MUST be able to create, view, update, and deactivate (soft delete) users from the admin panel; deleted users are marked as inactive and excluded from normal listings but their records are retained in the database. The user update form MUST allow editing first name, last name, and email only; role changes MUST NOT be possible via the edit form.
- **FR-008a**: When admin creates a new user, an invite flow MUST be triggered — the system creates the account and sends the new user an email to set their own password; the admin MUST NOT set or receive the user's password.
- **FR-009**: Admin MUST be able to promote any user to the Owner role from within the user management section; a corresponding Owner record MUST be created.
- **FR-010**: Admin MUST be able to view all owners alongside their plan history (past and currently active plans with dates and features).
- **FR-011**: Admin MUST be able to assign a plan to an owner using only a plan identifier; plan details are resolved by the backend.
- **FR-012**: Admin MUST be able to add individual feature or permission overrides to an owner's active plan; override keys MUST be constrained to the assigned Plan's known feature key space (i.e., the backend validates override keys against the plan's existing feature set and rejects unrecognised keys).
- **FR-013**: Admin MUST be able to cancel an owner's active plan.
- **FR-014**: Every meaningful admin action (create, update, delete, assign, cancel, promote) MUST produce a visible success or failure notification within 2 seconds of completion.
- **FR-015**: The admin dashboard MUST include placeholder sections for Analytics, Feedback, and Reports that are navigable and visually present but indicate future availability rather than rendering full content.

### Key Entities

- **User**: A registered application user; has a role (Customer, Owner, Administrator); can be promoted to Owner by an admin. Deletion is a soft delete — the user is marked as deactivated and excluded from normal queries; the record is retained in the database.
- **Owner**: A user who has been promoted to the Owner role; linked to one User record; can hold one or more OwnerPlans over time.
- **Plan**: A subscription plan defining limits and features; maintained entirely by the backend; clients reference plans by identifier only.
- **OwnerPlan**: A time-bound assignment linking an Owner to a Plan; has active/cancelled status; may include individual feature overrides in addition to the plan's base features.
- **FeatureOverride**: A named capability or permission (key-value) added to an owner's plan beyond the plan's base feature set; set individually by an admin. Override keys MUST be drawn from the assigned Plan's known feature key space; arbitrary string keys are not permitted.
- **DomainError**: A category of expected, non-exceptional outcomes (not found, forbidden, rule violation) that the system maps to appropriate HTTP responses via centralized middleware.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Every business rule violation results in a consistently structured error response at the correct HTTP status code, regardless of which endpoint it came from, without any per-controller error-mapping logic.
- **SC-002**: The OwnerPlan assignment request from the client contains only a plan identifier; zero plan data fields are accepted or required from the client.
- **SC-003**: Admin can discover a user, take an action (edit, delete, or promote), and receive confirmation in under 5 interactions from the Users page.
- **SC-004**: User search results reflect the current search input within 500 milliseconds of the admin pausing input; the search is triggered via debounced input with a 300–400 ms delay (not on every keystroke, not requiring explicit submit).
- **SC-005**: Every meaningful admin action produces a visible notification within 2 seconds of the server responding, for both success and failure outcomes.
- **SC-006**: An admin performing an invalid action (e.g., assigning a plan when one is already active, promoting an already-owner user) receives a descriptive, action-specific error message rather than a silent failure or a generic system error.
- **SC-007**: The project builds cleanly from a fresh checkout with no errors caused by stale or conflicting build artifacts.

## Clarifications

### Session 2026-03-25

- Q: What is the valid key space for feature/permission overrides added by admin? → A: Constrained to the Plan.Features key space; admin selects from a known list of keys and the backend validates override keys against the plan's existing feature set.
- Q: Should user deletion be a hard (permanent) delete or a soft delete? → A: Soft delete — user is marked as deactivated/inactive; the record is retained in the database to preserve referential integrity and audit trail.
- Q: How is the user search triggered — per keystroke, debounced, or explicit submit? → A: Debounced input — search fires after a 300–400 ms pause in typing.
- Q: When admin creates a new user, how is the initial password handled? → A: Invite flow — account is created and the user receives an email to set their own password; the admin never sees or sets a password.
- Q: Which user fields can the admin edit, and can the admin change a user's role via the edit form? → A: Editable fields are first name, last name, and email only; role changes are handled exclusively by dedicated promote/demote actions, not via free-form edit.

## Assumptions

- Role changes are handled exclusively via dedicated promote/demote actions (not via the user edit form); this prevents accidental privilege escalation and keeps the role lifecycle explicit and auditable.
- The existing notification mechanism in the frontend is used for admin feedback; no new notification component is introduced.
- Promoting a user to owner is placed in the User Management section, not a separate screen, as users and owners are conceptually linked and this reduces navigation overhead.
- Plan types are pre-seeded or managed via a separate workflow; the admin panel assigns existing plans to owners, it does not create new plan definitions.
- User deletion is a soft delete (deactivation); the user record is retained in the database. Deactivating a user who has active owner resources (active restaurants or an active plan) is blocked at the service level with a descriptive error. Hard deletion is not supported.
- A feature override means adding or overriding a named capability key on an owner's plan that supplements the plan's base feature set; it does not remove existing features.
- The admin panel is a protected section within the existing frontend application, not a separate application.
- Placeholder dashboard sections (Analytics, Feedback, Reports) render a "coming soon" view and require no backend integration at this stage.
