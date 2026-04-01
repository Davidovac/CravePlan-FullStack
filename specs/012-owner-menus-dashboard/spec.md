# Feature Specification: Owner Panel — Menus Section Dashboard

**Feature Branch**: `012-owner-menus-dashboard`  
**Created**: 2026-04-01  
**Status**: Draft  
**Input**: User description: "For the menus section, it should be like little dashboard with having menu names as vertical dashboard tabs, on the left. There should initially only be one tab with '+' sign which, after saving, would get the name of that menu and new tab with '+' sign would appear (if owner's plan allows him to make another menu) under it. Saving should be automatic after a second of no typing, also owner should stay on that menu tab upon saving. After naming and menu is saved, above, one more dashboard should appear, but this time horizontal one, containing MenuSections. Upon appearing, three default tabs should appear: 'Photos', 'Main', '+'. Main is just a default first section's name and its content should contain the section name field and rows, each row: menu-item(name, price) and '+ add photo' thinner button. When owner adds a MenuItem image it saves as DishImage(url, fileName, uploadedAt) and joins with Menu and MenuItem into one join table: 'DishImageAssignment'(additional property: int order - doesnt have UI feature for changing order for now). Photos' content should contain almost the same images row as details -> images section without the 'add image' button, but with MenuItem names under the images. Images should be pulled with Menu fk over the join table(which means all menu images). For '+' tab when clicked: the same principle stands as menu's dashboard '+'(so adding a new section) and its content will be the same as Main's(so normal menu section). Only one section can be 'Photos'! Main-like(with menu-items) section tabs should be slidable inside of that row(cant move 'Photos' tab only which is always on first slot), basically owner could grab a tab and slide it past or before other tabs resulting in not just visual place rearrangement, but also impacting priority of section showing in the future restaurant page(user POV). To resolve that issue, MenuSections should receive new property PriorityNumber. To resolve photos section and its priority: dont create section types in backend, images will be pulled from join table as explained earlier and only PhotosPriority(bool) property should be added in the Menu class. PhotosPriority bool should have a check input under photos row inside the content and it shouldnt impact priorityNumber value of MenuSections. Also to resolve Menu renaming since i dont want to mix name fields from Menu and MenuSection in one content component: When menu tab is clicked only it's name field is shown until owner clicks a section tab. Saving inside whole Menus Section: Everything is autosaved after 1 second, only 'Main' section not since you can have multiple items in it - so it is the only component that needs a save button."

## User Scenarios & Testing *(mandatory)*

### User Story 1 — Create and Name the First Menu (Priority: P1)

An owner opens the Manage tab of their restaurant and navigates to the Menus section. The vertical left tab bar shows a single "+" tab. The owner clicks it, sees a name field in the content area, types a name (e.g., "Lunch"), and after one second of no typing the menu is auto-saved. The "+" tab transforms into a tab labelled "Lunch" and, if the owner's plan allows it, a new "+" tab appears below.

**Why this priority**: No menu sections or items can be managed until at least one named menu exists. This is the entry point for the entire Menus feature.

**Independent Test**: Navigate to Manage → Menus. Confirm a single "+" tab. Click it, type "Lunch", wait 1 second. Confirm the tab updates to "Lunch", a new "+" tab appears below, and a page reload still shows "Lunch".

**Acceptance Scenarios**:

1. **Given** the Menus section loads with no existing menus, **When** the vertical tab bar renders, **Then** only a single "+" tab is visible
2. **Given** the "+" tab is clicked and the name field is shown, **When** the owner types a name and stops for 1 second, **Then** the menu is auto-saved without any button click required
3. **Given** the menu has been auto-saved, **When** the tab bar updates, **Then** the "+" tab is replaced by a tab showing the saved menu name and a fresh "+" appears below it
4. **Given** a menu is saved and the owner's plan does not allow additional menus, **When** the tab bar updates, **Then** no new "+" tab appears
5. **Given** a menu auto-save completes, **When** the view updates, **Then** the owner remains on the same menu tab (no unintended navigation)

---

### User Story 2 — Navigate a Saved Menu and View Its Name Field (Priority: P2)

An owner with one or more saved menus clicks a menu tab. The content area shows only that menu's name field and the horizontal section tabs appear above. No section content is loaded yet. The owner can rename the menu by editing the field; the new name auto-saves after 1 second.

**Why this priority**: Each menu must be individually addressable before its sections can be managed. Showing only the name field at this stage prevents confusion between menu and section name inputs.

**Independent Test**: Click a saved menu tab. Confirm only a name field appears in the content area (no section content). Confirm the horizontal section tab bar is visible above. Change the name, wait 1 second, confirm the tab and field reflect the new name.

**Acceptance Scenarios**:

