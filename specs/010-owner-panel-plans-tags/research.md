# Research: Owner Panel, Plan Subscription & Seed Data

**Branch**: `010-owner-panel-plans-tags`
**Phase**: 0 — Unknowns resolved before Phase 1 design

---

## Decision 1: Seed Data Mechanism

**Decision**: EF Core migration `InsertData()` with deterministic hard-coded GUIDs  
**Rationale**: The existing migration history uses `migrationBuilder.InsertData()` / `migrationBuilder.DeleteData()` for idempotent rollback support. `HasData()` in `OnModelCreating` requires navigation-property seeding restrictions and runs on every `EnsureCreated` — incompatible with the project's migration-first workflow. `InsertData` in a migration is explicit, rollback-safe, and keeps the `DbContext` clean.  
**Alternatives considered**:
- `HasData()` in `DbContext.OnModelCreating` — rejected: conflicts with navigation property config; requires fixed GUIDs which are fine, but EF validates cascade deletes during apply which causes spurious errors with the existing Restaurant → TagType FK path.
- Runtime seeder class (service on startup) — rejected: not idempotent by default; would require a custom "already seeded" flag, adding accidental complexity.
- Separate SQL script — rejected: not tracked by EF migration history; risks drift.

**Tag slug convention**: lowercase ASCII, spaces → hyphens, special chars stripped. Examples:
- "Middle Eastern" → `middle-eastern`
- "$$$ (high)" → `price-range-high`
- "Gluten-free" → `gluten-free`
- "Fast Food" → `fast-food`
- "Wine & Dine" → `wine-and-dine`

---

## Decision 2: `GetAllActive` on `IPlanRepository`

**Decision**: New method `Task<IReadOnlyList<Plan>> GetAllActiveAsync()` on `IPlanRepository` in Domain; implemented in `PlanRepository` (Infrastructure) as `WHERE IsActive = true ORDER BY Price ASC`.  
**Rationale**: The existing `IGenericRepository<Plan>.GetAllAsync()` returns all plans unfiltered. Adding a named method on the specialised `IPlanRepository` interface is consistent with the pattern already used by `IOwnerPlanRepository.GetActiveByOwnerIdAsync()`, `IRestaurantRepository.CountByOwnerIdAsync()`, etc.  
**Alternatives considered**:
- Filter in `PlanService` after calling `GetAllAsync()` — rejected: loads all plans into memory before filtering; violates DB-abstraction intent of pushing query predicates down to Infrastructure.
- Generic specification pattern — rejected: overkill for a single predicate query that will not be reused across types.

---

## Decision 3: Owner Self-Subscribe Endpoint Architecture

**Decision**: New `OwnerPanelController` at route `api/owner/panel` with two endpoints:
- `GET /api/owner/panel` — returns `OwnerPanelStatusDto { HasActivePlan, ActivePlan? }` (resolves owner from JWT `userId` claim)
- `POST /api/owner/panel/subscribe` — accepts `SubscribeToPlanDto { PlanId }`, creates `OwnerPlan` with `TrialEndsAt = utcNow + plan.TrialDays`, rejects if already active.

**Rationale**: The existing `OwnerPlansController` (`POST /owners/{ownerId}/plans`) is the admin-facing assign-plan route (used in `adminService.ts`). Mixing owner self-service onto the admin endpoint would require either: (a) loosening admin-only auth, or (b) confusing dual-purpose code. A dedicated `OwnerPanelController` scoped to `[Authorize(Roles = "Owner")]` keeps separation clean, aligns with the admin/owner split already established for `RestaurantsController` (`/mine` vs admin-managed routes), and resolves `ownerId` from claims without URL parameters (avoiding IDOR risk).

**TrialEndsAt fix**: The existing `OwnerPlanService.CreateAsync` passes `null` for `trialEndsAt`. The new `OwnerPanelService.SubscribeAsync` will pass `DateTime.UtcNow.AddDays(plan.TrialDays)` when `plan.TrialDays > 0`, so trial periods are tracked properly from the first owner self-subscribe.  
**Alternatives considered**:
- Reuse `OwnerPlansController` + add Owner role — rejected: IDOR risk (owner passes arbitrary ownerId in URL); admin controller is purposely scoped.
- `OwnerPlanService.CreateAsync` modification — rejected: that service is also called by the admin flow which has different semantics (admin may assign without trial window).

---

## Decision 4: SubscriptionStatus Representation

**Decision**: No new DB column. Status is **computed** at the DTO/service layer from existing fields:
- `IsActive == true  && TrialEndsAt.HasValue && TrialEndsAt > UtcNow` → `Trial`
- `IsActive == true  && (!TrialEndsAt.HasValue || TrialEndsAt <= UtcNow)` → `Active`
- `IsActive == false` → not displayed (owner sees plan selection screen)

