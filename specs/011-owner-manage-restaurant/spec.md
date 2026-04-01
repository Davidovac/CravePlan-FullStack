# Feature Specification: Owner Panel — Manage Tab Restaurant UI

**Feature Branch**: `011-owner-manage-restaurant`  
**Created**: 2026-03-31  
**Status**: Draft  
**Input**: User description: "Owner panel's Manage tab should have a right vertical sidebar section with small restaurant cards, if owner has any, that he can click and edit in the content section, and above them a button for new restaurant creation. Make these cards satisfying to hover/click at with gradient colors. Cards should consist of small thumbnail to the side (full card content height), name (as a heading) and address (address and city). Manage tab content should have 3 vertical sections. First section should be all restaurant's details, pictures and address. Second section should be menus section. Third section should be reservations. First section will have its own save button. First section structure: the first part is an images row and should, on the right side of the row, contain one gray and borderRadius styled rectangular with a gray plus sign on it, that has the same shape as potential images and it always stays there. Obviously it will serve as Add Image button/functionality. Images should just appear to its right in the same shape and that images row should have a slider with slider buttons being disabled if no need for them. Owner should be able to pick one of those images for thumbnail. Next part under images should be all details (including address). For IsPublish and ReservationEnabled bool properties implement switch toggle slider elements. Last part should be tags. Owner should be able to pick a tag type and next to it would either be a multi select (with search) component or text input, depending on whether its custom tag or any other. Under that row should be a row containing those added, simple but nice-looking, tag pairs. Make them place side to side, next to each other, and then go into another row (flex-wrap like effect). Every button that has similar functionality and color should be same height. Similar buttons and inputs shouldn't grow in height more than they are meant to have. Leave menus and reservations sections empty for now."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Browse and Select Restaurant from Sidebar (Priority: P1)

An owner with at least one restaurant navigates to the Owner Panel Manage tab. The right sidebar displays all their restaurants as small cards with gradient hover/click effects. Each card shows a thumbnail (full card height), the restaurant name as a heading, and the street address with city. Clicking a card loads that restaurant's full details into the main content area.

**Why this priority**: The sidebar is the entry point for all restaurant management. Without it, no editing or creation can begin.

**Independent Test**: Log in as an owner with multiple restaurants. Navigate to the Manage tab. Verify cards appear in the sidebar with correct thumbnails, names, and addresses. Click a card and confirm the content area populates with that restaurant's details. Can be verified without saving any data.

**Acceptance Scenarios**:

1. **Given** an owner has one or more restaurants, **When** they open the Manage tab, **Then** the right sidebar lists a card for each restaurant displaying thumbnail, name, and street+city address
2. **Given** an owner has one or more restaurants, **When** the Manage tab first loads, **Then** the first restaurant card is automatically selected and its details are pre-loaded into the content area without any user interaction
3. **Given** the sidebar is displayed, **When** the owner hovers over a card, **Then** a visible gradient highlight/animation is applied to the card
4. **Given** the sidebar is displayed, **When** the owner clicks a card, **Then** the card appears active/selected and the main content area loads that restaurant's details
5. **Given** an owner has no restaurants, **When** they open the Manage tab, **Then** the sidebar shows no restaurant cards (only the "New Restaurant" button above) and the content area is blank

---

### User Story 2 - Create a New Restaurant (Priority: P2)

An owner clicks the "New Restaurant" button above the restaurant cards in the sidebar. The content area presents an empty form with all restaurant fields ready to be filled in. The owner fills in the required details and saves to create the new restaurant, which then appears as a card in the sidebar.

**Why this priority**: Restaurant creation is a prerequisite for all management actions. Owners need a clear path to add their first or additional restaurants.

**Independent Test**: Log in as an owner. Click "New Restaurant" in the sidebar. Confirm an empty details form appears in the content area. Fill out all required fields and save. Verify the new restaurant card appears in the sidebar.

**Acceptance Scenarios**:

