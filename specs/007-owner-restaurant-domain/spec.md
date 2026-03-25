# Feature Specification: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Feature Branch**: `007-owner-restaurant-domain`  
**Created**: 2026-03-25  
**Status**: Draft  
**Input**: User description: "Implement AutoMapper. Add axiosConfig.js file and put calls logic there. Owner entity (same as Customer pipeline), Plan entity, OwnerPlan join entity, Restaurant entity with WorkSchedule, Table, Address, Menu, Tag, TagType and all join tables."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Owner Registration & Plan Assignment (Priority: P1)

A new restaurant owner signs up for CravePlan and is assigned a subscription plan. On registration the system creates an Owner record, assigns the Owner role, and links them to an active plan through the OwnerPlan record. The owner can later view their current plan details, including which features are available to them and when their subscription expires.

**Why this priority**: Without the Owner entity and its plan linkage, no restaurant management functionality can exist. This is the foundational identity layer for all subsequent owner workflows.

**Independent Test**: Register as an owner, verify the Owner record is created with the correct role, confirm an OwnerPlan record is created linking the owner to the assigned plan with correct start/expiry dates and feature snapshot.

**Acceptance Scenarios**:

1. **Given** a new user registers with the Owner role, **When** registration completes, **Then** an Owner record is created and linked to the user account
2. **Given** an Owner exists without a plan, **When** a plan is assigned, **Then** an OwnerPlan record is created capturing start date, expiry, trial period, feature snapshot, and max resource limits
3. **Given** an OwnerPlan is active, **When** the owner views their subscription, **Then** the current plan name, feature list, expiry date, and usage limits are returned
4. **Given** an OwnerPlan is cancelled, **When** the system evaluates access, **Then** the owner's access is restricted per plan rules and `isCancelled` is true
5. **Given** admin overrides exist on an OwnerPlan, **When** features are resolved, **Then** `featuresOverrides` is merged on top of `featuresSnapshot` for the effective feature set

---

### User Story 2 - Restaurant Creation & Management (Priority: P2)

An authenticated owner creates a restaurant on the platform, providing core details such as name, contact information, location (geographic coordinates and address), description, and images. The owner can then manage the restaurant's operating schedule, seating tables, menus, and tags. The restaurant is initially unpublished and the owner must explicitly publish it when ready.

**Why this priority**: The restaurant is the core content unit of CravePlan. Without it, no reservation or browsing features can function. It depends on Owner (P1) existing first.

**Independent Test**: Create a restaurant with valid details, verify it is persisted in an unpublished state, then update it with a work schedule, add tables and a menu, and confirm all sub-entities are correctly linked and retrievable.

**Acceptance Scenarios**:

1. **Given** an authenticated owner, **When** they submit restaurant creation data (name, phone, coordinates, address, description), **Then** a Restaurant record is created in unpublished state linked to the owner
2. **Given** a restaurant exists, **When** the owner defines its work schedule, **Then** the schedule records daily open/close times, handles weekday vs. weekend differences, and supports day-off entries
3. **Given** a restaurant exists, **When** tables are added with placement type, guest limits, and optional reservation windows, **Then** each table gets an auto-generated code from the placement enum and a sequential number
4. **Given** a restaurant has a menu, **When** menu sections and items are added, **Then** each item captures name, price (RSD), availability, dietary flags, allergens, and a SKU
5. **Given** a restaurant is ready, **When** the owner publishes it, **Then** `isPublished` becomes true and the restaurant is visible in public listings
6. **Given** a restaurant is suspended by an admin, **When** any user tries to view or interact with it, **Then** the restaurant is hidden and all interactions are blocked

---

### User Story 3 - Tag-Based Discovery (Priority: P3)

A user browsing restaurants can filter and discover restaurants by tags such as cuisine type, amenities, dietary options, or occasion. Tags are reusable across restaurants and are categorized by a Tag Type. Admins manage the tag catalogue; owners associate existing tags with their restaurants.

