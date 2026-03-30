# Feature Specification: Owner Panel, Plan Subscription & Seed Data

**Feature Branch**: `010-owner-panel-plans-tags`  
**Created**: 2026-03-30  
**Status**: Draft  
**Input**: User description: "Data to add via migrations (Plans, TagTypes, Tags) + Owner Panel with plan subscription gate and horizontal dashboard"

## Clarifications

### Session 2026-03-30

- Q: What subscription status values are valid for OwnerSubscription, and which unlock the dashboard? → A: Two statuses — **Trial** (owner is within their TrialDays window) and **Active** (post-trial or permanent). Both statuses unlock the dashboard; the plan selection gate passes for either.
- Q: What currency and unit are plan prices stored and displayed in? → A: **RSD (Serbian Dinar)**, stored as an integer. Plan cards display price as e.g. "3.000 RSD / месечно" (or equivalent localized label).
- Q: What happens if an owner with an existing Trial or Active subscription calls Subscribe again? → A: **Reject** — the endpoint returns an error and the existing subscription remains unchanged.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Seed Plans, TagTypes & Tags via Migration (Priority: P1)

A developer or database administrator runs the pending migrations that insert three subscription Plan records, seven TagType records, and the associated Tag records into the database. After the migration completes successfully, all seeded data is queryable and all existing features remain unaffected.

**Why this priority**: All subsequent features (plan subscription gate, owner panel) depend on Plans being present. Tags and TagTypes are foundational lookup data. This must land first.

**Independent Test**: Run pending migrations against a clean or existing database. Query Plan, TagType, and Tag tables to confirm exact record counts (3 plans, 7 tag types, 40 tags) and spot-check key fields. Verify no data-loss regression on existing tables.

**Acceptance Scenarios**:

1. **Given** the migration has not yet been applied, **When** the migration is executed, **Then** exactly 3 Plan records exist with the specified names, prices, trial day counts, MaxRestaurants, MaxMenusPerRestaurant, and `ReservationEnabled = true`
2. **Given** the migration has been applied, **When** the Plans are fetched sorted by price, **Then** they are returned in the order: Origin (3000), Rising Force (6000), Empire Builder (11000)
3. **Given** the migration has been applied, **When** TagTypes are queried, **Then** exactly 7 records exist: Amenity, Cuisine, Descriptor, Dietary, Occasion, Price Range, Custom
4. **Given** the migration has been applied, **When** Tags are queried per TagType, **Then** Amenity has 3 tags, Cuisine has 11, Descriptor has 7, Dietary has 3, Occasion has 13, Price Range has 3, and Custom has 0 tags

---

### User Story 2 - Owner Sees Link in Header Only When Logged In as Owner (Priority: P2)

An authenticated user with the Owner role sees an "Owner Panel" navigation link in the application header. Users with other roles (Admin, Customer, Guest) do not see this link.

**Why this priority**: Navigation visibility is the entry point. It must be in place before the panel itself can be meaningfully reached.

**Independent Test**: Log in as an Owner and verify the header link exists. Log in as a non-owner account and verify the link is absent. Can be fully tested with just header rendering — no panel content required.

**Acceptance Scenarios**:

1. **Given** a user is authenticated as an Owner, **When** any page loads, **Then** the header displays an "Owner Panel" link
2. **Given** a user is authenticated as Admin or Customer, **When** any page loads, **Then** no "Owner Panel" link is visible in the header
3. **Given** an unauthenticated visitor, **When** any page loads, **Then** no "Owner Panel" link is visible in the header

---

### User Story 3 - Owner Without a Plan Sees Plan Selection Screen (Priority: P3)

An owner who has not subscribed to any plan navigates to the Owner Panel and is shown a full-screen plan selection view instead of the dashboard. The view displays three large plan cards — Origin, Rising Force, Empire Builder — each showing the plan name, description, key limits, price, trial days, and a "Subscribe" button.

**Why this priority**: The subscription gate is the functional prerequisite for the dashboard. Without a plan, the panel is locked — so this gate must be built before the dashboard tabs.

**Independent Test**: Log in as an owner who has no active plan subscription. Navigate to the Owner Panel route. Confirm three plan cards are rendered with accurate data. No dashboard tabs should be visible.

**Acceptance Scenarios**:

1. **Given** an owner has no active subscription, **When** they navigate to the Owner Panel, **Then** only the three plan cards are shown (no dashboard)
2. **Given** the plan selection screen is shown, **When** it renders, **Then** each card displays: plan name, description, MaxRestaurants, MaxMenusPerRestaurant, price, trial period length, and a "Subscribe" button
3. **Given** the plan selection screen is shown, **When** the owner clicks "Subscribe" on a plan, **Then** that plan becomes the owner's active plan and the owner is redirected into the dashboard
4. **Given** an owner already has an active plan, **When** they navigate to the Owner Panel, **Then** the plan selection screen is NOT shown; the dashboard is shown instead