1. **Given** the owner clicks a saved menu tab, **When** the content area renders, **Then** only the menu's name field is shown (no section name field, no item rows)
2. **Given** a saved menu tab is selected, **When** the horizontal section bar renders, **Then** it shows all existing section tabs for that menu plus a "+" tab
3. **Given** the menu name field is visible, **When** the owner edits the name and stops typing for 1 second, **Then** the updated name is auto-saved and the menu tab label reflects it
4. **Given** a saved menu tab is clicked and no section tab has been clicked yet, **Then** the content area does not display any section content

---

### User Story 3 — Manage Menu-Item Section Content (Priority: P3)

An owner selects a saved menu tab then clicks a section tab (e.g., "Main"). The content area replaces the menu name field with the section's content: an editable section name field at the top, a list of item rows each containing a name field, a price field, and a thin "+ add photo" button, and a Save button at the bottom. The section name auto-saves after 1 second. Item row changes (name, price) are persisted only when the Save button is clicked.

**Why this priority**: Adding and editing menu items is the primary task owners perform in this area and the core value the Menus feature delivers.

**Independent Test**: Click "Main" on a saved menu. Confirm section name field, item rows, and Save button are present. Edit the section name, wait 1 second — confirm tab label updates. Add an item, click Save — confirm item persists on reload.

**Acceptance Scenarios**:

1. **Given** a section tab is clicked, **When** the content renders, **Then** the menu name field is no longer visible and the section's content is shown instead
2. **Given** a menu-item section is shown, **When** the content renders, **Then** a section name field, at least one item row (name, price, "+ add photo"), and a Save button are displayed
3. **Given** the section name field is edited and the owner stops for 1 second, **Then** the new section name is auto-saved and the section tab label updates
4. **Given** the owner edits item row values and clicks the Save button, **Then** all pending item row changes are persisted
5. **Given** the owner edits item row values but does not click Save, **Then** no item data is persisted (changes remain unsaved until Save is explicitly clicked)
6. **Given** the owner clicks "+ add photo" on an item row and selects a file, **When** upload completes, **Then** a DishImage record is created (url, fileName, uploadedAt) and a DishImageAssignment record links that image to the current Menu, the MenuItem, and a default Order value

---

### User Story 4 — Add New Sections via "+" Tab (Priority: P4)

An owner clicks the "+" section tab in the horizontal bar to add a new section. An input field and empty item rows appear (same layout as any menu-item section). After naming the section and letting 1 second pass, the section auto-saves, the "+" tab transform into the new section's named tab, and a fresh "+" appears to its right. Only one "Photos" virtual tab is allowed; new sections created via "+" are always menu-item sections.

**Why this priority**: Owners with multi-course or thematic menus need more than one section. This is the mechanism for growing the menu structure.

**Independent Test**: On a saved menu, click "+". Type a section name "Starters". Wait 1 second. Confirm tab updates to "Starters" and new "+" appears. Confirm "Photos" tab remains in position 1.

**Acceptance Scenarios**:

1. **Given** the "+" section tab is clicked, **When** the content renders, **Then** a section name field and empty item rows appear (identical to the Main section layout)
2. **Given** a new section name is typed and 1 second passes, **Then** the section is auto-saved, the "+" tab becomes the new section's named tab, and a fresh "+" appears to its right
3. **Given** any number of sections exist, **When** tabs render, **Then** the "Photos" tab is always in the first (leftmost) slot and all other tabs follow it

---

### User Story 5 — Reorder Sections by Drag (Priority: P5)

An owner drags a section tab (any tab except "Photos") left or right to a new position among the other section tabs. On release, tabs visually settle in the new order and all affected MenuSection `PriorityNumber` values are updated and saved automatically. The new section order determines how sections appear on the public restaurant page.

**Why this priority**: Section ordering communicates the restaurant's intended menu structure to guests. Drag-to-reorder is the established interaction pattern for this use case.

**Independent Test**: Create at least three sections. Drag the last one to second position. Confirm the visual order changes. Reload and confirm the order is persisted. Confirm "Photos" did not move.

**Acceptance Scenarios**:

1. **Given** two or more non-Photos section tabs exist, **When** the owner drags a tab to a new position, **Then** the tab snaps to the new slot in the horizontal bar
2. **Given** a drag-and-drop reorder completes, **When** the drop is released, **Then** the `PriorityNumber` values of all affected MenuSections are updated and auto-saved
3. **Given** the owner tries to drag a tab into the first slot (where "Photos" lives), **Then** the drag is rejected and "Photos" stays in position 1
4. **Given** the owner tries to drag the "Photos" tab, **Then** the drag interaction is disabled for that tab

---

### User Story 6 — View the Photos Section (Priority: P6)