**Why this priority**: Discovery and filtering enhance the browsing experience but do not block core owner/restaurant functionality. Tags depend on restaurants (P2) existing first.

**Independent Test**: Create tags of different types, associate them with a restaurant, then query restaurants filtered by a tag slug and verify only matching restaurants are returned.

**Acceptance Scenarios**:

1. **Given** tags exist in the system, **When** an owner associates a tag with their restaurant, **Then** the restaurant-tag relationship is persisted
2. **Given** a user filters restaurants by a tag slug, **When** the query is executed, **Then** only restaurants linked to that tag are returned
3. **Given** a TagType of "cuisine" exists, **When** tags of that type are listed, **Then** all cuisine tags appear in the results grouped by their type
4. **Given** a tag is set to inactive, **When** public tag listings are fetched, **Then** the inactive tag does not appear to end-users

---

### User Story 4 - Frontend API Communication Layer (Priority: P4)

Frontend developers working on CravePlan use a centralized Axios configuration to make all API calls. Authentication tokens are automatically attached to requests, errors (including unauthorized responses) are handled consistently, and the base URL is read from environment configuration. All existing and future service files use this shared configuration instead of raw Axios instances.

**Why this priority**: This is a cross-cutting infrastructure concern that improves consistency but does not block existing features from functioning. It is a refactor/setup task parallel to backend model work.

**Independent Test**: Make an authenticated API call from any frontend service through the axiosConfig module and verify the Authorization header is present; trigger a 401 response and verify the user is redirected to login automatically.

**Acceptance Scenarios**:

1. **Given** a user is authenticated, **When** any frontend service makes an API call, **Then** the Authorization header is automatically included without manual attachment in each call
2. **Given** a 401 response is received from any API call, **When** the interceptor processes it, **Then** the session is cleared and the user is redirected to the login page
3. **Given** the base URL is defined in environment configuration, **When** any API call is made, **Then** it is routed to the correct host without hardcoded URLs in service files
4. **Given** multiple service files make API calls, **When** they are reviewed, **Then** all use the shared Axios instance from axiosConfig rather than creating their own instances

---

### User Story 5 - Object Mapping Between Layers (Priority: P5)

Backend developers working on CravePlan use AutoMapper to eliminate manual property-by-property assignments when converting between domain entities and DTOs. All mapping profiles are registered at application startup. Existing and new DTOs for Owner, Restaurant, and related entities are mapped via AutoMapper profiles.

**Why this priority**: Developer productivity improvement. Existing code continues to work without AutoMapper; it is an infrastructure addition that simplifies future development.

**Independent Test**: Submit a valid request to any endpoint that returns a mapped DTO, verify the response contains correctly mapped fields, and confirm no manual `.Property = entity.Property` assignments exist in the mapped service methods.

**Acceptance Scenarios**:

1. **Given** an entity is retrieved from the data store, **When** a mapping profile is applied, **Then** the corresponding DTO is returned with all required fields populated
2. **Given** an inbound DTO is submitted to a service, **When** mapped to an entity, **Then** all specified fields are correctly transferred without manual assignment code
3. **Given** AutoMapper profiles are registered at startup, **When** the application starts, **Then** no missing mapping configuration errors are thrown

---

### Edge Cases

- What happens when an owner tries to create a restaurant but has already reached the `maxRestaurants` limit of their active OwnerPlan? The system returns a 422 error with a message indicating the plan limit has been reached; no restaurant record is created.
- What happens when an owner tries to add a menu to a restaurant that is already at the `maxMenusPerRestaurant` limit? The system returns a 422 error; no menu record is created.
- What happens when a `minGuests` value is not provided for a table with `maxGuests` of 4 or fewer? The field should remain null.
- What happens when a `minGuests` value is not provided for a table with `maxGuests` of 5 or more? The field should default to `maxGuests - 1`.
- What happens when `reservableFrom` / `reservableTo` are null on a table? The table is available within normal restaurant schedule with no additional time restriction.
- What happens when a work schedule day record is marked as a day-off? No reservations are accepted for that day even if a time window would otherwise apply.
- What happens when all plans are inactive? Owner creation should still succeed but a plan cannot be assigned until an active plan is available.
- What happens when `featuresOverrides` and `featuresSnapshot` have conflicting keys? `featuresOverrides` takes precedence for merged resolution.
- What happens when an OwnerPlan's `autoRenew` is false and the subscription expires? The owner's active plan link should reflect `isActive = false` and no automatic renewal occurs.
- What happens when an image list on a Restaurant or MenuItem is empty? The entity is valid; a placeholder or thumbnail-only state is acceptable.