1. **Given** the owner is on the Manage tab, **When** they click "New Restaurant", **Then** the content area shows an empty restaurant details form with all fields blank
2. **Given** the new restaurant form is open, **When** the owner completes all required fields and clicks Save, **Then** the restaurant is persisted and a new card appears in the sidebar
3. **Given** the new restaurant form is open, **When** the owner tries to save with missing required fields, **Then** validation messages indicate which fields are required and the save is prevented

---

### User Story 3 - Edit Restaurant Details and Save (Priority: P3)

An owner selects a restaurant from the sidebar and edits its details — name, phone number, description, website, email, address fields. The content area's first section shows all editable fields with a dedicated Save button. Changes are saved only when the Save button is clicked. The `IsPublished` and `ReservationEnabled` fields are presented as toggle switch sliders. Saving updates the restaurant record and reflects the new values immediately.

**Why this priority**: Editing restaurant details is the core management function this feature enables.

**Independent Test**: Select an existing restaurant, modify its name and description, toggle IsPublished and ReservationEnabled, click Save. Verify the API is called with updated values and the sidebar card reflects the new name.

**Acceptance Scenarios**:

1. **Given** a restaurant is selected, **When** the details section renders, **Then** all fields (name, phone, description, website, email, street, city, postal code, formatted address) are pre-populated with current values
2. **Given** the details section is showing, **When** the owner updates any field and clicks Save, **Then** the updated values are persisted and the UI reflects the changes
3. **Given** the details section is showing, **When** the owner renders `IsPublished` and `ReservationEnabled`, **Then** each appears as a toggle switch slider in its current on/off state
4. **Given** a toggle is in one state, **When** the owner clicks it, **Then** it smoothly transitions to the opposite state
5. **Given** changes have been made, **When** the owner clicks Save, **Then** a success confirmation is shown and no data loss occurs

---

### User Story 4 - Manage Restaurant Images and Thumbnail (Priority: P4)

An owner selects a restaurant and views its images in a horizontal scrollable row. On the leftmost position of the row is a permanent gray rounded-rectangle "Add Image" placeholder with a plus sign — always visible regardless of image count. Images the restaurant already has appear to the right of this placeholder in the same shape. Left/right slider navigation buttons are present; they are disabled when there is nothing to scroll in that direction. The owner can click any image to designate it as the restaurant's thumbnail.

**Why this priority**: Images and thumbnail selection are important for restaurant visibility and appeal but do not block the core details editing workflow.

**Independent Test**: Select a restaurant with 0 images. Confirm the Add Image placeholder is visible and the slider buttons are disabled. Upload one image. Confirm it appears to the right of the placeholder. Click the image to set it as thumbnail. Verify the thumbnail is marked as selected.

**Acceptance Scenarios**:

1. **Given** a restaurant is selected, **When** the images row renders, **Then** a gray, border-radius styled "Add Image" tile is visible on the left, always present regardless of image count
2. **Given** the images row renders, **When** the restaurant has images, **Then** each image appears to the right of the Add Image tile in the same aspect ratio/shape
3. **Given** the images row renders with few images, **When** slider navigation is not needed, **Then** both slider prev/next buttons are disabled (visually inactive)
4. **Given** the images row has more images than fit without scrolling, **When** the owner clicks the next/prev slider button, **Then** the row scrolls to reveal more images and the appropriate button becomes disabled when reaching the end
5. **Given** the owner clicks the "Add Image" tile, **When** a file is selected, **Then** the new image is appended to the row
6. **Given** the owner clicks an existing image, **When** the click registers, **Then** that image is marked as the thumbnail (visually indicated) and its identifier is sent with the Save action

---

### User Story 5 - Manage Restaurant Tags (Priority: P5)

The tags section at the bottom of the first content section allows an owner to add tag pairs to their restaurant. The owner selects a tag type from a dropdown, then either: (a) picks one or more tags from a searchable multi-select component if the tag type is a standard type; or (b) types a custom value into a text input if the tag type is "Custom". Below the input row, already-added tag pairs (type + value) appear as simple, styled chips placed side-by-side and wrapping to a new line when they exceed the row width. Tags can be removed individually.

