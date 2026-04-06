# Feature Specification: Owner Panel — Tables Section

**Feature Branch**: `015-owner-panel-tables`
**Created**: 2026-04-04
**Status**: Draft
**Input**: User description: "Make another section called Tables in owner panel -> manage tab, based on figma design. Form on left (select place, tables count, select seats count, smoking checkbox, regular times checkbox + time inputs). Right side shows table groups as accordion panels grouped by placement enum. Clicking a group card populates the form for edit."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Create a Batch of Tables via Form (Priority: P1)

An owner selects a restaurant in the Manage tab and scrolls to Section 4, "Tables." The left side displays a creation form. They select a placement (e.g., Terrace) from the "Select a place" dropdown, enter a tables count (e.g., 3), choose a seats configuration from the "Choose the seats count" dropdown (e.g., "5-6"), optionally check "Smoking area?", and decide whether these tables follow regular business hours via the "Regular times?" checkbox. When "Regular times?" is unchecked, two time inputs become enabled for custom open/close times. The owner clicks Save. Three table instances are created in the backend, each with an auto-generated code (e.g., `3-01`, `3-02`, `3-03` for Terrace at placement index 3), all sharing the same capacity and time configuration. After saving, a card for these tables immediately appears inside the Terrace accordion group in the right section.

**Why this priority**: Creating tables is the foundational action this section enables. Without it, nothing exists to view or edit. The right-hand view and edit workflows both depend on at least one batch of tables existing.

**Independent Test**: Can be fully tested by selecting any restaurant, filling out the form with a valid placement, count, and seats option, clicking Save, and verifying: the correct number of table records exist with the right codes, capacity values, smoking flag, and time configuration. Success is confirmed when the batch card appears in the right-side accordion.

**Acceptance Scenarios**:

1. **Given** an owner is on the Manage tab with a restaurant selected, **When** they view Section 4, **Then** the section label reads "SECTION 4" and the heading reads "Tables" in the primary orange accent color
2. **Given** the Tables section form is rendered, **When** the owner inspects it, **Then** it contains: a "Select a place" dropdown, a numeric "Enter the tables count" field, a "Choose the seats count" dropdown, a "Smoking area?" checkbox, a "Regular times?" checkbox (pre-checked by default), two time inputs, and a Save button
3. **Given** the "Regular times?" checkbox is checked (default), **When** the form renders, **Then** both custom time inputs are visually disabled and non-interactable
4. **Given** the "Regular times?" checkbox is unchecked, **When** its state changes, **Then** both time inputs become enabled and editable
5. **Given** the owner selects a single-number seats option (e.g., "4"), **When** the form is saved, **Then** MaxGuests is set to 4 and MinGuests remains null
6. **Given** the owner selects a range seats option (e.g., "6-8"), **When** the form is saved, **Then** MaxGuests is set to 8 and MinGuests is set to 6
7. **Given** the owner enters a tables count of 3 for Terrace (placement index 3) with no existing Terrace tables, **When** they Save, **Then** three table records are created with codes `3-01`, `3-02`, `3-03`
8. **Given** tables with codes `3-01` and `3-02` already exist under Terrace, **When** the owner creates 2 more Terrace tables, **Then** the new table codes are `3-03` and `3-04` (continuing the existing sequence, not restarting from `01`)
9. **Given** the owner submits a valid form, **When** Save completes successfully, **Then** the form resets to its default empty/unchecked state and the right section updates to show the new batch card

---

### User Story 2 - Browse Table Groups in Accordion View (Priority: P2)

An owner with tables added to their restaurant opens the Manage tab and views Section 4. The right panel displays a scrollable vertical list of table groups, one per placement type that has at least one assigned table. Each group header shows the placement name and a dropdown indicator. Clicking a collapsed group smoothly expands it to reveal table cards; if another group is already open, it collapses first before the clicked one opens. Each card within an expanded group shows the batch's table count, seat range, time (either "Regular times" or the actual start–end time), and smoking status. When no tables at all exist for the restaurant, the right panel displays an empty-state message at the same visual height as the left section.

**Why this priority**: The accordion view is the primary read surface for the Tables section. Without it, owners cannot see what tables exist, and the edit workflow (P3) has no entry point.

**Independent Test**: Can be fully tested by navigating to the Tables section with at least two placement groups each containing varying card configurations. Verify: only one group is expanded at a time, animation is smooth and quick, and each card correctly reflects its batch's properties. The empty-state height parity can be tested independently with a fresh restaurant with no tables.

**Acceptance Scenarios**:

1. **Given** no tables exist for the selected restaurant, **When** the right section renders, **Then** it shows an empty-state description (e.g., "No table groups yet") and its minimum height visually matches the height of the left form section
2. **Given** tables exist for at least one placement, **When** the right section renders, **Then** exactly one accordion group header appears per placement that has at least one table — placements with zero tables are not shown
3. **Given** a table group is in its default collapsed state, **When** the owner views the group header, **Then** it displays the placement name and a dropdown indicator (chevron or equivalent), and the top-left corner of the group container has a visible border-radius
4. **Given** a collapsed group is clicked with no other group expanded, **When** the click registers, **Then** the group smoothly expands to reveal its table cards with a quick, fluid animation
5. **Given** Group A is already expanded and the owner clicks Group B, **When** the click registers, **Then** Group A collapses with animation first and then Group B expands with animation — the two transitions do not overlap simultaneously
6. **Given** a group is expanded, **When** the owner views its cards, **Then** each card shows: a table count label (e.g., "Tables: 3"), a seats label (e.g., "Seats: 5-6"), a time descriptor ("Regular times" or an actual time range), and a smoking/non-smoking indicator
7. **Given** a group's expanded cards overflow the current right-section height, **When** the expansion completes, **Then** the right section and the Tables section container grow in height to display all cards without clipping

---

### User Story 3 - Edit an Existing Table Batch via Card Click (Priority: P3)

An owner selects a restaurant with existing tables. They expand a placement group and click one of the batch cards. The form on the left immediately populates with that batch's values: placement selected, tables count shown, seats option matching stored config, smoking checkbox set, and Regular times toggled appropriately with time values pre-filled if custom. The owner modifies values — for example, increases the count from 3 to 5 — and clicks Save. The system creates 2 additional table records for that batch (codes `3-04`, `3-05`), updating all shared properties on the existing records. If the count were instead reduced from 3 to 2, the table with the highest code (`3-03`) would be deleted, leaving `3-01` and `3-02`.

**Why this priority**: Edit capability completes the management lifecycle. Owners need to adjust configurations as the restaurant evolves. This story depends on the form (P1) and accordion view (P2) being functional.

**Independent Test**: Can be fully tested by clicking a known card, modifying the count, saving, and verifying: correct record count, correct code sequence, no duplicates, and deletion of the highest-numbered records when reducing count. Can be seeded with test data to test independently of creation.

**Acceptance Scenarios**:

1. **Given** the owner clicks a table batch card, **When** the form populates, **Then** all form fields (placement, count, seats option, smoking, regular-times state, and time inputs if applicable) reflect the exact stored values of the batch
2. **Given** the form is pre-populated from a card click, **When** the owner changes only the seats option and clicks Save, **Then** all tables in the batch are updated to the new capacity values; no records are added or deleted
3. **Given** a batch of 3 tables exists for Patio, **When** the owner increases the count to 5 and saves, **Then** 2 new Patio table records are created with codes continuing the existing sequence for that placement
4. **Given** a batch of 4 tables exists for Terrace, **When** the owner reduces the count to 2 and saves, **Then** the 2 records with the highest sequence numbers in that batch are deleted; the remaining 2 are updated if any properties changed
5. **Given** the form is in edit mode, **When** the owner changes the placement to a different value and saves, **Then** the original records are deleted from the old placement and new records with freshly generated codes are created under the new placement
6. **Given** the owner clicks Save with an unchanged count and identical properties, **When** the save completes, **Then** no duplicate records are created and the existing records remain intact

---

### Edge Cases

- What happens when the owner enters a tables count of 0 or leaves it empty? The field shows a validation error ("Must be at least 1") and Save is prevented.
- What happens when no placement is selected? The "Select a place" dropdown is required; Save is blocked and the field is highlighted with a validation message.
- What happens when "Regular times?" is unchecked but one or both time inputs are left blank? Both time fields are required when Regular times is off; the form shows inline validation and prevents saving.
- What happens when the custom start time equals or is later than the end time? A validation message is shown ("End time must be after start time") and saving is prevented.
- What happens when the owner submits the form with all required fields empty? All required fields show validation errors simultaneously; no request is sent to the backend.
- What happens when the owner attempts to create tables beyond their plan's resource limit? The backend returns an error and the owner sees a clear message explaining the plan constraint; no partial creation occurs.
- What happens when two batches under the same placement share the exact same configuration (seats, smoking, times)? They appear as two separate cards in the group, each with its own count. Clicking each card loads that respective batch into the form independently.
- What happens when a restaurant is switched mid-edit (owner selects a different sidebar card)? The form clears and the accordion reloads for the newly selected restaurant; any unsaved edits are discarded.
- What happens if expanding a large group causes the section to be very tall on a small viewport? The Tables section grows naturally and is scrollable as part of the overall manage tab page scroll; no internal scroll is added to the section itself.

## Requirements *(mandatory)*

### Functional Requirements

#### Section Layout