## Requirements *(mandatory)*

### Functional Requirements

#### Owner & Plan

- **FR-001**: System MUST create an Owner record linked to a user account upon owner registration, following the same pipeline pattern as the Customer entity (table, role, CRUD backend)
- **FR-002**: System MUST assign the Owner role to a user when they register as an owner
- **FR-003**: System MUST support creating Plan records with name, description, maximum restaurant count, maximum menus per restaurant, price (in RSD), whether reservations are enabled (default: true), trial days, active status, creation timestamp, and a structured features map
- **FR-004**: System MUST store Plan features as a flexible key-value object allowing many named feature flags/values per plan
- **FR-005**: System MUST create OwnerPlan records linking an Owner to a Plan, capturing: creation, start, expiry, and trial-end timestamps; max restaurant/menu overrides; active, cancelled, and auto-renew flags; cancellation timestamp; and two features JSON objects (snapshot and owner-specific overrides)
- **FR-006**: System MUST derive effective features for an owner by merging `featuresOverrides` on top of `featuresSnapshot` at read time
- **FR-007**: System MUST NOT allow more than one active OwnerPlan per Owner at any given time
- **FR-007a**: Plan records (create, update, delete) MUST be accessible only to users with the Administrator role; Owner and unauthenticated users MUST receive a 403 response for any Plan mutation request
- **FR-007b**: Owners MUST be able to read the Plan details associated with their active OwnerPlan but MUST NOT access the full Plan catalogue
- **FR-007c**: System MUST reject a Restaurant creation request with a 422 error when the owner's current Restaurant count equals or exceeds the `maxRestaurants` value on their active OwnerPlan
- **FR-007d**: System MUST reject a MenuSection or MenuItem creation request with a 422 error when adding it would cause the Restaurant's menu count to exceed the `maxMenusPerRestaurant` value on the owner's active OwnerPlan

#### Restaurant

- **FR-008**: System MUST persist Restaurant records linked to an Owner with: phone number, description, geographic coordinates (point type supporting lat/lon queries), website, email, images list, thumbnail, average rating and count fields (populated later), publication status, suspension status, creation timestamp, and reservation-enabled flag
- **FR-009**: System MUST store a Restaurant's Address as an owned entity (no separate table); Address fields (street and number, city, postal code, formatted address) MUST be persisted as columns directly on the `Restaurants` table and MUST NOT have their own primary key or be independently queryable
- **FR-010**: System MUST allow a Restaurant to have one WorkSchedule composed of daily schedule entries; each entry MUST support: day of week, open/close times, and a day-off flag
- **FR-011**: WorkSchedule entries MUST be definable per individual day, supporting distinct configurations for weekdays and weekend days
- **FR-012**: System MUST allow a Restaurant to have many Table records; each Table MUST include: maximum guests, minimum guests (auto-derived when not provided per FR-013), placement area, smoking area flag, an auto-generated code (format: `{placementIndex}-{sequentialNumber}`, e.g. `0-01`, `1-02`), and optional reservation window (`reservableFrom`, `reservableTo`)
- **FR-013**: When a Table is created without a `minGuests` value: if `maxGuests` is 4 or fewer the field remains null; if `maxGuests` is 5 or more the field defaults to `maxGuests - 1`
- **FR-014**: Table placement MUST be one of a defined enumeration including: indoor, bar, terrace, patio, and at minimum two additional placement types appropriate for restaurant contexts (e.g. rooftop, outdoor, private room, lounge)
- **FR-015**: System MUST allow a Restaurant to have many Menu records; each Menu MUST contain MenuSection records; each MenuSection MUST contain MenuItem records
- **FR-016**: MenuItem MUST include: name, description, price (in RSD), availability flag, images list, dietary flags, allergens (each allergen has a name and ingredient), and a SKU
- **FR-017**: System MUST allow a Restaurant to be associated with many Tags via a join table; one Tag can belong to many Restaurants
- **FR-018**: System MUST NOT allow a suspended or unpublished Restaurant to appear in public-facing listings

