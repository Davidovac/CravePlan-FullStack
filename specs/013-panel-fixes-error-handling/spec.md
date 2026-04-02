# Feature Specification: Admin & Owner Panel Fixes and Error Handling

**Feature Branch**: `013-panel-fixes-error-handling`
**Created**: 2026-04-02
**Status**: Draft
**Input**: User description: "1. Add Phone Number field in admin panel -> users -> Edit selected user; 2. Add plan name property into OwnerPlan class and resolve any unnecessary code related to it. After that replace plan ids with plan names inside admin panel -> owners -> active plan section and plan history section; 3. Add delete functionality on each menu image inside photos section - slider component. When delete button is pressed, actual image should be deleted and a join entity aswell; 4. Add remove section button near save button inside owner -> manage panel -> menus -> menu section content; 5. Remove FormattedAddress field from owner -> manage panel -> details section. Instead format it in backend from other fields; 6. Check everywhere on frontend for every input in admin and owner panels and add error handling."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Admin Edits User Phone Number (Priority: P1)

An admin navigates to the Users section of the admin panel, selects a user, and opens the Edit view. A Phone Number field is displayed and can be filled in, updated, or cleared. Saving persists the change.

**Why this priority**: Directly adds a missing data field admins need for user contact management. The change touches both the backend data model and the frontend form.

**Independent Test**: Can be fully tested by opening the admin Users edit form, entering a phone number, saving, and verifying the value persists on subsequent opens.

**Acceptance Scenarios**:

1. **Given** the admin is on the Edit User form, **When** they enter a valid phone number and save, **Then** the phone number is stored and shown when the form is reopened.
2. **Given** the admin is on the Edit User form, **When** they clear an existing phone number and save, **Then** the phone number is removed from the user record.
3. **Given** an invalid phone number format is entered, **When** the admin attempts to save, **Then** an appropriate validation message is shown without navigating away.

---

### User Story 2 - Admin Views Plan Name Instead of Plan ID (Priority: P2)

An admin navigates to the Owners section and views the active plan and plan history for any owner. Instead of seeing opaque plan IDs, human-readable plan names are displayed throughout.

**Why this priority**: Improves readability and reduces confusion for admins who currently must cross-reference plan IDs manually.

**Independent Test**: Can be fully tested by opening the Owners section, viewing active plan and plan history, and confirming plan names appear instead of plan IDs.

**Acceptance Scenarios**:

1. **Given** an owner has an active plan, **When** an admin views the Owners active plan section, **Then** the plan name is shown instead of the plan ID.
2. **Given** an owner has plan history entries, **When** an admin views the plan history section, **Then** each entry shows the plan name rather than the plan ID.
3. **Given** the data is fetched from the backend, **When** the OwnerPlan object is returned, **Then** it includes the plan name directly without requiring additional lookups on the frontend.

---

### User Story 3 - Owner Deletes a Menu Image (Priority: P2)

An owner navigates to the Photos section of a menu in the Owner Manage Panel. The image slider shows a delete button on each image, consistent with the restaurant images slider. Clicking delete removes the image from the slider, deletes the stored file, and removes the associated join record.

**Why this priority**: Parity with existing restaurant image delete functionality; owners need to manage media attached to their menus.

**Independent Test**: Can be fully tested by uploading a menu image, then deleting it via the slider, and confirming it no longer appears and is no longer stored.

**Acceptance Scenarios**:

1. **Given** a menu has one or more photos, **When** the owner clicks the delete button on a photo in the slider, **Then** the image is removed from the slider, and both the image file and join record are deleted.
2. **Given** a menu photo is deleted, **When** the owner refreshes the page, **Then** the deleted image no longer appears.
3. **Given** deletion fails on the backend, **When** the user attempts to delete, **Then** an error message is displayed and the image remains visible in the slider.

---

### User Story 4 - Owner Removes a Menu Section (Priority: P3)

An owner is editing a menu section in the Owner Manage Panel under Menus. A "Remove Section" button is displayed adjacent to the Save button. Clicking it permanently removes that section from the menu.

**Why this priority**: Allows owners to fully manage menu structure, including removing sections they no longer need.

**Independent Test**: Can be fully tested by creating a menu section, then clicking "Remove Section" and confirming the section is gone from the menu.

**Acceptance Scenarios**:

1. **Given** a menu has one or more sections, **When** the owner clicks "Remove Section" on a section, **Then** the section is removed from the menu.
2. **Given** the remove action is processed by the backend, **When** it succeeds, **Then** the section and its contents are no longer retrievable.
3. **Given** the remove action fails, **When** the error is returned, **Then** the user sees an appropriate error message and the section remains in the menu.

---

### User Story 5 - Owner Sees Auto-Formatted Address (Priority: P3)

An owner views the Details section of the Manage Panel. The "Formatted Address" field is no longer a separate editable input. Instead, the backend composes a single address string from StreetAndNumber, City, and PostalCode in the format `[StreetAndNumber], [City] [PostalCode]`.

**Why this priority**: Eliminates redundant manual entry and ensures address formatting is consistent and centrally controlled.

**Independent Test**: Can be fully tested by updating Street, City, and Postal Code fields, saving, and verifying the composed address is shown correctly without a separate Formatted Address field.

**Acceptance Scenarios**:

1. **Given** an owner has StreetAndNumber, City, and PostalCode set, **When** they view the Details section, **Then** the address displays as "[StreetAndNumber], [City] [PostalCode]" with no separate editable Formatted Address field.
2. **Given** an owner updates any address component field and saves, **When** they return to the Details section, **Then** the composed address reflects the updated values.
3. **Given** one or more address fields are empty, **When** the address is composed, **Then** the empty portions are omitted gracefully without errors.