---

### User Story 4 - Owner Dashboard with Horizontal Navigation Tabs (Priority: P4)

An owner with an active plan subscription navigates to the Owner Panel and sees a horizontal dashboard with two tabs: "Manage" and "Analytics". The design is polished and modern, clearly distinct in style from the admin panel. Tab content areas are intentionally empty in this iteration.

**Why this priority**: The dashboard shell and navigation provide the structure for all future owner-panel features. Once the gate is in place, this completes the foundation.

**Independent Test**: Log in as an owner with an active subscription. Navigate to the Owner Panel. Verify the horizontal tab bar is present with "Manage" and "Analytics" tabs, each navigable, each showing an empty content area. Style should be visibly distinct from the admin panel.

**Acceptance Scenarios**:

1. **Given** an owner has an active plan, **When** they visit the Owner Panel, **Then** a horizontal tab navigation bar is visible with "Manage" and "Analytics" tabs, and **"Manage" is the default active tab**
2. **Given** the dashboard is loaded, **When** the owner clicks "Manage", **Then** the Manage tab is active and its content area is shown (empty for now)
3. **Given** the dashboard is loaded, **When** the owner clicks "Analytics", **Then** the Analytics tab is active and its content area is shown (empty for now)
4. **Given** the dashboard is loaded, **When** a user with a non-Owner role attempts to access the Owner Panel URL directly, **Then** they are redirected away or shown an access-denied message

---

### Edge Cases

- What happens if the "Subscribe" call fails (e.g., network error)? The user should receive a clear error message and remain on the plan selection screen.
- What happens if an owner attempts to subscribe when they already have an active subscription (e.g., via direct API call)? The request MUST be rejected and the existing subscription preserved.- Q: How should the trial period be displayed on plan selection cards? → A: As a **"X-day free trial"** label (e.g., "7-day free trial"). No date computation required.
- Q: Which tab is active by default when the owner dashboard first loads? → A: **"Manage"** tab is the default active tab.- What happens if an owner's active plan is removed or deactivated by an admin? On next visit to the Owner Panel, the plan selection screen should appear again.
- What if the Plans table is empty (migration not run)? The plan selection screen should show a graceful "No plans available" state rather than an empty or broken UI.
- What if a non-owner user directly navigates to the Owner Panel URL? They should be redirected to home or shown an access-denied message consistent with how the admin panel handles this.

## Requirements *(mandatory)*

### Functional Requirements

#### Seed Data Migration

- **FR-001**: The system MUST seed exactly 3 Plan records on migration: "Origin", "Rising Force", and "Empire Builder", with the specified names, descriptions, MaxRestaurants, MaxMenusPerRestaurant, prices, trial day counts, and `ReservationEnabled = true`
- **FR-002**: Each Plan's `Features` field MUST contain only `trialDays` for now
- **FR-003**: The system MUST expose a `GetAllActive` query on Plan that returns all active plans sorted by price (ascending)
- **FR-004**: The system MUST seed exactly 7 TagType records: Amenity, Cuisine, Descriptor, Dietary, Occasion, Price Range, Custom
- **FR-005**: The system MUST seed Tag records associated with their TagTypes:
  - Amenity: Wifi, Patio, Parking (3 tags)
  - Cuisine: Serbian, Italian, Mediterranean, Middle Eastern, Japanese, Chinese, Indian, International, Mexican, Greek, Fast Food (11 tags)
  - Descriptor: Cozy, Romantic, Family-friendly, Lively, Fine Dining, Casual, Trendy (7 tags)
  - Dietary: Vegan, Gluten-free, Meat-heavy (3 tags)
  - Occasion: Breakfast, Brunch, Late-night, Lunch break, Dinner Out, Date Night, Anniversary, Family Gathering, Birthday, Professional, Food Adventure, Solo Dining, Wine & Dine (13 tags)
  - Price Range: $ (low), $$ (middle), $$$ (high) (3 tags)
  - Custom: no initial tags (0 tags)
- **FR-006**: Seed migrations MUST be idempotent — re-running them MUST NOT create duplicate records

#### Header Navigation

- **FR-007**: The application header MUST display an "Owner Panel" link exclusively to authenticated users with the Owner role
- **FR-008**: Users with Admin, Customer, or Guest roles MUST NOT see the "Owner Panel" link in the header

#### Owner Panel — Plan Selection Gate