#### Tag & TagType

- **FR-019**: System MUST persist Tag records with: name, slug (for filtering), icon or emoji, active status, and creation timestamp
- **FR-020**: Each Tag MUST belong to exactly one TagType
- **FR-021**: TagType MUST be a named entity with at minimum the following type values: amenity, cuisine, descriptor, dietary, occasion, priceRange, custom
- **FR-022**: System MUST support adding new TagType values without modifying application code (stored as entity records)

#### Frontend API Layer

- **FR-024**: System MUST provide a shared Axios configuration module that all frontend service files use for API calls
- **FR-025**: The shared Axios module MUST automatically attach the current user's authentication token to every outbound request by reading it from the existing `AuthContext` (in-memory React state) — the token MUST NOT be read from `localStorage` or `sessionStorage` inside the interceptor
- **FR-026**: The shared Axios module MUST intercept 401 Unauthorized responses and redirect the user to the login page with session cleared
- **FR-027**: The shared Axios module MUST read the API base URL from environment configuration — no hardcoded URLs in the module itself

#### Object Mapping

- **FR-028**: System MUST provide AutoMapper profiles for all entities introduced in this feature (Owner, Plan, OwnerPlan, Restaurant, WorkSchedule, Table, Address, Menu, MenuSection, MenuItem, Tag, TagType) mapping between domain entities and their corresponding DTOs
- **FR-029**: AutoMapper profiles MUST be registered at application startup and validated so missing configuration throws an error on boot rather than at runtime
- **FR-030**: Service methods that previously performed manual property mapping SHOULD be updated to use AutoMapper profiles

### Key Entities

- **Owner**: A registered user who manages one or more restaurants. Has a one-to-one link to a user account and is assigned the Owner role. Mirrors the Customer entity pattern. Relates to many Restaurants and to Plans via OwnerPlan.
- **Plan**: A subscription tier definition managed exclusively by administrators. Holds name, pricing (RSD), resource limits, feature flags, and trial configuration. Features stored as a structured key-value map. Used as a template for OwnerPlan subscriptions. Owners may read their assigned plan details but cannot modify the plan catalogue.
- **OwnerPlan**: Join entity between Owner and Plan. Records when a subscription started, expires, and was cancelled. Carries own copies of resource limits and two feature JSON objects — a snapshot (audit) and overrides (admin/owner adjustments). Only one OwnerPlan per Owner may be active at a time.
- **Restaurant**: The primary content entity. Owned by one Owner. Has one Address, one WorkSchedule, many Tables, many Menus, and many Tags. Carries contact info, geo-coordinates, images, ratings scaffold, and lifecycle flags (published, suspended).
- **Address**: An owned value object embedded within a Restaurant record. Contains street/number, city, postal code, and a formatted string. Stored as columns on the `Restaurants` table via `OwnsOne`; has no independent primary key and cannot be queried or reused separately.
- **WorkSchedule**: Defines when a restaurant is open. Composed of seven daily entries (one per day of week), each with open/close times and a day-off flag. Enables distinct weekday vs. weekend hours.
- **Table**: A physical seating location within a Restaurant. Has guest capacity bounds, placement type, smoking flag, auto-generated code, and optional time-window restriction for reservability.
- **Menu**: A named menu within a Restaurant. Contains many MenuSections, each of which contains many MenuItems.
- **MenuItem**: A single dish or product. Has name, description, price (RSD), availability, images, dietary flags, allergens list, and a SKU.
- **Allergen**: An embedded object within a MenuItem identifying an allergen by name and ingredient.
- **Tag**: A reusable label attached to restaurants for search and discovery. Has a URL-friendly slug, display icon/emoji, and active status. Belongs to exactly one TagType via a required foreign key.
- **TagType**: A category classification for Tags. Supports: amenity, cuisine, descriptor, dietary, occasion, priceRange, custom. Extensible by adding new records.