An owner clicks the "Photos" tab. The content shows a scrollable horizontal gallery of all images linked to any menu item in this menu, derived from DishImageAssignment records for the menu's FK — even images added on different sections. Each image tile displays the associated MenuItem's name below it. No "Add Image" control is present. A "Photos Priority" checkbox is shown; checking it sets the menu's `PhotosPriority` flag to true and auto-saves.

**Why this priority**: The Photos gallery provides a consolidated view of all uploaded item images and the PhotosPriority flag controls public page presentation. Both are useful but secondary to item management.

**Independent Test**: Add images to items in at least two sections. Click "Photos". Confirm images from both sections appear in one gallery. Confirm MenuItem names show under each image. Confirm no "Add Image" button exists. Check the checkbox, reload — confirm PhotosPriority is true.

**Acceptance Scenarios**:

1. **Given** the owner clicks the "Photos" tab, **When** the content renders, **Then** all DishImages linked to this menu via DishImageAssignment (Menu FK) are shown in a scrollable horizontal gallery
2. **Given** the gallery renders, **When** an image tile displays, **Then** the associated MenuItem's name is shown below the image
3. **Given** the Photos section renders, **Then** no "Add Image" button or upload control is visible
4. **Given** the "Photos Priority" checkbox is present, **When** the owner checks it, **Then** the Menu's `PhotosPriority` property is set to true and auto-saved
5. **Given** `PhotosPriority` is toggled, **When** the change saves, **Then** no `PriorityNumber` value on any MenuSection is modified

---

### User Story 7 — Plan-Gated Menu Count (Priority: P7)

The number of menus visible in the vertical tab bar is bounded by the owner's subscription plan. The "+" tab only appears when the current menu count is below the plan's limit. When the limit is reached, no "+" tab is rendered.

**Why this priority**: Plan enforcement is a business requirement that protects subscription tiers, but it is a constraint rather than a user-facing feature.

**Independent Test**: Set plan limit to 1. Create one menu. Confirm no "+" tab appears. Increase limit to 2. Confirm "+" tab re-appears.

**Acceptance Scenarios**:

1. **Given** the owner's menu count equals their plan limit, **When** the vertical tab bar renders, **Then** no "+" tab is displayed
2. **Given** the owner's menu count is below the plan limit, **When** a menu is saved, **Then** a "+" tab appears below the last saved menu tab

---

### Edge Cases

- What if a menu auto-save fails (network error)? The name field must show an error indicator; the owner's input is retained in the field so they can retry.
- What if a menu name or section name is left blank? Auto-save must not fire on an empty name field; the field remains in an editable state.
- What if a section name is not unique within a menu? Validation should indicate the name conflict before saving.
- What if the owner opens the "+" tab but never types a name? No new menu or section record is created; the UI remains in unsaved state without side effects.
- What if all saved section tabs (except Photos) are removed in a future deletion flow? The content area returns to showing only the menu name field.
- What if an image upload for a menu item fails? No DishImage or DishImageAssignment records are created; an inline error is shown on the affected item row.
- What if a menu item that has images is deleted? The corresponding DishImageAssignment records must also be removed to avoid orphaned data in the Photos gallery.
- What if the owner has no images in any section of a menu? The Photos gallery is empty but the section is still accessible.

## Requirements *(mandatory)*

### Functional Requirements

#### Vertical Menu Tabs

- **FR-001**: The Menus section MUST display a vertical left tab bar listing one tab per saved menu for the currently selected restaurant
- **FR-002**: When no menus exist, the tab bar MUST display a single "+" tab
- **FR-003**: Clicking the "+" tab MUST show a name input field in the content area
- **FR-004**: The menu name field MUST auto-save after 1 second of typing inactivity; on save, the "+" tab MUST become a named tab and a new "+" tab MUST appear below it subject to plan limits
- **FR-005**: After a menu name auto-saves, the owner MUST remain on the same tab with no navigation change
- **FR-006**: The "+" tab MUST NOT appear if the owner's plan limit for menus has been reached
- **FR-007**: Clicking a saved menu tab MUST display only that menu's name field in the content area

#### Horizontal Section Tabs

- **FR-008**: When a saved menu tab is selected, a horizontal section tab bar MUST appear above the content area
- **FR-009**: When a menu is first saved, the horizontal bar MUST initialize with three tabs: "Photos" (fixed, position 1), "Main" (default first section name), "+"
- **FR-010**: Clicking a section tab MUST replace the menu name field in the content area with that section's content
- **FR-011**: Clicking the "+" section tab MUST activate a new section name field and empty item rows in the content area
- **FR-012**: The "Photos" tab MUST always occupy the first slot; it MUST NOT be draggable or movable
- **FR-013**: All section tabs except "Photos" MUST be drag-reorderable within the horizontal bar; on drop, `PriorityNumber` values for all affected MenuSections MUST be recalculated and auto-saved
- **FR-014**: Only one "Photos" tab MAY exist per menu; the "+" section tab MUST only create menu-item sections
- **FR-015**: After naming a new section and 1 second of inactivity, the section MUST auto-save; the "+" tab becomes the new section's named tab and a fresh "+" appears to its right

