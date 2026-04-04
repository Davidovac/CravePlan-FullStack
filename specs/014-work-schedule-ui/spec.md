# Feature Specification: Owner Panel — Work Schedule Section

**Feature Branch**: `014-work-schedule-ui`
**Created**: 2026-04-03
**Status**: Draft
**Input**: User description: "Rename Reservations section to Work Schedule inside owner-panel -> manage-tab and fill it in. It should be made of 2 left and right sections. Left section of 7 rows. Each row will be: |day of week| |OpenTime| |CloseTime| |IsDayOff = checkbox|. Days of week column style should be white background with some bright color gradually appearing close to the right border matching the OpenTime column's background color. Center of OpenTime column is 100% opacity/intensity of that color which is starting to fade out at sides and connecting with other color on border between OpenTime and CloseTime columns. After passing CloseTime column's border its color fades in with 100% opacity/intensity in the center of the column, and again same with IsDayOff column. IsDayOff column's right side(and its color) could end a bit more dramatically. For those 3 colors(all are super bright!) you can chose to: either go with white>blue>gray>violet or white + 3 colors you think is best and have at least some logic/connection to what is the column about. Right section should be Announcement input that should be the same height as right section and it should populated remaining width so theres not much gap in between sections, BUT max width of right section should be 40% of total width that is available for that Work Schedule section and any other. Add string Announcement property into WorkSchedule class."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - View and Edit Weekly Work Schedule (Priority: P1)

An owner selects a restaurant in the Manage tab. They scroll down to Section 3, which is now titled "Work Schedule" (previously "Reservations"). The left side of this section displays a table with 7 rows — one for each day of the week. Each row shows the day name, an Open Time input, a Close Time input, and an Is Day Off checkbox. Each column has a distinct vibrant colour applied as an ambient background wash: Open Time columns glow cyan/sky-blue, Close Time columns glow warm amber, and Is Day Off columns glow violet/purple. The Day of Week column transitions from white on the left to the cyan hue on its right edge, seamlessly blending into the Open Time column. Between Open Time and Close Time the colours blend at the column border. Between Close Time and Is Day Off the same continuous blending occurs. The Is Day Off column's colour intensifies and cuts off dramatically on its right edge. The owner adjusts times and day-off states and saves.

**Why this priority**: The work schedule is the primary new content in Section 3. Without it the section remains an empty placeholder and delivers no value. Every other aspect of this feature builds on this table being visible and editable.

**Independent Test**: Can be fully tested by navigating to Manage tab → Section 3 for any restaurant. Verify 7 rows appear, days are labelled Monday through Sunday, each row has functioning time pickers and a day-off checkbox, and the column colour-wash gradient is visible.

**Acceptance Scenarios**:

1. **Given** an owner is on the Manage tab with a restaurant selected, **When** they view Section 3, **Then** the section heading reads "Work Schedule" (not "Reservations")
2. **Given** the Work Schedule section is visible, **When** the left panel renders, **Then** exactly 7 rows are displayed, one for each day of the week in order (Monday through Sunday)
3. **Given** a row for any day is rendered, **When** the owner inspects the row, **Then** it contains: the day name, an Open Time field, a Close Time field, and an Is Day Off checkbox — in that column order
4. **Given** the left panel is rendered, **When** the owner views the column backgrounds, **Then** the Day of Week column transitions from white on the far left to bright cyan at its right edge; the Open Time column centre is full-intensity cyan fading to near-white at both edges; the Close Time column centre is full-intensity warm amber fading to near-white at both edges; the Is Day Off column centre is full-intensity violet fading inward and cutting off dramatically on the right side
5. **Given** the owner checks the Is Day Off checkbox for a day, **When** the checkbox is ticked, **Then** the Open Time and Close Time inputs for that row become disabled or visually dimmed to indicate they are irrelevant for that day
6. **Given** the owner enters a valid Open Time and Close Time for a day, **When** Close Time is earlier than or equal to Open Time, **Then** a validation message is shown and saving is prevented for that row

---

### User Story 2 - Add a Restaurant Announcement (Priority: P2)

An owner wants to communicate a temporary notice (e.g., "Closed for renovation", "Holiday hours in effect") alongside their work schedule. The right side of the Work Schedule section contains a large Announcement text area. It fills the remaining horizontal space next to the schedule table up to a maximum of 40% of the total section width, and it stretches the full height of the left side so both panels are visually balanced. The owner types their announcement and saves it together with the schedule.

**Why this priority**: The announcement field adds contextual communication capability but is secondary to the schedule grid itself. It shares the same section and the same save action, so it is natural to implement alongside the schedule.

