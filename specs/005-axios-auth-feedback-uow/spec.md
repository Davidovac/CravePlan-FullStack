# Feature Specification: Auth-Aware Header, Notifications, API Client & Backend Data Layer

**Feature Branch**: `005-axios-auth-feedback-uow`  
**Created**: 2026-03-23  
**Status**: Draft  
**Input**: User description: "1.For API communication switch to axios, 2.Make header component check if user is logged in on load and change components inside of it accordingly(login becomes logout - so make logout functionality aswell). 3.I added manually alert window as an action completion feedback, check it and do with those feedback resolutions(register/login/logout) what you think its the best practice. 4.Introduce UnitOfWork with GenericRepository and use it for every pipeline so repositories are clean from unnecessary code."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Header Reflects Auth State on Load (Priority: P1)

A visitor arrives at the home page. The header immediately shows whether they are already logged in or not — without requiring any interaction. When logged in, the "Login" link in the header is replaced by a "Logout" button. When logged out, the "Login" link is shown as before. Clicking "Logout" signs the user out and the header updates to show "Login" again.

**Why this priority**: The header is visible on every page. Showing a login link to an already-authenticated user is confusing and creates trust issues. This is the most user-impacting item in this batch.

**Independent Test**: Load the home page while logged in. The header should show "Logout" instead of "Login". Click "Logout" and the header reverts to "Login". Can be verified completely in isolation.

**Acceptance Scenarios**:

1. **Given** the user is already authenticated (has a valid session), **When** any page with the header loads, **Then** the header displays "Logout" instead of "Login".
2. **Given** the user is not authenticated, **When** any page with the header loads, **Then** the header displays the "Login" link.
3. **Given** the user is logged in and the header shows "Logout", **When** the user clicks "Logout", **Then** their session is terminated and the header reverts to showing "Login".
4. **Given** the user clicks "Logout", **When** the logout completes, **Then** a non-blocking success notification confirms the action.
5. **Given** the logout request fails, **When** the failure is received, **Then** an error notification appears and the header state remains unchanged.

---

### User Story 2 - Non-Blocking Action Feedback for Auth Events (Priority: P2)

After completing a registration, login, or logout action, the user receives brief, non-blocking feedback. No browser-native dialog boxes interrupt the experience. Feedback appears as an overlay notification that auto-dismisses within a few seconds and does not mask the page content.

**Why this priority**: Browser `alert()` dialogs block page interaction, look unprofessional, and cannot be styled. Replacing them with in-app notifications directly improves perceived quality and usability for every auth operation.

**Independent Test**: Complete a successful registration. A success notification appears and auto-dismisses without requiring any user interaction. The page continues to function normally.

**Acceptance Scenarios**:

1. **Given** a user submits a valid registration form, **When** the account is created, **Then** a success notification appears confirming account creation and the user is redirected to the login page after the notification appears.
2. **Given** a user submits valid login credentials, **When** login succeeds, **Then** a success notification appears briefly confirming they are now signed in, and they are redirected to the home page.
3. **Given** a logged-in user triggers logout, **When** logout completes, **Then** a success notification appears and the user remains on or is redirected appropriately.
4. **Given** any auth action fails (invalid credentials, server error, etc.), **When** the failure is received, **Then** an error notification appears with a human-readable message; no browser alert is shown.
5. **Given** a notification appears, **When** the user takes no action, **Then** the notification auto-dismisses within 5 seconds.
6. **Given** multiple notifications are triggered, **When** they appear simultaneously, **Then** they stack visibly without overlapping or masking one another.

---

### User Story 3 - Consistent & Reliable Frontend API Communication (Priority: P3)

All HTTP requests originating from the frontend go through a single, unified request layer. This layer automatically attaches credentials, handles content negotiation, and provides consistent error parsing. Developers adding new API calls benefit from a single configuration point, and users benefit from uniform error handling across the entire application.