#### Menu-Item Section Content

- **FR-016**: A menu-item section's content MUST show: a section name field at the top, a list of item rows below, and a Save button
- **FR-017**: Each item row MUST contain: a menu item name field, a price field, and a "+ add photo" button styled visually thinner/smaller than primary action buttons
- **FR-018**: The section name field MUST auto-save after 1 second of inactivity and update the section tab label
- **FR-019**: Item row changes (name, price) MUST NOT auto-save; they MUST be persisted only when the Save button is explicitly clicked
- **FR-020**: Clicking "+ add photo" on an item row MUST trigger file selection; on successful upload, a `DishImage` record MUST be created with properties: `Url`, `FileName`, `UploadedAt`
- **FR-021**: On successful image upload, a `DishImageAssignment` record MUST be created with FKs to the current Menu, the MenuItem, and the DishImage, plus a default integer `Order` value

#### Photos Section Content

- **FR-022**: The Photos section content MUST display a scrollable horizontal image gallery of all DishImages linked to the current menu via DishImageAssignment queried by Menu FK — spanning all sections
- **FR-023**: Each image tile in the gallery MUST display the associated MenuItem's name below the image
- **FR-024**: The Photos section MUST NOT display any "Add Image" button or image upload control
- **FR-025**: The Photos section content MUST include a "Photos Priority" checkbox; checking it MUST set the Menu's `PhotosPriority` property to true and auto-save within 1 second
- **FR-026**: Toggling `PhotosPriority` MUST NOT modify `PriorityNumber` on any MenuSection

#### Data Model Extensions

- **FR-027**: The `MenuSection` entity MUST have a `PriorityNumber` (integer) property governing section display order on the public restaurant page
- **FR-028**: The `Menu` entity MUST have a `PhotosPriority` (bool) property
- **FR-029**: A `DishImage` entity MUST exist with properties: `Url` (string), `FileName` (string), `UploadedAt` (datetime)
- **FR-030**: A `DishImageAssignment` join entity MUST exist with FKs to `Menu`, `MenuItem`, and `DishImage`, plus an `Order` (integer) property; `Order` has no UI management in this iteration

### Key Entities

- **Menu**: A named menu belonging to a restaurant. Extended with `PhotosPriority` (bool) — when true, the Photos gallery is displayed before ordered sections on the restaurant public page.
- **MenuSection**: A named, orderable section within a menu. Extended with `PriorityNumber` (int) — governs section display order. Only menu-item sections are represented as MenuSection entities; Photos is not a stored section type.
- **MenuItem**: A named item with a price within a MenuSection.
- **DishImage**: An uploaded image associated with a menu item. Properties: `Url`, `FileName`, `UploadedAt`.
- **DishImageAssignment**: A join entity linking a Menu, a MenuItem, and a DishImage. Additional property: `Order` (int) reserved for future drag-to-reorder support.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An owner can create a named menu without clicking a save button; the menu is persisted within 2 seconds of the owner stopping typing
- **SC-002**: An owner can build a complete menu with at least two sections and five items per section within 10 minutes of first opening the Menus section
- **SC-003**: Section reordering via drag is reflected in the public restaurant page display order with zero additional save steps required by the owner
- **SC-004**: The Photos gallery correctly surfaces 100% of DishImages linked to a menu via DishImageAssignment — including images added across multiple sections
- **SC-005**: No item row data (name, price) is lost to accidental auto-save; the explicit Save button is the sole trigger for persisting item changes
- **SC-006**: PhotosPriority state survives page reloads and is correctly applied when the public restaurant page determines section display order

## Assumptions

- The owner panel Manage tab already contains an empty Menus section placeholder (as specified in feature 011); this feature replaces that empty space.
- `Menu`, `MenuSection`, and `MenuItem` entities already exist in the backend domain; this feature extends them with new properties and introduces two new entities (`DishImage`, `DishImageAssignment`).
- The owner's subscription plan already exposes a maximum menu count accessible by the frontend to gate the "+" tab visibility.
- Image upload for menu items follows the same mechanism already used for restaurant images in the details section.
- `DishImageAssignment.Order` is assigned a default server-side value on creation; there is no UI to manage order in this iteration.
- Deleting menus, sections, or items is out of scope for this iteration.
- The drag-to-reorder gesture triggers an API call that updates all affected `PriorityNumber` values in one operation.

## Out of Scope

- Deleting menus, sections, or menu items
- Reordering images within the Photos gallery (DishImageAssignment.Order has no UI in this iteration)
- Public-facing restaurant page rendering logic (this feature only sets the data)
- The Reservations section of the Manage tab (remains empty)