**Independent Test**: Can be fully tested by typing text into the Announcement field, saving, and verifying the text persists and reloads when the restaurant is re-selected.

**Acceptance Scenarios**:

1. **Given** the Work Schedule section is rendered, **When** the right panel is visible, **Then** it contains a single multiline text input labelled "Announcement"
2. **Given** the Work Schedule section is rendered, **When** both the left and right panels are visible, **Then** the right panel is at least as tall as the left panel and there is no visually noticeable gap between the two panels horizontally
3. **Given** the total available section width is measured, **When** the right panel renders, **Then** its width does not exceed 40% of the total Work Schedule section width; the left panel fills the remaining space
4. **Given** the owner types an announcement and saves, **When** they re-select the same restaurant, **Then** the Announcement field is pre-populated with the previously saved text
5. **Given** the Announcement field is empty, **When** the owner saves the schedule, **Then** the save succeeds and the empty announcement is stored without a validation error

---

### User Story 3 - Work Schedule Persists on Save (Priority: P3)

An owner makes changes to the schedule (times, day-off flags, and announcement) and clicks the Work Schedule Save button. All changes — updated times, day-off states, and the announcement text — are persisted in a single call. On next visit, the saved values are pre-loaded into the section.

**Why this priority**: Persistence completes the edit loop and is required for the feature to deliver lasting value, but the UI rendering and gradient styling can be demonstrated independently with stubbed data.

**Independent Test**: Can be fully tested by editing multiple rows' times and the announcement text, clicking Save, refreshing the page, re-selecting the restaurant, and confirming all edited values appear correctly.

**Acceptance Scenarios**:

1. **Given** the Work Schedule section is rendered, **When** the owner views the section footer, **Then** a dedicated "Save" button is present for the Work Schedule section, visually separate from the Restaurant Details Save button
2. **Given** the owner clicks Save with valid data, **When** all rows have either valid times or Is Day Off checked, **Then** all schedule entries and the announcement are persisted and a success confirmation is shown
3. **Given** the work schedule was previously saved, **When** the owner selects the same restaurant, **Then** each row's Open Time, Close Time, Is Day Off state, and the Announcement field are pre-populated with the stored values

---

### Edge Cases

- What happens when the owner marks all 7 days as "Is Day Off"? This is a valid state (e.g., temporary full closure). All time inputs are disabled; saving persists all entries with `isDayOff = true` and null times without error.
- What happens if Open Time equals Close Time? The system rejects this with a validation message: "Close Time must be after Open Time."
- What happens if a time field is left blank while Is Day Off is unchecked? Both Open Time and Close Time are optional per row; leaving both blank means no specified hours for that day and does not trigger a validation error.
- What if the Announcement exceeds a reasonable character limit? The text area enforces a maximum of 500 characters; a visible character counter is shown so the owner is aware of the limit before hitting it.
- What happens if the save call fails (network or server error)? The form retains the attempted values and a clear error toast is shown. No partial update is applied.
- What happens if the WorkSchedule has not yet been initialised for a restaurant? The backend auto-creates a default WorkSchedule with 7 entries when a restaurant is created; the frontend always receives a populated schedule and does not handle the null case.

## Requirements *(mandatory)*

### Functional Requirements

#### Section 3 — Rename and Two-Panel Layout

- **FR-001**: The third content section in the Manage tab MUST be renamed from "Reservations" to "Work Schedule"
- **FR-002**: The Work Schedule section MUST be divided horizontally into exactly two panels: a left panel containing the schedule grid, and a right panel containing the Announcement input
- **FR-003**: The right panel MUST fill the available horizontal space between the left panel and the section right edge, with no significant visible gap between the two panels
- **FR-004**: The right panel width MUST NOT exceed 40% of the total Work Schedule section width regardless of viewport width
- **FR-005**: Both panels MUST share the same height; the right panel MUST stretch to match the height of the left panel so both are visually flush at top and bottom

#### Left Panel — Schedule Grid

- **FR-006**: The left panel MUST display exactly 7 rows, one per day of the week, in order from Monday to Sunday
- **FR-007**: Each row MUST contain four cells in this column order: Day of Week (read-only label), Open Time (time input), Close Time (time input), Is Day Off (checkbox)
- **FR-008**: When Is Day Off is checked for a row, the Open Time and Close Time inputs in that row MUST be visually disabled and non-interactive for that row only; other rows MUST not be affected
- **FR-009**: The system MUST prevent saving a row where both Open Time and Close Time are set and Close Time is not strictly after Open Time; a descriptive per-row validation message MUST be shown near the offending row

#### Left Panel — Column Colour Wash (Chromatic Gradient)

