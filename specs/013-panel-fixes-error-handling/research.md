# Research: Admin & Owner Panel Fixes and Error Handling

**Feature Branch**: `013-panel-fixes-error-handling`
**Phase**: 0 — Research complete

---

## 1. User Phone Number

### Investigation

`ApplicationUser` extends `IdentityUser` from ASP.NET Core Identity. `IdentityUser` already
declares a `PhoneNumber` string property, and the `AspNetUsers` table column already exists in
the database schema (confirmed in migration `20260322194428_InitialIdentityAndCustomer`).

`UpdateUserDto` currently has `Email`, `FirstName`, `LastName` — no `PhoneNumber`.
`UserDto` (the read-back DTO) also lacks `PhoneNumber`.
`IUserService.UpdateAsync` signature: `Task UpdateAsync(string userId, string email, string firstName, string lastName)`.
`IdentityUserService.UpdateAsync` sets `Email`, `UserName`, `FirstName`, `LastName` but not `PhoneNumber`.

### Decision: Extend the update pipeline — no migration required

- **What**: Add `string? PhoneNumber` to `UpdateUserDto` (optional — can be cleared), add
  `string? PhoneNumber` to `UserDto`, extend `IUserService.UpdateAsync` with an optional
  `string? phoneNumber = null` parameter, update `IdentityUserService.UpdateAsync` to set
  `user.PhoneNumber`, update `AdminUserService.UpdateAsync` to pass `dto.PhoneNumber`.
- **Rationale**: The column already exists in the DB. No migration. No domain entity change.
  Phone number is managed through ASP.NET Identity, keeping user data in the Identity table.
- **Alternatives considered**: Adding `PhoneNumber` to `ApplicationUser` as a separate
  property — rejected because `IdentityUser.PhoneNumber` already stores it correctly.

---

## 2. OwnerPlan Plan Name

### Investigation

`OwnerPlan` domain entity has `PlanId` but no `Plan` navigation property and no `PlanName`
field. `OwnerPlanDto` (used in admin panel for both active plan and plan history sections via
`AdminOwnerDto.ActivePlan` and `AdminOwnerDto.PlanHistory`) has `PlanId` but no `PlanName`.

`PlanMappingProfile` has `CreateMap<OwnerPlan, OwnerPlanDto>()` — since there is no navigation
property, AutoMapper cannot resolve plan name from this flat entity.

`ActiveOwnerPlanSummaryDto` (used in owner panel dashboard) already has `PlanName`, populated
manually in `OwnerPanelService` by fetching the `Plan` entity separately. This is the reference
pattern.

Admin owners page currently renders:
- Active plan section: `plan.planId` (line 197)
- Plan history: `plan.planId` as `<strong>` heading (line 212)

### Decision: Add Plan navigation property to OwnerPlan + update mapping

- **What**: Add `public Plan? Plan { get; private set; }` to `OwnerPlan` entity (navigation
  property, no constructor change). Update all `IOwnerPlanRepository` query implementations
  to `.Include(x => x.Plan)` (the three methods: `GetAllAsync`, `GetByIdAsync`,
  `GetActiveByOwnerIdAsync`). Update `PlanMappingProfile` to include
  `CreateMap<OwnerPlan, OwnerPlanDto>().ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan != null ? s.Plan.Name : "Unknown Plan"))`.
  Add `string PlanName` to `OwnerPlanDto`.
- **Frontend**: Replace `plan.planId` with `plan.planName` in `AdminOwnersPage.tsx` at both
  usage sites (active plan display and plan history items). Update `OwnerPlanDto` TypeScript
  type to add `planName: string`.
- **Rationale**: Navigation properties are standard EF Core patterns and do not violate the
  Domain constitution rule (only `IQueryable`, `DbContext`, etc. are forbidden outside
  Infrastructure). Manual lookup per plan (like `OwnerPanelService` does) would work but
  creates N+1 queries; using `.Include()` is more efficient.
- **Alternatives considered**: Manual plan-name resolution in service (like `OwnerPanelService`)
  — rejected for the admin list scenario where multiple OwnerPlans are returned; `.Include()` is
  cleaner and avoids N+1.
- **Deleted plan edge case**: If the associated `Plan` entity has been deleted, `Plan` will be
  null. The mapping falls back to `"Unknown Plan"` as a display string.

---

## 3. Menu Image Delete