**Why this priority**: Tags support discoverability but are supplementary to the core details editing flow.

**Independent Test**: Select a restaurant. Choose the "Cuisine" tag type from the dropdown. Confirm a searchable multi-select appears. Pick two tags. Confirm two tag chips appear below the inputs. Switch to "Custom" tag type. Confirm a text input appears instead. Enter a custom value. Confirm a custom tag chip appears.

**Acceptance Scenarios**:

1. **Given** the tags section renders, **When** the owner opens the tag type picker, **Then** all available tag types are listed (Amenity, Cuisine, Descriptor, Dietary, Occasion, Price Range, Custom)
2. **Given** the owner selects a standard tag type (not Custom), **When** the secondary input renders, **Then** a multi-select with search is shown, pre-filtered to tags of that type
3. **Given** the owner selects the "Custom" tag type, **When** the secondary input renders, **Then** a plain text input is shown instead of the multi-select
4. **Given** the owner has selected/entered a tag value, **When** they confirm the addition, **Then** a tag chip representing the type+value pair appears in the chip row below
5. **Given** multiple tags have been added, **When** more chips than fit in one row are present, **Then** they wrap naturally to additional lines (flex-wrap behavior)
6. **Given** a tag chip is displayed, **When** the owner clicks its remove control, **Then** that chip is removed from the row

---

### Edge Cases

- What happens if the owner's plan limits `MaxRestaurants` and they try to create a new one beyond the limit? The "New Restaurant" button or save action should be blocked with a clear message about their plan limit.
- What happens if an image upload fails (network error, unsupported format, size limit)? The user receives a clear error, the Add Image tile remains functional, and no partial state is saved.
- What happens if no images exist for a restaurant? The images row shows only the Add Image tile with both slider buttons disabled.
- What happens if the owner removes all tags? The tag chip row is empty; this is a valid state and should save without errors.
- What if the owner navigates away from the Manage tab with unsaved changes to the details section? Assumed behavior: no prompt is required in this iteration; changes are simply lost.
- What if the thumbnail points to an image that was subsequently deleted from the images list via the × button? Since deletion is immediate (via `DELETE /restaurants/{id}/images`), the frontend MUST detect if the deleted image was the current thumbnail, clear the thumbnail selection, and notify the owner to choose a new one.
- What happens if the Save action fails (e.g., validation error from the server)? The form remains populated with the attempted values and a clear error message is shown.

## Requirements *(mandatory)*

### Functional Requirements

#### Sidebar — Restaurant Card List

- **FR-001**: The Manage tab MUST display a right vertical sidebar containing one card per restaurant owned by the current owner
- **FR-002**: Each restaurant card MUST display: a thumbnail image (spanning the full card height on one side), the restaurant name as a heading, and the street-and-number with city as secondary text
- **FR-003**: Each card MUST apply a gradient hover effect and a visible active/pressed state when clicked
- **FR-004**: All restaurant cards MUST be consistent in height; the "New Restaurant" button MUST match the same height convention as other action buttons of equivalent importance
- **FR-005**: The "New Restaurant" button MUST be positioned above the restaurant card list in the sidebar
- **FR-006**: Clicking a restaurant card MUST load that restaurant's full details into the main content area and mark the card as selected
- **FR-006a**: When the Manage tab is first opened, the first restaurant card in the sidebar MUST be automatically selected and its details pre-loaded into the content area; no empty/welcome state component is required
- **FR-007**: Clicking "New Restaurant" MUST clear the content area and present a blank restaurant details form

#### Manage Tab Layout — Three Sections

- **FR-008**: The Manage tab content area MUST be divided into three vertically stacked sections: (1) Restaurant Details, (2) Menus, (3) Reservations
- **FR-009**: The Menus section (2) MUST be rendered as an empty placeholder in this iteration
- **FR-010**: The Reservations section (3) MUST be rendered as an empty placeholder in this iteration

#### Section 1 — Images Row

