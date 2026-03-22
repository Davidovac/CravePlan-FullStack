# Feature Specification: CravePlan — User Roles, Customer Entity & Auth Pages

**Feature Branch**: `004-user-roles-auth`  
**Created**: 2026-03-22  
**Status**: Draft  
**Input**: User description: "Add roles: customer and administrator. Use identity for it. Customer needs: its class with User FK, table and backend pipeline with CRUD because of future model integrations that would be in a possesion of Customer class. New feature: Login/register - Finish the created login page and make a register page aswell. On register require password confirmation. On login page put a simple link saying something like: 'Don't have an account?'. Users dont need to confirm email for now. User gets customer role upon registering."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - New User Registration (Priority: P1)

A new visitor to CravePlan wants to create an account. They navigate to the registration page, fill in their email address, choose a password, and confirm it. On successful registration they are immediately logged in — no email verification step interrupts the flow. The system creates their user account, assigns them the Customer role, and creates a linked Customer record behind the scenes.

**Why this priority**: Registration is the entry point for all authenticated features. Without this story, no other user-facing flow — including login — can be demonstrated end-to-end.

**Independent Test**: Submit the registration form with valid data — the user is logged in, their Customer record exists, and the Customer role has been assigned. Verifiable without any other feature being complete.

**Acceptance Scenarios**:

1. **Given** a visitor is on the registration page, **When** they enter a valid email, a valid password, and a matching password confirmation, **Then** their account is created, they are logged in, and they are assigned the Customer role
2. **Given** a visitor submits the registration form, **When** the password and password confirmation fields do not match, **Then** an inline error message is shown and no account is created
3. **Given** a visitor submits the registration form, **When** the email address is already registered, **Then** an appropriate error message is shown without exposing whether the account exists in detail
4. **Given** successful registration, **When** the system creates the account, **Then** a Customer record linked to the new user is automatically created
5. **Given** a visitor on the registration page, **When** they look at the page, **Then** a link is present to navigate to the login page

---

### User Story 2 - User Login (Priority: P2)

An existing CravePlan user returns to the app. They navigate to the login page, enter their email and password, and are authenticated. The login page prominently offers a link for users who do not yet have an account so they can easily find the registration flow.

**Why this priority**: Login is required to access any authenticated part of the application. It depends on registration (P1) existing first, hence P2.

**Independent Test**: Submit the login form with a registered user's credentials — the user is authenticated and redirected to the home page. The "Don't have an account?" link is visible on the login page and navigates to registration.

**Acceptance Scenarios**:

1. **Given** an existing user is on the login page, **When** they enter correct email and password, **Then** they are authenticated and redirected to the home page
2. **Given** a user on the login page, **When** they enter an incorrect password or non-existent email, **Then** a generic error message is shown without specifying which field is wrong
3. **Given** the login page is rendered, **When** the user views it, **Then** a visible link such as "Don't have an account?" is displayed that navigates to the registration page
4. **Given** a user attempts login with empty fields, **When** they submit, **Then** validation messages indicate which fields are required

---

### User Story 3 - Customer Entity & Admin CRUD Access (Priority: P3)

An administrator can view and manage Customer records through backend-exposed data operations. The Customer entity is designed to hold a link back to the user account and will accumulate additional attributes as future features (reservations, preferences, etc.) are built.

**Why this priority**: The Customer entity is primarily infrastructure for future integrations. The foundation (table, pipeline, CRUD) is needed early so subsequent features can build on it, but end-users are not directly affected in this iteration beyond the record being created at registration.

**Independent Test**: The Customer CRUD endpoints accept valid requests and return correct responses. Creating a customer, reading it back, updating a field, and deleting it all work as expected for an authorized caller.

**Acceptance Scenarios**:

1. **Given** a Customer record exists, **When** an authorized request to retrieve it is made, **Then** the Customer data including its linked user reference is returned
2. **Given** a valid new Customer payload, **When** a create request is made, **Then** the Customer record is persisted and its identifier is returned
3. **Given** an existing Customer record, **When** an update request with changed fields is made, **Then** the record reflects the changes
4. **Given** an existing Customer record, **When** a delete request is made, **Then** the record is removed
5. **Given** an unauthenticated or insufficiently privileged caller, **When** they attempt any Customer management operation, **Then** access is denied with an appropriate response