**Why this priority**: The current implementation requires per-call credential configuration and bespoke error parsing in each call site. A unified client reduces duplication and ensures no future call accidentally omits authentication or mishandles server errors.

**Independent Test**: Perform a login and a registration sequentially. Both requests include credentials automatically, return parsed responses, and report errors consistently. Verifiable without touching individual page components.

**Acceptance Scenarios**:

1. **Given** any API call is made from the frontend, **When** the request is sent, **Then** authentication credentials are included automatically without per-call configuration.
2. **Given** the server returns an error response, **When** the response is received by the client, **Then** the error is parsed into a structured format identical to how errors are currently handled.
3. **Given** the server returns a 204 No Content, **When** the response is processed, **Then** no parsing error occurs and the caller receives a resolved result.
4. **Given** a network error or timeout occurs, **When** the error propagates, **Then** the caller receives a consistent error structure matching the existing `AuthError` shape.

---

### User Story 4 - Backend Data Operations Use Centralized Transaction Management (Priority: P4)

All write operations against the database (create, update, delete) are coordinated through a single transaction boundary. Individual repositories no longer each commit individually; instead, all changes within a single request are flushed together at the end of the operation pipeline. This eliminates partial-write scenarios and removes duplicated commit code from each repository method.

**Why this priority**: Currently each repository method calls its own save/commit step, making it impossible to group multiple writes into an atomic operation. This is a foundational reliability and maintainability improvement before the system grows more complex.

**Independent Test**: Create a customer via the API. Verify the customer is persisted correctly. Then confirm that removing the explicit per-method commit from the repository and delegating to a single end-of-pipeline commit still produces the same observable result.

**Acceptance Scenarios**:

1. **Given** a write operation is triggered by a service, **When** the operation completes, **Then** changes are committed to the database exactly once per request pipeline.
2. **Given** a service triggers multiple write steps within a single request, **When** all steps succeed, **Then** all writes are committed atomically in a single transaction.
3. **Given** one step in a multi-write pipeline fails, **When** the failure occurs, **Then** no partial writes are persisted.
4. **Given** any existing endpoint that writes data (customer create, update, delete), **When** tested end-to-end, **Then** behavior is identical to the current implementation from the caller's perspective.
5. **Given** the generic data-access contract provides standard CRUD operations, **When** a new entity requires persistence, **Then** a new repository only needs to add entity-specific query methods, not re-implement standard CRUD.

---

### Edge Cases

- What happens when the auth-check request on header load is slow? The header should show a neutral/loading state rather than flashing "Login" and then switching to "Logout."
- What happens if the user's session expires while they are mid-session? The header should reflect the logged-out state the next time it checks or the next request returns an unauthenticated response.
- What happens if two logout requests are sent in rapid succession? Only one should be processed; the second should be a no-op.
- What happens when a notification is triggered and the user navigates immediately? The notification should not persist to subsequent pages or cause unmounted component errors.
- What happens when an entity-specific repository method shares a transaction with a generic method? Both operations must participate in the same Unit of Work commit.

## Requirements *(mandatory)*

### Functional Requirements

#### Header & Authentication State

- **FR-001**: The header MUST check the user's authentication status on every initial page load.
- **FR-002**: The header MUST display a "Logout" action when the user is authenticated, replacing the "Login" link.
- **FR-003**: The header MUST display the "Login" link when the user is not authenticated.
- **FR-004**: Clicking "Logout" MUST terminate the user's session on the server and update the header to show "Login."
- **FR-005**: The header MUST handle an indeterminate loading state during the auth-check without flashing between authenticated and unauthenticated states.

#### Action Feedback Notifications

- **FR-006**: Successful registration MUST trigger a non-blocking success notification; the browser `alert()` call MUST be removed.
- **FR-007**: Successful login MUST trigger a non-blocking success notification.
- **FR-008**: Successful logout MUST trigger a non-blocking success notification.
- **FR-009**: Any auth failure (login, registration, or logout errors) MUST display the error via a non-blocking error notification in addition to or instead of any inline form error already shown.
- **FR-010**: Notifications MUST auto-dismiss after no more than 5 seconds without user interaction.
- **FR-011**: Multiple simultaneous notifications MUST stack without overlapping.