- **FR-011**: The images row MUST always display a permanent gray, border-radius styled "Add Image" tile on the left side of the row, regardless of existing image count
- **FR-012**: The Add Image tile MUST display a gray plus-sign icon and MUST trigger a native file picker when clicked; on file selection, the file MUST be uploaded via `POST /restaurants/{id}/images` (multipart/form-data); on success the returned image URL is appended to the images row
- **FR-013**: The Add Image tile MUST be the same aspect-ratio shape as the image tiles next to it
- **FR-014**: Existing images MUST appear to the right of the Add Image tile in the same shape/aspect-ratio
- **FR-015**: The images row MUST include previous/next slider navigation buttons
- **FR-016**: Slider navigation buttons MUST be visually disabled when scrolling is not possible in that direction (i.e., at the start or end of the image list, or when all images fit without scrolling)
- **FR-017**: Clicking an image tile MUST designate it as the restaurant's thumbnail, with a visible selection indicator on the selected image
- **FR-018**: The thumbnail selection MUST be included in the Save action for the details section
- **FR-018a**: Each image tile (excluding the Add Image tile) MUST display a remove (×) button; clicking it MUST immediately call `DELETE /restaurants/{id}/images` with the image URL, independent of the Save button; on success the tile is removed from the row

#### Section 1 — Details Fields

- **FR-019**: The details form MUST include editable fields for: Name, Phone Number, Description, Website (optional), Email (optional), Street and Number, City, Postal Code, Formatted Address
- **FR-020**: `IsPublished` MUST be presented as a toggle switch slider element, not a checkbox or text input; toggling it MUST immediately call `POST /restaurants/{id}/publish` or `POST /restaurants/{id}/unpublish` — it is NOT included in the Save action
- **FR-021**: `ReservationEnabled` MUST be presented as a toggle switch slider element, not a checkbox or text input
- **FR-022**: Toggle switches MUST display a smooth visual transition when toggled between on and off states
- **FR-023**: The details section MUST have a dedicated Save button that persists all changes in Section 1 except `IsPublished` (images, remaining fields, tags) when clicked
- **FR-024**: Input fields and buttons within Section 1 MUST not grow beyond their intended height; consistent height sizing MUST be maintained across visually similar elements

#### Section 1 — Tags

- **FR-025**: The tag entry area MUST include a tag type dropdown listing all available tag types
- **FR-026**: When a standard tag type is selected (any type other than "Custom"), a searchable multi-select component MUST appear adjacent to the type picker, showing tags belonging to that type
- **FR-027**: When the "Custom" tag type is selected, a plain text input MUST appear instead of the multi-select
- **FR-028**: Confirming a tag selection/entry MUST add a tag chip (type + value pair) to the tag chip row below the input row
- **FR-029**: Tag chips MUST be arranged side-by-side and MUST wrap to a new line when they exceed the available row width
- **FR-030**: Each tag chip MUST include a remove control; clicking it MUST remove that chip from the row
- **FR-031**: Added tags MUST be included in the Save action for the details section; the existing `UpdateRestaurantDto` MUST be extended with `tagIds: Guid[]` (for standard tags) and `customTags: { tagTypeId, value }[]` (for Custom tags); the backend service syncs the restaurant's tags on `PUT /restaurants/{id}`

### Key Entities