---

### Edge Cases

- What happens when a user attempts to register with a password that does not meet minimum strength requirements? A clear inline message MUST explain the requirements without clearing the other fields.
- What happens when a user submits the registration form twice quickly (double-click)? The system MUST prevent duplicate account creation.
- What happens when the login session expires? The user MUST be redirected to the login page with a clear message that their session has ended.
- What happens when an administrator account is deleted? The system MUST not leave orphaned Customer records or cause cascading failures.
- What happens when the Customer CRUD endpoint is called with a non-existent Customer ID? A not-found response MUST be returned rather than an unhandled error.

## Requirements *(mandatory)*

### Functional Requirements

**Roles & Identity**

- **FR-001**: System MUST support two distinct roles: Customer and Administrator
- **FR-002**: Role assignment MUST be enforced on protected operations (unauthorized callers receive an access-denied response)
- **FR-003**: Administrator accounts MUST be provisioned by the system (not via self-registration)

**Registration**

- **FR-004**: Registration form MUST include: email address, password, and password confirmation fields
- **FR-005**: System MUST reject registration when the password and password confirmation values do not match, displaying a clear inline error
- **FR-006**: System MUST reject registration when the email address is already in use
- **FR-007**: A newly registered user MUST NOT be required to confirm their email before their account is active
- **FR-008**: Upon successful registration, the user MUST be automatically assigned the Customer role
- **FR-009**: Upon successful registration, the system MUST automatically create a Customer record linked to the new user account
- **FR-010**: The registration page MUST include a link to the login page

**Login**

- **FR-011**: Login form MUST include email address and password fields
- **FR-012**: System MUST authenticate users against stored credentials and reject incorrect combinations with a generic error message (not distinguishing which field is wrong)
- **FR-013**: The login page MUST prominently display a link such as "Don't have an account?" that navigates to the registration page
- **FR-014**: Upon successful login, the user MUST be redirected to the home page

**Customer Entity & Backend**

- **FR-015**: A Customer entity MUST exist with a foreign key relationship to the user account
- **FR-016**: The backend MUST expose Create, Read, Update, and Delete operations for Customer records
- **FR-017**: Customer CRUD operations MUST be protected — only authorized roles may invoke them

### Key Entities

- **User**: Represents an authenticated identity. Holds credentials and role membership. Managed by the identity system.
- **Customer**: Represents a registered customer of CravePlan. Holds a reference (FK) to a User. Serves as the owner entity for future features such as reservations, preferences, and loyalty data.
- **Role**: Defines a named permission level. Two roles exist: Customer (self-registered end users) and Administrator (system-provisioned staff).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A new user can complete registration and be fully active in under 2 minutes from landing on the registration page
- **SC-002**: Password mismatch on registration produces a visible inline error message without clearing the email field
- **SC-003**: 100% of successfully registered users have a corresponding Customer record and Customer role assignment immediately after registration
- **SC-004**: An existing user can log in and reach the home page within 30 seconds under normal conditions
- **SC-005**: All four Customer CRUD operations respond successfully for authorized requests with no data loss or corruption
- **SC-006**: Unauthorized access attempts to Customer management operations are rejected in 100% of cases
- **SC-007**: The "Don't have an account?" link is present and functional on the login page across all supported viewports

## Assumptions

- Authentication uses a standard session or token mechanism appropriate for a web application; no third-party identity provider is in scope for this iteration
- Passwords must meet a reasonable minimum strength policy (e.g., minimum length and character variety); the exact policy follows identity system defaults
- The Customer entity initially stores only the user link; additional domain-specific fields will be added by future feature specs
- Administrator accounts are created via a data seed or manual provisioning step, not through any user-facing flow
- The login page frontend stub already exists and will be completed in this feature; only its interactive elements (form, validation, navigation link) need to be implemented
- The register page is a new page in the frontend, accessible from the existing login page link
