# Feature Specification: Admin Panel UX Improvements & Registration Fields

**Feature Branch**: `009-admin-panel-ux-register`
**Created**: 2026-03-27
**Status**: Draft

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Toggle User/Owner Status with Opposite Button (Priority: P1)

An admin navigating the Users or Owners table sees a status-action button for each row. After clicking "Deactivate" on an active account, the button immediately changes to "Activate" with a green background, reflecting the new inactive state. After clicking "Activate", the button switches back to "Deactivate" with a red background. The current account status in the Status column updates in sync.

**Why this priority**: Core admin workflow. Without toggle buttons, the admin cannot reverse a status change from the same screen, which breaks the full activate/deactivate cycle.

**Independent Test**: Open the admin Users table, click "Deactivate" on any active user. Verify the button label changes to "Activate" with a green background and the Status column shows "Deactivated".

**Acceptance Scenarios**:

1. **Given** a user row has status "Active" and a "Deactivate" button (red background), **When** the admin clicks "Deactivate", **Then** the Status column shows "Deactivated" and the button is replaced by "Activate" (green background).
2. **Given** a user row has status "Deactivated" and an "Activate" button (green background), **When** the admin clicks "Activate", **Then** the Status column shows "Active" and the button is replaced by "Deactivate" (red background).
3. **Given** an owner row with a "Promote" button, **When** the admin clicks "Promote", **Then** the role is updated and the button is replaced by a "Demote" button with an appropriate contrasting color.
4. **Given** an owner row with a "Demote" button, **When** the admin clicks "Demote", **Then** the role is updated and the button is replaced by a "Promote" button.

---

### User Story 2 - Interactive Element Polish & Disabled State Styling (Priority: P2)

An admin scanning the admin panel immediately understands which elements are interactive and which are unavailable. Hoverable and clickable items show a visible highlight beyond a cursor change. Buttons show a smooth hover transition (opacity shift or slight horizontal translate). Action buttons that are unavailable (e.g., "Cancel Plan" when no plan exists) appear visually muted with a gray background and no pointer cursor.

**Why this priority**: Reduces admin errors and cognitive load. Without clear affordances, admins may click non-functional controls or miss interactive ones.

**Independent Test**: Hover over each button and table row in the admin panel. Verify a visible effect appears on hover beyond cursor change, and that unavailable buttons show gray styling with a default cursor.

**Acceptance Scenarios**:

1. **Given** any clickable button in the admin panel, **When** the admin hovers over it, **Then** a visible effect (opacity change, color shift, or translate) plays as a smooth CSS transition.
2. **Given** an action button for a function that is currently unavailable (e.g., "Cancel Plan" with no active plan), **When** the admin views the row, **Then** the button displays a gray/muted background, no pointer cursor, and is not clickable.
3. **Given** any table row or interactive element, **When** the admin hovers over it, **Then** a background highlight or border change is visible in addition to the cursor change.

---

### User Story 3 - Table Layout & Row-Height Stability (Priority: P2)

Admin tables for Users and Owners display all columns (email through status) with consistent vertical centering. No column content causes a row to increase its height beyond the standard single-row height. When a cell text is too long to fit, it is truncated with an ellipsis, and the full text is accessible via a tooltip on hover.

**Why this priority**: Prevents layout breakage encountered during status changes (row height growing) and improves readability in dense data tables.

**Independent Test**: Switch a user status from "Active" to "Deactivated" and verify the row height remains constant. Observe a long email address and verify the cell truncates with ellipsis while showing full text on tooltip hover.

**Acceptance Scenarios**:

1. **Given** a table row with a long email or name, **When** the text exceeds the column width, **Then** the content is clipped with "..." and the row height does not increase.
2. **Given** a truncated cell, **When** the admin hovers over it, **Then** a tooltip shows the full original text.
3. **Given** columns "Email" through "Status" in the Users and Owners tables, **When** the table renders, **Then** all cell content is vertically centered with no upward offset.
4. **Given** any status change is applied to a row, **When** the status column updates, **Then** the row height remains identical to other rows.

---

### User Story 4 - Admin Panel Navigation Link in Header (Priority: P3)

A logged-in admin sees a dedicated icon link to the Admin Panel in the application header (the third icon position). Clicking it navigates directly to the admin panel. Non-admin users do not see this icon.

**Why this priority**: Provides quick access to the admin panel without navigating through menus or the URL bar.

**Independent Test**: Log in as an admin. Verify the third header icon is visible and links to the admin panel. Log in as a non-admin user. Verify the icon is not visible.

**Acceptance Scenarios**:

1. **Given** the user is logged in as an admin, **When** the header renders, **Then** a third icon is visible linking to the admin panel.
2. **Given** the user is not an admin, **When** the header renders, **Then** the admin panel icon is not shown.
3. **Given** the admin clicks the admin panel icon, **When** the navigation occurs, **Then** the admin is taken directly to the admin panel page.

---

### User Story 5 - Registration with Name and Phone Fields (Priority: P1)