`OwnerPanelStatusDto.ActivePlan` will include a `SubscriptionStatus` string field computed by `OwnerPanelService`.  
**Rationale**: The clarification confirmed both statuses unlock the dashboard — they are display states, not workflow states. Adding a DB column for a derived value violates Single Source of Truth. The existing `OwnerPlan.TrialEndsAt` + `IsActive` already encode the full information.  
**Alternatives considered**:
- `SubscriptionStatus` enum column in `OwnerPlan` — rejected: derived from existing fields; would require keeping two fields in sync.
- `SubscriptionStatus` enum in Domain/Enums — retained as a **C# enum** for type safety in the service layer, but NOT persisted separately.

---

## Decision 5: "Owner Panel" Header Link — Icon vs Nav Link

**Decision**: Utility control (icon button) identical in placement to the Admin Panel icon, using a new `OwnerPanelIcon` SVG component. Visible only when `user?.role === "Owner"`.  
**Rationale**: The spec says "(Same as admin one)". The admin panel uses a utility control in `HomePage.tsx` that pushes an icon into the `Header`'s `utilityControls` array. Following exactly the same pattern requires zero changes to `Header.tsx` — only `HomePage.tsx` gains a conditional push for the Owner role.  
**Alternatives considered**:
- Nav link in `navLinks` array — rejected: nav links are public/global links; admin panel already uses utility control; mixing the two would be stylistically inconsistent.

---

## Decision 6: Frontend Owner Panel Gate — Data Fetching Strategy

**Decision**: `OwnerPanelPage` renders after fetching two things in parallel on mount:
1. Active plans list: `GET /api/plans/active` (for the selection screen)
2. Owner's active subscription: `GET /api/owner/panel` (to decide which view to show)

If `GET /api/owner/panel` returns `HasActivePlan = false` → render `PlanSelectionScreen`.
If `HasActivePlan = true` → render `OwnerDashboard`.

The `PlanSelectionScreen` uses the result of (1) to render plan cards.  

**Rationale**: Both fetches are lightweight and independent. Parallelising avoids a sequential waterfall (fetch status → if no plan, then fetch plans). `OwnerPanelPage` owns the loading/gate logic; child components are purely presentational.  
**Alternatives considered**:
- Sequential fetch (status first, then plans if needed) — rejected: slower UX; plan cards should be instant.
- Fetch plans inside `PlanSelectionScreen` — rejected: page-level gate needs to know plan count to decide loading state; leaking data responsibility into child.

---

## Decision 7: Tag `Slug` Values for Seed Data

Full slug mapping for all seed tags (per slug-convention from Decision 1):

| TagType | Name | Slug |
|---------|------|------|
| Amenity | Wifi | `wifi` |
| Amenity | Patio | `patio` |
| Amenity | Parking | `parking` |
| Cuisine | Serbian | `serbian` |
| Cuisine | Italian | `italian` |
| Cuisine | Mediterranean | `mediterranean` |
| Cuisine | Middle Eastern | `middle-eastern` |
| Cuisine | Japanese | `japanese` |
| Cuisine | Chinese | `chinese` |
| Cuisine | Indian | `indian` |
| Cuisine | International | `international` |
| Cuisine | Mexican | `mexican` |
| Cuisine | Greek | `greek` |
| Cuisine | Fast Food | `fast-food` |
| Descriptor | Cozy | `cozy` |
| Descriptor | Romantic | `romantic` |
| Descriptor | Family-friendly | `family-friendly` |
| Descriptor | Lively | `lively` |
| Descriptor | Fine Dining | `fine-dining` |
| Descriptor | Casual | `casual` |
| Descriptor | Trendy | `trendy` |
| Dietary | Vegan | `vegan` |
| Dietary | Gluten-free | `gluten-free` |
| Dietary | Meat-heavy | `meat-heavy` |
| Occasion | Breakfast | `breakfast` |
| Occasion | Brunch | `brunch` |
| Occasion | Late-night | `late-night` |
| Occasion | Lunch break | `lunch-break` |
| Occasion | Dinner Out | `dinner-out` |
| Occasion | Date Night | `date-night` |
| Occasion | Anniversary | `anniversary` |
| Occasion | Family Gathering | `family-gathering` |
| Occasion | Birthday | `birthday` |
| Occasion | Professional | `professional` |
| Occasion | Food Adventure | `food-adventure` |
| Occasion | Solo Dining | `solo-dining` |
| Occasion | Wine & Dine | `wine-and-dine` |
| Price Range | $ (low) | `price-range-low` |
| Price Range | $$ (middle) | `price-range-middle` |
| Price Range | $$$ (high) | `price-range-high` |

Custom TagType is seeded with no tags (0 rows). Its slug is `custom`.

---

## Open Questions / Deferred

None. All NEEDS CLARIFICATION items from the spec are resolved. All technical unknowns above have decisions recorded.