## Assumptions

- The Owner entity follows the exact same structural pattern as Customer (entity class, EF table, role name, service interface, controller endpoints, DTOs).
- Plan prices are stored as decimal values in RSD; currency conversion is out of scope for this feature.
- Restaurant rating (average and count) fields are persisted but not computed in this feature; that functionality is deferred to a future ratings feature.
- Image fields on Restaurant and MenuItem are stored as lists of URL strings; image upload/storage is out of scope.
- Geographic coordinates are stored as a spatial point type (latitude + longitude); spatial querying and distance filtering are out of scope for this feature.
- A Restaurant may have multiple Menus (e.g. lunch menu, dinner menu); this is modelled but no UI flow for menu selection is in scope here.
- `reservableFrom` / `reservableTo` on Table are time-of-day values (not dates), acting as a daily availability window restriction.
- The axiosConfig module wraps the existing Axios library already present in the frontend project; no new HTTP library is introduced.
- The axiosConfig Axios interceptor sources the auth token exclusively from `AuthContext` (in-memory React state) to avoid XSS-susceptible `localStorage` access in the HTTP layer; `AuthContext` remains the single source of truth for auth state.
- AutoMapper is configured project-wide (application layer); specific DTO shapes for new entities will be defined during the planning phase.
- The 006 branch and spec directory were created as a side effect of a duplicate script run; the authoritative branch and spec for this feature is `007-owner-restaurant-domain`.

## Clarifications

### Session 2026-03-25

- Q: Should Tag belong to exactly one TagType (single FK), or support multiple TagTypes via a join table? → A: Option A — single FK to one TagType only; no `TagTagType` join table.
- Q: Who can create, update, and delete Plan records? → A: Option A — admins only; owners can read their own assigned plan but cannot manage the plan catalogue.
- Q: What does the system do when an owner tries to create a restaurant or menu beyond their plan limits? → A: Option A — hard block returning a 422 error; the over-limit resource is not created.
- Q: Should Address be a separate table or an owned entity embedded in Restaurant? → A: Option A — owned entity (`OwnsOne`); Address columns live on the `Restaurants` table with no separate PK.
- Q: Where should the axiosConfig interceptor read the auth token from? → A: Option B — from the existing `AuthContext` (in-memory React state); not from `localStorage` or `sessionStorage`.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: An owner can register, have a plan assigned, and view their active subscription details in under 3 minutes end-to-end
- **SC-002**: All new entity CRUD operations complete without errors when exercised through the backend pipeline (create, read, update, delete for each entity)
- **SC-003**: A restaurant with full details (address, schedule, 5 tables, 2 menu sections with 10 items each, 3 tags) can be created and retrieved correctly in a single session
- **SC-004**: All frontend API calls route through the shared Axios module — zero service files make calls through independently created Axios instances
- **SC-005**: A 401 response from any API endpoint automatically redirects the user to login within one render cycle, with no manual handling required per service
- **SC-006**: Application startup produces no mapping configuration errors with all AutoMapper profiles registered; mapped DTO responses contain all expected fields
- **SC-007**: Table code generation produces unique, correctly formatted codes (`{placementIndex}-{sequentialNumber}`) for all tables within a restaurant with no duplicates
- **SC-008**: Feature resolution for an owner correctly merges override values on top of the snapshot, with overrides taking precedence in all conflict cases