---

### User Story 6 - User Receives Feedback on Form Errors (Priority: P1)

Across all non-search, non-filter form inputs in the admin and owner panels, when a user submits invalid data or the server returns an error, they receive clear and contextual feedback. Backend exceptions are forwarded through middleware and surfaced as user-friendly messages — either as contextual labels under inputs (for field validation errors) or as toast notifications (for general server errors).

**Why this priority**: Error handling is a cross-cutting concern affecting all features in the panels. Without it, users have no feedback when operations fail.

**Independent Test**: Can be independently tested against any form by intentionally triggering validation errors and server errors, and verifying appropriate messages appear.

**Acceptance Scenarios**:

1. **Given** a user submits a form with invalid field values, **When** the backend returns a field-level validation error, **Then** the error message appears near the relevant input field.
2. **Given** a server-side error occurs unrelated to user input, **When** the request fails, **Then** a user-friendly message is shown as a toast or message banner (e.g., "Something went wrong. Please try again.").
3. **Given** a backend exception occurs during any operation, **When** the middleware receives it, **Then** the exception is not swallowed — it is forwarded in the response with an appropriate status code and message.
4. **Given** a user corrects an input and resubmits successfully, **When** the request succeeds, **Then** any previous error messages are cleared.

---

### Edge Cases

- What happens when StreetAndNumber, City, or PostalCode is empty when composing the formatted address?
- How does the system handle deletion of a menu image if the underlying file is already missing from storage?
- What if the owner removes the last section from a menu — is that operation allowed?
- How are plan names displayed in history if the associated plan has since been deleted?
- What happens when a phone number update fails due to a backend constraint violation?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The Edit User form in the admin panel MUST include a Phone Number field that supports view, entry, update, and clear operations.
- **FR-002**: The `OwnerPlan` data structure MUST include the plan name as a direct property, eliminating the need for frontend ID-to-name resolution.
- **FR-003**: All backend mappings and API responses involving `OwnerPlan` MUST be updated to include the plan name.
- **FR-004**: Any redundant code on the frontend that previously resolved plan names from IDs MUST be removed.
- **FR-005**: The admin panel Owners section MUST display plan names (not IDs) in both the active plan view and the plan history view.
- **FR-006**: The menu photos slider in the Owner Manage Panel MUST display a delete button on each image, functionally equivalent to the restaurant images slider.
- **FR-007**: When a menu image delete button is pressed, the system MUST delete both the stored image file and the associated join record linking the menu to the image.
- **FR-008**: The Owner Manage Panel menu section content editor MUST include a "Remove Section" button positioned near the Save button.
- **FR-009**: Clicking "Remove Section" MUST permanently remove the section and its contents from the menu.
- **FR-010**: The Formatted Address field MUST be removed from the owner Details form as an editable or display input.
- **FR-011**: The backend MUST compose the address string from StreetAndNumber, City, and PostalCode in the format `[StreetAndNumber], [City] [PostalCode]` and return it as a derived read-only value.
- **FR-012**: Every non-search, non-filter form input in the admin and owner panels MUST surface validation and server errors to the user.
- **FR-013**: The backend MUST NOT swallow exceptions — all unhandled exceptions MUST be forwarded through middleware and returned to the client with appropriate HTTP status codes and messages.
- **FR-014**: Field-level validation errors MUST appear as labels or messages directly beneath the relevant input fields.
- **FR-015**: General server errors not attributable to a specific field MUST be displayed as toast notifications or message banners.
- **FR-016**: When a previously failed form is successfully resubmitted, all prior error messages MUST be cleared from the UI.

### Key Entities

- **User**: Registered application user; gains a `PhoneNumber` attribute for admin-editable contact information.
- **OwnerPlan**: Represents an owner's subscription plan assignment; gains a `PlanName` property sourced from the associated plan.
- **MenuImage (join entity)**: Represents the association between a menu and an uploaded image; must support owner-initiated deletion.
- **MenuSection**: A named grouping of items within a menu; must support owner-initiated deletion.
- **Restaurant Address**: A composite of StreetAndNumber, City, and PostalCode fields that the backend uses to produce a formatted address string.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Admins can add or update a user phone number in under 30 seconds via the Edit User form.
- **SC-002**: Plan names appear instead of plan IDs in 100% of active plan and plan history displays in the Owners section.
- **SC-003**: Owners can delete any menu photo via the slider, with the image and join record removed in under 3 seconds.
- **SC-004**: Owners can remove any menu section via the Remove Section button, with the section deleted in under 3 seconds.
- **SC-005**: The formatted address is correctly composed and rendered in 100% of cases where all three address component fields are populated.
- **SC-006**: All form inputs across admin and owner panels surfact errors to the user — 0 silent failures.
- **SC-007**: No backend exception is silently swallowed — 100% of errors result in an appropriate HTTP response reaching the frontend.

## Assumptions

- The existing restaurant image slider delete functionality can serve as a reference implementation for menu image deletion.
- Phone number storage does not require strict format enforcement at the database level (e.g., no E.164 validation) unless specified.
- Plan names are stable; no versioning of plan name history is needed in history entries.
- The composed formatted address is a display-only derived value and does not need to be stored separately in the database.
- "Remove Section" does not require a confirmation dialog unless decided during implementation.
- A toast notification system is already available in the frontend codebase and can be reused for general server error messages.