- **FR-009**: An owner with no active plan subscription MUST be shown a plan selection screen when navigating to the Owner Panel
- **FR-010**: The plan selection screen MUST display one card per active Plan, showing: name, description, MaxRestaurants, MaxMenusPerRestaurant, price (formatted as integer RSD, e.g. "3.000 RSD"), a **"X-day free trial"** label (e.g., "7-day free trial"), and a "Subscribe" button
- **FR-011**: Clicking "Subscribe" on a plan card MUST associate that plan with the owner (creating an OwnerSubscription with Status = Trial) and redirect the owner into the dashboard
- **FR-011a**: If the owner already has a subscription with Status **Trial** or **Active**, the Subscribe action MUST be rejected with an error; the existing subscription MUST remain unchanged
- **FR-012**: An owner whose OwnerSubscription has a Status of **Trial** or **Active** MUST bypass the plan selection screen and land directly on the dashboard

#### Owner Panel — Dashboard Shell

- **FR-013**: The Owner Panel dashboard MUST present a horizontal tab navigation bar with two tabs: "Manage" (default active on load) and "Analytics"
- **FR-014**: Each tab's content area MUST be present but empty in this iteration (no content implemented yet)
- **FR-015**: The Owner Panel dashboard MUST be visually distinct from the admin panel — styled to be more modern and user-friendly
- **FR-016**: Direct URL access to the Owner Panel by non-owner authenticated users MUST result in a redirect to the home page or an access-denied view

### Key Entities

- **Plan**: Represents a subscription tier. Key attributes: Name, Description, MaxRestaurants, MaxMenusPerRestaurant, Price (integer, RSD), TrialDays, ReservationEnabled, Features (JSON/structured), IsActive. Sorted by Price (ascending) when listed.
- **TagType**: A category grouping for tags (e.g., Cuisine, Dietary). Key attributes: Name.
- **Tag**: A label within a TagType that can be applied to restaurants (e.g., "Italian" under Cuisine). Key attributes: Name, TagTypeId.
- **OwnerSubscription**: Associates an Owner with their active Plan. Key attributes: OwnerId, PlanId, SubscribedAt, TrialEndsAt, Status (enum: **Trial** | **Active**). Both Trial and Active statuses grant dashboard access; Expired/Cancelled statuses are out of scope for this iteration.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: All 3 Plans, 7 TagTypes, and 40 Tags are present in the database after a single migration run, verified by record count assertions
- **SC-002**: The `GetAllActive` plan listing returns plans in strict ascending price order in 100% of cases
- **SC-003**: An owner without a plan can complete the plan selection and land on the dashboard in under 3 user interactions (click link → choose plan → dashboard visible)
- **SC-004**: The "Owner Panel" header link is visible to 100% of Owner-role users and invisible to 100% of non-Owner-role users
- **SC-005**: Non-owner users attempting to access the Owner Panel URL directly are redirected or blocked in 100% of cases
- **SC-006**: The dashboard tab navigation responds to user interaction (tab switch) within 500 milliseconds

## Scope

### In Scope

- Database seed migration for Plans, TagTypes, and Tags
- `GetAllActive` method on Plan entity, sorted by price ascending
- "Owner Panel" header link visible only to Owner role
- Owner Panel plan selection screen (shown when owner has no active plan)
- Subscribing to a plan from the selection screen
- Owner Panel dashboard shell with horizontal "Manage" and "Analytics" tabs (empty content)
- Route protection: redirect non-owners from Owner Panel URL

### Out of Scope

- Content inside the "Manage" tab (future iteration)
- Content inside the "Analytics" tab (future iteration)
- Plan management by admin (editing, deactivating plans)
- Billing, payment processing, and invoicing
- Plan upgrade/downgrade flows
- Tag management UI (CRUD for tags/tag types)
- Push notifications or emails on plan subscription

## Assumptions

- A Plan is considered "active" if it exists in the seed data and has not been explicitly deactivated; an `IsActive` flag will be used to support future deactivation without deletion.
- The "Subscribe" action in this iteration does not involve real payment — it simply creates an OwnerSubscription record with Status = **Trial** (starting from the SubscribedAt date, valid for TrialDays). Transition to Active status and billing are out of scope for this iteration.
- The existing authentication and role-based access patterns (already implemented for the admin panel) will be reused for the owner panel visibility check.
- "Owner Panel" is the final display name for the link; it mirrors the "Admin Panel" naming convention already in the application.
- Plans' `Features` initially carry only `trialDays`; the structure is extensible for future feature flags without schema changes.
- The horizontal dashboard design will follow a sidebar-free, top-navigation layout with a clean card/section style — contrasting the admin panel's more utility-focused layout.
- "Custom" TagType is seeded with no initial tags; it is reserved for owner-defined tags in a future iteration.
- Plan prices are denominated in **RSD (Serbian Dinar)** and stored as integers. No decimal places are used. Currency conversion and multi-currency support are out of scope.