- **FR-001**: Section 4 of the Manage tab MUST be titled "Tables"; the section MUST display a small "SECTION 4" label and a "Tables" heading in the primary orange accent color, matching the heading style of other numbered sections in the Manage tab
- **FR-002**: The Tables section MUST be divided into exactly two horizontal panels: a left panel containing the table creation/edit form, and a right panel displaying the table groups accordion view
- **FR-003**: The top border of the form panel's heading container MUST be visually aligned with the top outer border of the right panel container — the exact horizontal distance between the Tables section outer border and the left panel, and the gap between left and right panels, is the implementer's layout decision based on proportional balance
- **FR-004**: When no tables exist for the selected restaurant, the right panel MUST render at the same minimum height as the left form panel
- **FR-005**: When accordion groups expand and their cards increase the right panel's height beyond the left panel's height, the right panel and the entire Tables section container MUST grow to accommodate all visible content; no overflow clipping is permitted

#### Left Panel — Form

- **FR-006**: The form MUST contain a "Select a place" dropdown populated with all TablePlacement enum values defined in the domain (e.g., Indoor, Bar, Terrace, Patio, Lounge, Rooftop, and any additional values)
- **FR-007**: The form MUST contain a numeric input labelled "Enter the tables count" accepting only positive integers (minimum: 1); decimal or zero values are rejected with inline validation
- **FR-008**: The form MUST contain a "Choose the seats count" dropdown with exactly these options in order: "1", "2", "3", "4", "5-6", "6-7", "6-8", "7-8", "8-10", "10-12"
- **FR-009**: When a single-number option is selected from the seats dropdown, the system MUST derive MaxGuests as that number and leave MinGuests as null
- **FR-010**: When a range option (e.g., "6-8") is selected, the system MUST derive MaxGuests as the higher number and MinGuests as the lower number
- **FR-011**: The form MUST contain a "Smoking area?" checkbox defaulting to unchecked
- **FR-012**: The form MUST contain a "Regular times?" checkbox defaulting to checked (true)
- **FR-013**: When "Regular times?" is checked, both time inputs MUST be visually disabled (dimmed or greyed out) and non-interactable; their values are ignored on save
- **FR-014**: When "Regular times?" is unchecked, both time inputs MUST become enabled and are required before saving; attempting to save with one or both blank MUST trigger inline validation
- **FR-015**: Custom start time MUST be strictly earlier than end time; equal or inverted times MUST fail validation with a clear message
- **FR-016**: The form MUST have a Save button styled consistently with other primary Save buttons in the Manage tab (orange/amber filled style)
- **FR-017**: The form's heading label and/or field labels MUST use a visually distinct style — a nuance of warm gray, orange, or a combination — to create clear visual hierarchy above standard body text; the exact shade is the implementer's creative decision

#### Table Creation & Code Generation

- **FR-018**: On a valid Save (create mode), the system MUST persist exactly N table records (N = tables count input value) all sharing the same Placement, MinGuests, MaxGuests, SmokingArea, and time configuration (isRegularTimes flag, and ReservableFrom/ReservableTo when applicable)
- **FR-019**: Each created table MUST receive an auto-generated code following the format `{placementEnumIndex}-{twoDigitPaddedSequentialNumber}` (e.g., index 2 with count 3 → `2-01`, `2-02`, `2-03`)
- **FR-020**: The sequential number for a given placement MUST begin from the next integer after the highest existing code number for that placement — it MUST NOT restart at `01` if tables for that placement already exist
- **FR-021**: After a successful create save, the form MUST reset to its default state (dropdowns cleared, count empty, checkboxes at defaults, time inputs disabled)

#### Right Panel — Accordion Groups

- **FR-022**: The right panel MUST render one accordion group per TablePlacement that has at least one table record for the selected restaurant; placements with zero tables MUST NOT appear in the list
- **FR-023**: When the selected restaurant has no tables, the right panel MUST display a descriptive empty-state message (e.g., "No table groups yet") instead of an accordion list
- **FR-024**: Each accordion group container background MUST use a distinct accent color that is the implementer's creative choice, intentionally different from existing primary, neutral, and secondary colors already present in the owner panel; the color MUST feel cohesive with the overall design
- **FR-025**: Each accordion group header MUST show the placement name and a downward-pointing indicator icon (chevron, triangle, or equivalent) that suggests the group is expandable/collapsible
- **FR-026**: The top-left corner of each accordion group container MUST have a rounded border-radius in both collapsed and expanded states
- **FR-027**: All groups start in the collapsed state; a group expands its card list when its header is clicked
- **FR-028**: At most one accordion group can be in the expanded state at any time
- **FR-029**: When the owner clicks a collapsed group while another group is expanded, the currently expanded group MUST begin its collapse animation before the clicked group begins its expand animation — the two transitions MUST NOT play simultaneously
- **FR-030**: All accordion expand and collapse transitions MUST use smooth CSS animation completing in under 350 milliseconds

#### Table Batch Cards