### Investigation

Menu images are managed through two entities:
- `DishImage` — the image entity with `Id`, `Url`, `FileName`, `UploadedAt`.
- `DishImageAssignment` — join entity linking `Menu` + `MenuItem` + `DishImage`, with `Order`.

`PhotosSectionContent.tsx` (frontend) calls `getMenuDishImages(menu.id)` and renders
`DishImageGallery` — view-only, no delete. `DishImageGallery.tsx` shows thumbnails with item
names but no delete button.

Backend `MenusController` has upload (`POST /menus/{menuId}/items/{menuItemId}/images`) and
get (`GET /menus/{menuId}/dish-images`) endpoints — **no delete endpoint**.

Reference pattern for restaurant images: `DeleteImage` in `RestaurantsController` calls
`DELETE /restaurants/{id}/images` with `{ imageUrl }` body. The restaurant stores images as a
`List<string>` (URLs), not a separate entity.

The menu image model is a proper join entity — deletion should remove `DishImageAssignment`
and optionally the orphaned `DishImage`.

### Decision: New DELETE endpoint + orphan DishImage cleanup

- **What**: Add `RemoveDishImageAsync(Guid menuId, Guid assignmentId, string userId)` to
  `IMenuService` and `MenuService`. New endpoint:
  `DELETE /menus/{menuId}/dish-images/{assignmentId}` in `MenusController`.
  Service logic: (1) verify menu ownership, (2) find and remove the `DishImageAssignment`,
  (3) if the `DishImage` has no remaining assignments, delete the `DishImage` entity and the
  stored file.
- **Frontend**: Add a delete button (×) to each image in `DishImageGallery`, or add delete
  functionality directly in `PhotosSectionContent`. The button calls a new
  `deleteDishImageAssignment(menuId, assignmentId)` service function. On success, reload the
  gallery list. On error, show toast via `readManageTabError`. Mirror `ImageRow` delete UX.
- **Rationale**: Path-based `assignmentId` is cleaner REST than sending a body with a delete
  request. The `DishImageAssignment.Id` is available from the list response.
- **Alternatives considered**: Deleting only the `DishImageAssignment` and leaving orphan
  `DishImage` — rejected to avoid storage accumulation. Using `imageUrl` in body like
  restaurant images — rejected because menu images have a proper entity model suited for ID-based deletion.

---

## 4. Menu Section Remove

### Investigation

`MenuSection` entity: `Id`, `MenuId`, `Name`, `PriorityNumber`, navigation to `Menu` and
`IReadOnlyList<MenuItem> Items`.

Frontend `menuService.ts` already exports `deleteMenuSection(menuId, sectionId)` — the function
exists but the backend endpoint does not.

`MenuItemSectionContent.tsx` is the section content editor that has a Save button for items —
this is where "Remove Section" should be placed per the spec.

`MenusController` has Create, Update, and Reorder section endpoints but no Delete.

### Decision: Wire the existing frontend function to a new backend endpoint

- **What**: Add `DeleteSectionAsync(Guid sectionId, string userId)` to `IMenuService` and
  `MenuService`. New endpoint: `DELETE /menu-sections/{sectionId}` in `MenusController`.
  Service verifies ownership of the menu that owns the section before deletion.
  Frontend: Add a "Remove Section" button in `MenuItemSectionContent.tsx` near the Save
  button. On click, call `deleteMenuSection(menuId, sectionId)`. On success, reload menus
  and clear the selected section. On error, show toast.
- **No confirmation dialog** — per spec assumption, a simple one-click delete is acceptable
  (can be revisited).
- **Rationale**: The frontend service function is already written and named appropriately.
  The backend is the only missing piece.
- **Alternatives considered**: Deleting all items within the section before section deletion
  (cascade) vs. relying on DB cascade delete — use DB cascade (already configured or verify
  it is configured for `MenuItem` on `MenuSection` deletion).

---

## 5. FormattedAddress Removal

### Investigation

`Address` value object: has `StreetAndNumber`, `City`, `PostalCode`, and `FormattedAddress`
as a stored field. Constructor requires all four, with `ThrowIfNullOrWhiteSpace` on all.

Two creation sites in `RestaurantService.cs`:
- Line 80: inside `CreateAsync` — `new Address(dto.Address.StreetAndNumber, dto.Address.City, dto.Address.PostalCode, dto.Address.FormattedAddress)`
- Line 105: inside `UpdateAsync` — same pattern.