A new user filling out the registration form sees First Name, Last Name, and Phone Number fields in addition to the existing email and password fields. First Name and Last Name are marked as required and cannot be submitted empty. Phone Number is optional and may be left blank.

**Why this priority**: User identity data is foundational for account management, restaurant booking context, and personalized communication. Collecting it at registration avoids a separate profile completion step.

**Independent Test**: Open the registration form. Verify First Name, Last Name (required, validated on submit) and Phone Number (optional) fields are present. Submit without a first name and verify a validation error appears. Submit with email, password, first name, and last name only and verify registration succeeds.

**Acceptance Scenarios**:

1. **Given** the registration form, **When** it renders, **Then** First Name, Last Name, and Phone Number fields are visible.
2. **Given** the registration form, **When** the user submits without filling First Name or Last Name, **Then** a validation error is shown for each empty required field and submission is blocked.
3. **Given** the registration form, **When** the user submits without filling Phone Number, **Then** submission proceeds without error.
4. **Given** valid First Name, Last Name, email, and password are provided, **When** the user submits the form, **Then** the account is created successfully with the name data stored.
5. **Given** a phone number is provided, **When** the user submits, **Then** the phone number is stored on the account.

---

### Edge Cases

- What happens when an admin rapidly clicks Activate/Deactivate before the previous request completes? (The button should be briefly disabled or show a loading state to prevent double-submission.)
- What happens if a status update request fails server-side? (The button and status column should revert to the pre-click state and show an error notification.)
- What if the registration phone number field is submitted with invalid characters? (Validation should reject non-numeric, non-standard formats with a clear message.)
- What if a table row Status column value is an unexpected/unknown string? (It should still render without growing the row height, truncated with ellipsis if too long.)

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The admin Users table MUST display an action button per row that toggles between "Deactivate" (red background) and "Activate" (green background) matching the current account status.
- **FR-002**: The admin Owners table MUST display an action button per row that toggles between "Promote" and "Demote", with visually distinct background colors for each state.
- **FR-003**: Clicking a Deactivate/Activate or Promote/Demote button MUST immediately replace the button with its counterpart (opposite label and color) upon successful server response.
- **FR-004**: All interactive elements (buttons, table rows, links) MUST display a visible non-cursor visual change on hover (e.g., background highlight, opacity transition, or translate effect).
- **FR-005**: Hover transitions on action buttons MUST use a smooth CSS animation (e.g., opacity or translateX) rather than an instant color snap.
- **FR-006**: Action buttons for unavailable operations MUST render with a gray/muted background, no pointer cursor, and MUST NOT trigger any action when clicked.
- **FR-007**: All table columns from "Email" through "Status" in the Users and Owners tables MUST have vertically centered content alignment.
- **FR-008**: Table rows MUST have a fixed height; cell content that overflows the column width MUST be truncated with an ellipsis.
- **FR-009**: Truncated table cells MUST expose the full original text as a tooltip accessible on hover.
- **FR-010**: The application header MUST display an admin panel navigation icon in the third icon position, visible only to users with the admin role.
- **FR-011**: The registration form MUST include First Name and Last Name as required fields; submission MUST be blocked if either is empty.
- **FR-012**: The registration form MUST include a Phone Number field that is optional; the form MUST accept submission when Phone Number is left empty.
- **FR-013**: First Name, Last Name, and Phone Number values collected during registration MUST be stored on the user account.

### Key Entities

- **User Account**: Represents a registered user. Gains `firstName`, `lastName` (required), and `phoneNumber` (optional) attributes.
- **Admin Action Button**: A UI control in the admin table. Has a current state (active/inactive, promoted/standard) and renders the opposite-action label with an appropriate background color.

## Assumptions

- The existing admin panel already has functional Deactivate and Promote buttons; this feature replaces their behavior and adds the inverse Activate/Demote counterparts.
- "Cancel Plan" is the primary example of a currently-unavailable action requiring disabled styling; the same pattern applies to any other conditionally unavailable buttons.
- Phone number validation follows a permissive format (digits, spaces, dashes, parentheses, leading "+") without requiring a specific country code.
- The third header icon slot is currently unoccupied for admin users; no layout restructuring of existing icons is required beyond adding the new icon.
- Status update API calls are already implemented; this feature addresses only the UI toggle behavior and visual refresh after a successful response.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: After performing a Deactivate or Activate action, the button label and color reflect the new state without a full page reload.
- **SC-002**: After performing a Promote or Demote action, the button label and color reflect the new role without a full page reload.
- **SC-003**: Zero table rows change height when any cell content changes (including status updates), verified across both Users and Owners tables.
- **SC-004**: Every interactive element in the admin panel shows a visible hover effect beyond a cursor change, confirmed by visual inspection.
- **SC-005**: Every unavailable action button renders with muted/gray styling and does not respond to clicks.
- **SC-006**: Admin panel header icon is visible when logged in as admin and absent for all other user roles.
- **SC-007**: Registration form with only required fields (excluding phone) submits successfully; registration without first or last name is rejected with a visible error message.
- **SC-008**: Registered users have their First Name, Last Name, and (optionally) Phone Number retrievable from the account data after sign-up.