- **FR-010**: The Day of Week column MUST have a background that is pure white on the far left and transitions continuously to full-intensity cyan (sky blue, approximately #00BFFF) at the column's right edge, so its right border visually merges into the Open Time column's colour
- **FR-011**: The Open Time column MUST have a symmetric background: full-intensity cyan at its horizontal centre, fading toward white at both the left and right edges; the left edge connects into the Day of Week column's right edge and the right edge connects into the Close Time column's left edge
- **FR-012**: The Close Time column MUST have a symmetric background: full-intensity warm amber (approximately #FF8C00) at its horizontal centre, fading toward white at both edges; the left edge connects into the Open Time column's right edge and the right edge connects into the Is Day Off column's left edge
- **FR-013**: The Is Day Off column MUST have a background: pure white or near-white at its left edge (connecting to Close Time) transitioning to full-intensity violet (approximately #8B00FF) at its centre; the right edge MUST NOT fade gently — it MUST end dramatically, such as an abrupt cut to transparent/dark or a sharp intensification of the violet that signals a definitive boundary
- **FR-014**: All three column colours MUST be visually vivid and high-energy; muted, washed-out, or pastel variants are not acceptable; the gradient effect MUST be applied consistently across all 7 rows so the chromatic flow appears as a single continuous colour band spanning the full grid width

#### Right Panel — Announcement

- **FR-015**: The right panel MUST contain a single multiline text input labelled "Announcement"
- **FR-016**: The Announcement input MUST expand to fill the full height of the right panel; there MUST be no unused vertical space inside the panel below the input
- **FR-017**: The Announcement input MUST enforce a maximum of 500 characters; a character counter (remaining or used/total) MUST be visible at all times within the panel

#### Data — WorkSchedule Entity and Persistence

- **FR-018**: The `WorkSchedule` domain class MUST be extended with a nullable `Announcement` string property
- **FR-019**: The `WorkScheduleDto` (read model) MUST expose the `Announcement` property so the frontend can display the saved announcement value
- **FR-020**: The Work Schedule save action MUST persist all 7 schedule entries (day of week, open time, close time, is day off) and the Announcement value together in a single operation
- **FR-021**: The Work Schedule section MUST have its own dedicated Save button, independent of the Restaurant Details section Save button; the two Save actions do not interfere with each other

### Key Entities

- **WorkSchedule**: Belongs to a Restaurant. Attributes: Id, RestaurantId, Announcement (string, nullable, max 500 chars), Entries (list of WorkScheduleEntry)
- **WorkScheduleEntry**: A single day's schedule entry. Attributes: Id, WorkScheduleId, DayOfWeek, OpenTime (nullable TimeOnly), CloseTime (nullable TimeOnly), IsDayOff (bool)

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An owner can view and understand the full weekly work schedule at a glance — the chromatic column gradients and clear day labels make the grid self-explanatory without any onboarding or instructions
- **SC-002**: An owner can update times, mark days off, add an announcement, and save the complete work schedule without leaving Section 3 of the Manage tab
- **SC-003**: After saving, re-selecting the same restaurant immediately pre-populates all schedule row values and the announcement text with zero missing or stale data fields
- **SC-004**: The Announcement panel never exceeds 40% of the section width at any typical desktop viewport, and both panels remain visually flush in height with no noticeable gap between them
- **SC-005**: Attempting to save an invalid time range (Close Time at or before Open Time) is blocked with a clear inline message; the owner can identify the conflicting row without inspecting every row manually

## Assumptions

- The backend already auto-creates a `WorkSchedule` record with 7 default entries (all `isDayOff = false`, null times) when a restaurant is first created; the frontend always receives a fully populated schedule and does not need to handle a null or missing schedule
- Both Open Time and Close Time are optional per row; leaving both blank while Is Day Off is unchecked is valid (implies no set hours for that day) and does not trigger a validation error
- The Announcement field is optional; blank is a valid value and saves without error
- The Work Schedule save action uses the existing or a new `PUT /restaurants/{id}/work-schedule` endpoint; the exact endpoint shape and DTO design are deferred to the planning phase
- The colour references — cyan (#00BFFF), warm amber (#FF8C00), violet (#8B00FF) — are directional and may be fine-tuned during implementation to maximise visual vibrancy, as long as the colour-per-column logic is preserved (blue = active/opening, amber = closing/evening, violet = rest/off)
- The "dramatic" right-edge treatment on the Is Day Off column may be implemented as a hard clip, a sharp darkening of the violet, or a reverse burst — the precise rendering is left to implementation discretion provided it reads clearly as a deliberate boundary rather than a natural fade