#### Frontend API Communication

- **FR-012**: All existing frontend API calls (register, login, logout) MUST be migrated to use the new unified HTTP client.
- **FR-013**: The unified HTTP client MUST include credentials automatically on every request.
- **FR-014**: The unified HTTP client MUST parse error responses into the same structured error format currently in use so all existing error-handling code remains compatible without modification.
- **FR-015**: The unified HTTP client MUST gracefully handle 204 No Content responses without throwing a parse error.

#### Backend Data Access

- **FR-016**: A generic repository contract MUST define standard CRUD operations (get by id, get all, add, update, delete) reusable across any domain entity.
- **FR-017**: A Unit of Work contract MUST expose repository accessors and a single commit method for flushing all pending changes.
- **FR-018**: All service-layer code MUST interact with repositories through the Unit of Work rather than injecting repositories directly.
- **FR-019**: Repository implementations MUST NOT call the database commit/save method individually; that responsibility belongs exclusively to the Unit of Work commit.
- **FR-020**: Existing functionality of all customer-related endpoints MUST remain unchanged after the refactor.
- **FR-021**: The dependency injection registration MUST be updated to reflect the new Unit of Work pattern.

### Key Entities

- **AuthSession**: Represents the current user's authenticated identity as perceived by the frontend — includes at minimum the user's role and email; short-lived and derived from the authentication cookie on page load.
- **Notification**: An ephemeral feedback message with a type (success or error), a human-readable message, and a display duration. Lives only in memory during a user session.
- **GenericRepository**: A reusable data-access contract for a single entity type; provides standard CRUD operations without entity-specific query logic.
- **Unit of Work**: A coordinator for one or more repositories that tracks pending changes and commits them atomically via a single flush operation at the end of a request.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The header correctly reflects authenticated vs. unauthenticated state on initial load 100% of the time across all pages.
- **SC-002**: Zero browser `alert()` dialogs are displayed during any auth flow; all feedback is delivered via in-app notifications.
- **SC-003**: Notifications appear within 500ms of the triggering action completing and auto-dismiss within 5 seconds.
- **SC-004**: All existing API integration tests (register, login, logout, customer CRUD) pass without modification after the frontend HTTP client migration.
- **SC-005**: All existing backend integration and unit tests pass after the Unit of Work refactor.
- **SC-006**: Adding a new entity repository requires zero duplicated CRUD implementation — only entity-specific query methods are added.
- **SC-007**: No partial writes are observable when a simulated failure occurs mid-pipeline in a multi-step write scenario.

## Assumptions

- The backend already sets an `HttpOnly` authentication cookie on login/register; the frontend does not need to manage tokens directly.
- A lightweight endpoint (or reuse of an existing authenticated endpoint) will be available for the header to determine whether the current session is valid on load.
- The notification system will be a single shared implementation used across all pages — not per-page implementations.
- The Unit of Work refactor covers the `Customer` entity initially; the pattern will be extended to future entities as they are introduced.
- The existing structured error contract (`{ errors: string[] }` shape) is canonical and will remain unchanged.

## Scope

### In Scope

- Migrating all frontend API calls to a unified HTTP client
- Auth-aware header rendering with login/logout toggle
- Server-side logout on header button click
- Replacing all browser `alert()` calls in auth flows with in-app toast notifications
- Generic repository abstraction and Unit of Work pattern for the backend data layer
- Updating dependency injection registration for the new backend pattern

### Out of Scope

- Adding new authenticated pages or route guards
- Persisting user identity across browser restarts (e.g., "remember me")
- Social/third-party login options
- Notification preferences or history
- Any entity other than `Customer` being migrated to the generic repository in this iteration