- **Restaurant**: The core managed entity. Attributes: Id, OwnerId, Name, PhoneNumber, Description, Website, Email, Images (list of URLs), Thumbnail (URL), IsPublished, IsSuspended, ReservationEnabled, Address (StreetAndNumber, City, PostalCode, FormattedAddress), Coordinates, WorkSchedule, Menus, RestaurantTags
- **Address**: Value object embedded in Restaurant — StreetAndNumber, City, PostalCode, FormattedAddress
- **RestaurantTag**: Join entity linking a Restaurant to a Tag, optionally with a custom value for Custom tag types
- **Tag**: Lookup value belonging to a TagType (e.g., "Italian" under "Cuisine")
- **TagType**: Category for tags (Amenity, Cuisine, Descriptor, Dietary, Occasion, Price Range, Custom)

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An owner can find, select, and begin editing any of their restaurants within 3 clicks from the Manage tab
- **SC-002**: An owner can create a new restaurant from blank form to saved record without leaving the Manage tab
- **SC-003**: All restaurant detail fields (including toggle states and tags) are correctly pre-populated when a restaurant card is selected
- **SC-004**: Slider navigation buttons correctly reflect disabled/enabled state at all times; no manual intervention is needed to determine scrollability
- **SC-005**: Tag type switching (standard ↔ Custom) instantly presents the correct input type (multi-select vs. text) without page reload or layout shift
- **SC-006**: Tag chips wrap naturally into multiple rows when more than one row's worth of tags have been added, with no overflow or horizontal scrollbar in the chip area
- **SC-007**: Toggle switch transitions are visually smooth; `IsPublished` changes are persisted immediately via dedicated publish/unpublish endpoints without requiring a Save click; `ReservationEnabled` changes are persisted via the Save button
- **SC-008**: The "New Restaurant" button and all action buttons of equivalent importance are consistent in height throughout the Manage tab UI

## Clarifications

### Session 2026-03-31

- Q: How should the "Add Image" tile upload images — new backend upload endpoint, URL paste, or placeholder only? → A: New backend endpoint `POST /restaurants/{id}/images` (multipart/form-data) accepts a file, stores it, returns the URL; frontend appends URL to the images array
- Q: Should `IsPublished` toggle be saved via the Save button or call the existing publish/unpublish endpoints immediately? → A: Toggle calls `POST .../publish` or `POST .../unpublish` immediately on toggle, independent of the Save button; no backend DTO changes needed
- Q: How should tags be saved — via UpdateRestaurantDto extension on Save, a dedicated tag endpoint, or immediate per-chip API calls? → A: Extend `UpdateRestaurantDto` with `tagIds: Guid[]` and `customTags: { tagTypeId, value }[]`; backend syncs tags on `PUT /restaurants/{id}`; tags are saved together with other details via the Save button
- Q: What does the content area show when the Manage tab first opens before any card is clicked? → A: The first restaurant card is automatically selected on tab load; its details are pre-loaded into the content area (no empty state component needed)
  - Q: How should image removal work — client-side until Save, immediate DELETE call, or out of scope? → A: Clicking × on an image tile immediately calls `DELETE /restaurants/{id}/images`; deletion is instant and independent of Save
## Assumptions

- Image upload uses a new backend endpoint `POST /restaurants/{id}/images` (multipart/form-data) which stores the file and returns the resulting URL; the frontend appends that URL to the images array — no separate CDN wiring is needed on the frontend side
- The owner's `MaxRestaurants` plan limit is enforced by the backend; the frontend may display an informational message if the limit is reached but does not need to pre-validate it
- No unsaved-changes confirmation dialog is required when navigating away from the Manage tab in this iteration
- Coordinates (map pin) editing is out of scope for this iteration; the coordinates field is not shown in the details form
- WorkSchedule editing is out of scope for this iteration; it is not shown in Section 1
- IsSuspended is read-only from the owner's perspective (set by admin only); it is not editable in the details form
- `IsPublished` uses the existing dedicated `POST /restaurants/{id}/publish` and `POST /restaurants/{id}/unpublish` endpoints triggered immediately on toggle; `UpdateRestaurantDto` is not modified to include it
- Tag persistence uses `UpdateRestaurantDto` extended with `tagIds: Guid[]` (standard tags) and `customTags: { tagTypeId: Guid, value: string }[]` (Custom tags); the backend performs a full replace of the restaurant's tags on each save; no dedicated tag endpoint is created in this iteration
- Image removal uses a new backend endpoint `DELETE /restaurants/{id}/images` called immediately when the owner clicks the × button on an image tile; this is independent of the Save button; if the removed image was the thumbnail, the frontend clears thumbnail selection
- The Menus and Reservations sections are rendered as clearly labeled empty placeholders — they will be fully implemented in subsequent iterations