- **FR-031**: Each card within an expanded accordion group MUST display all four of the following:
  - The count of table records in the batch (e.g., "Tables: 3")
  - The seats configuration (e.g., "Seats: 5-6" or "Seats: 2")
  - The time descriptor: "Regular times" when the batch uses regular schedule hours, or the formatted time range (e.g., "16:00 – 22:00") when custom hours apply
  - A clear smoking/non-smoking indicator (label or icon)
- **FR-032**: Cards MUST have rounded corners; the radius is the implementer's choice but MUST be consistent with the overall rounded-corner approach used in the section

#### Edit Mode via Card Click

- **FR-033**: When the owner clicks a card, the left form MUST immediately populate with all of the batch's stored values: placement, count, seats option, smoking checkbox state, Regular times checkbox state, and time input values if applicable
- **FR-034**: On Save in edit mode with an unchanged count and identical properties, the system MUST issue an update without creating duplicates or altering record count
- **FR-035**: On Save in edit mode with a count GREATER than the original, the system MUST create the difference as new table records with codes continuing the highest existing sequence number for that placement
- **FR-036**: On Save in edit mode with a count LESS than the original, the system MUST delete the difference starting from the table records in the batch that have the highest sequence numbers (highest-numbered codes deleted first)
- **FR-037**: On Save in edit mode with a changed placement, the system MUST delete all original records under the old placement for that batch and create new records under the new placement with freshly generated codes
- **FR-038**: At no point during an edit save MUST the system create more records than the new desired count for a batch; duplicate prevention is mandatory

#### Visual & Interaction Design

- **FR-039**: Input fields and cards MUST use rounded corners; the specific radius values are the implementer's choice and SHOULD complement or be consistent with existing owner panel components
- **FR-040**: Box shadows on cards, group containers, and/or the panel containers SHOULD be applied at the implementer's discretion to add appropriate depth and complement the owner panel's design language

### Key Entities

- **Table** (existing from spec-007): A physical seating unit within a Restaurant. Attributes relevant to this feature: `MaxGuests` (int), `MinGuests` (int, nullable), `Placement` (TablePlacement enum), `SmokingArea` (bool), `ReservableFrom` (time, nullable), `ReservableTo` (time, nullable), `Code` (auto-generated string). No new entity is introduced; this feature provides the UI layer for managing existing Table records.
- **TablePlacement** (existing enum from spec-007): Defines seating area types (Indoor, Bar, Terrace, Patio, Lounge, Rooftop, and at least two others). The enum's zero-based integer index is the first segment of a table's auto-generated code.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An owner can create a batch of tables from form open to batch card appearing in the accordion in under 60 seconds
- **SC-002**: Accordion expand and collapse animations complete within 350 milliseconds in all cases, keeping the interaction feeling immediate
- **SC-003**: Clicking a table batch card populates all five form fields with 100% accurate values — no field discrepancy requiring manual correction before editing
- **SC-004**: When reducing a batch count and saving, zero extra records remain above the requested count; when increasing, the exact requested number of additional records are created with no gaps in the code sequence
- **SC-005**: The right panel empty-state visually matches the left form panel height across all common viewport sizes when no tables exist, maintaining layout balance
- **SC-006**: The "Regular times?" toggle controls time input accessibility in 100% of interactions — time inputs are never editable when Regular times is on, and always editable when it is off

## Assumptions

- The TablePlacement enum and the Table entity (Code, MinGuests, MaxGuests, SmokingArea, ReservableFrom, ReservableTo) already exist in the domain from spec-007 and require no new domain-level model changes.
- The enum's integer index used for code generation matches the zero-based position of the enum member as defined in the backend codebase.
- The auto-generated code format `{placementEnumIndex}-{twoDigitPaddedSequentialNumber}` is the convention established in spec-007 (e.g., `0-01`, `1-02`).
- A "table batch" is not a separate database entity. The frontend groups tables by placement + MinGuests + MaxGuests + SmokingArea + ReservableFrom + ReservableTo to derive a card. Tables sharing all these values and belonging to the same creation event form one logical batch.
- Backend endpoints for creating, bulk-updating, partially deleting, and listing tables by restaurant are either already authored or will be added as part of this feature's implementation; this spec does not prescribe specific API route designs.
- Time inputs use 24-hour format; display formatting (e.g., "16:00 – 22:00") is handled by the frontend.
- The accordion is scoped to the currently selected restaurant; switching restaurants resets and reloads the accordion.
- No pagination is needed for accordion cards; the number of distinct table configurations per restaurant is expected to be small enough to render entirely without paging.
- "Regular times" means the table is available within the restaurant's WorkSchedule hours with no additional restriction; custom times map to ReservableFrom and ReservableTo.
- The Figma design proportions and exact pixel dimensions are non-binding; layouts and dimensions are determined by what looks proportionally balanced given actual component sizes.