`AddressDto` (request and response DTO) has all four fields including `FormattedAddress`.
Frontend `RestaurantDetailsSection.tsx` has `formattedAddress` in form state and renders it
as an editable text input.

### Decision: Convert FormattedAddress to a computed property

- **What**: In `Address`, remove the `formattedAddress` constructor parameter and the stored
  backing field. Replace with a computed property:
  ```csharp
  public string FormattedAddress
  {
      get
      {
          var cityPostal = $"{City} {PostalCode}".Trim();
          return string.Join(", ",
              new[] { StreetAndNumber, cityPostal }
                  .Where(s => !string.IsNullOrWhiteSpace(s)));
      }
  }
  ```
  Update two call sites in `RestaurantService.cs` to pass only three arguments.
  Keep `FormattedAddress` in `AddressDto` (response) — it maps from the computed property.
  Remove `FormattedAddress` from request DTOs (`UpdateRestaurantDto` address sub-object).
  Frontend: remove `formattedAddress` from form state in `RestaurantDetailsSection.tsx`; stop
  sending it to the API; optionally display the composed address as a read-only label.
- **Rationale**: Composed address is a formatting concern, not business data. Keeping it
  computed prevents mismatches between component fields and a manually typed address.
- **No migration required** — `FormattedAddress` in `Address` is configured as an owned entity
  (value object) column. The column may remain in the DB as a computed value; EF Core owned
  entities can map the computed property without storing it if configured as ignored, or it can
  be stored as a computed column. Simplest path: keep the DB column but populate it from the
  computed property on every save (EF Core will write the property's computed value to the
  column). **Decision**: Keep the DB column; EF Core owned entity mapping will write the
  computed property value automatically when saving.
- **Alternatives considered**: Removing the DB column (requires migration) — deferred since
  it adds overhead for a purely cosmetic change. The column can be cleaned up in a future
  maintenance migration.

---

## 6. Error Handling

### Investigation

**Backend**: `ErrorHandlingMiddleware` already handles all exception types correctly:
- `BadRequestException` → 400
- `ValidationException` → 400
- `NotFoundException` → 404
- `ForbiddenException` → 403
- `ConflictException` → 409
- `BusinessRuleViolationException` → 422
- All others → 500 with generic message (exception message not leaked)

Returns RFC 7807 `ProblemDetails` JSON with `title`, `detail`, `type`, `status`, `traceId`.
No gaps found — middleware is registered and comprehensive.

**Frontend axios interceptor** in `axiosConfig.ts`: normalizes all API errors into
`{ errors: string[] }` shape regardless of status. Handles 401 by clearing user session.

**Owner panel**: `readManageTabError` in `manageTabUtils.ts` is the canonical error reader.
All existing catch blocks in owner panel files call `addToast("error", readManageTabError(error))`.

**Admin panel**: Both `AdminUsersPage.tsx` and `AdminOwnersPage.tsx` have inline `readErrorMessage`
functions (identical to `readManageTabError`) and use them in all catch blocks.

**Gaps identified**: No new systemic gaps found. The existing pattern is already consistent.
- Owner panel files that catch errors: `ImageRow`, `ManageTab`, `RestaurantDetailsSection`,
  `TagManager`, `MenuItemRow`, `MenuItemSectionContent`, `MenuNameField`, `MenusSection`,
  `PhotosSectionContent` — all show toasts.
- Admin panel files that catch errors: `AdminUsersPage`, `AdminOwnersPage` — all show toasts.

### Decision: No architectural changes; apply pattern consistently to all new code

- **What**: Keep existing error handling infrastructure. All new endpoints must throw domain
  exceptions (`BadRequestException`, `NotFoundException`, `ForbiddenException`) rather than
  returning error responses manually. All new frontend components that make API calls must
  wrap calls in try-catch and call `addToast("error", readManageTabError(error))` (owner
  panel) or `addToast("error", readErrorMessage(error))` (admin panel).
- **Rationale**: The infrastructure is already complete and consistent. No additional
  abstraction is needed.
- **Alternatives considered**: Centralizing `readErrorMessage` into a shared util imported
  by both admin and owner panels — not done because (1) it would be over-engineering for a
  rename, (2) the current duplication is two identical 8-line functions, acceptable per
  Constitution Principle IV.
