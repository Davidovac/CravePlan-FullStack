# Quickstart: Admin & Owner Panel Fixes and Error Handling

**Feature Branch**: `013-panel-fixes-error-handling`

---

## What Is Being Changed

Six focused improvements to the admin and owner management panels:

1. **Admin panel → Users → Edit**: Phone Number field added
2. **Admin panel → Owners → Active/History**: Plan names shown instead of plan IDs
3. **Owner panel → Menus → Photos slider**: Delete button on each dish image
4. **Owner panel → Menus → Section editor**: Remove Section button
5. **Owner panel → Details form**: Formatted address removed as an input; computed from components
6. **All admin and owner forms**: Consistent error feedback via toasts and field messages

---

## Implementation Sequence

Work in this order to keep each change independently buildable and testable:

### Step 1 — User Phone Number (Backend → Frontend)

**Backend** (`CravePlan.Domain/Interfaces/IUserService.cs`):
- Add `string? phoneNumber = null` to `UpdateAsync` signature.

**Backend** (`CravePlan.Infrastructure/Identity/IdentityUserService.cs`):
- Update `UpdateAsync` to accept `string? phoneNumber` and set `user.PhoneNumber = phoneNumber`.

**Backend** (`CravePlan.Application/DTOs/Admin/UpdateUserDto.cs`):
- Add `string? PhoneNumber { get; init; }`.

**Backend** (`CravePlan.Application/DTOs/Admin/UserDto.cs`):
- Add `string? PhoneNumber { get; init; }`.

**Backend** (`CravePlan.Application/Services/AdminUserService.cs`):
- Thread `dto.PhoneNumber` through to `_userService.UpdateAsync(...)`.
- Map `PhoneNumber` in `GetByIdAsync` return (already delegated through `UserAccountInfo` or
  direct `ApplicationUser` mapping — verify the mapping path and add `PhoneNumber`).

**Frontend** (`frontend/src/types/index.ts` or similar):
- Add `phoneNumber?: string` to `UpdateUserDto` and `UserDto` TypeScript types.

**Frontend** (`frontend/src/pages/Admin/AdminUsersPage.tsx`):
- Add `phoneNumber: ""` to `emptyEditForm`.
- Add a `<label>Phone Number<input ... /></label>` to the edit form.
- The catch block already shows a toast — no additional error handling needed.

---

### Step 2 — OwnerPlan Plan Name (Backend → Frontend)

**Backend** (`CravePlan.Domain/Entities/OwnerPlan.cs`):
- Add `public Plan? Plan { get; private set; }` — navigation property for EF Core loading.

**Backend** (EF Core repository implementations for `IOwnerPlanRepository`):
- Add `.Include(x => x.Plan)` to all three query methods:
  `GetAllAsync`, `GetByIdAsync`, `GetActiveByOwnerIdAsync`.

**Backend** (`CravePlan.Application/DTOs/OwnerPlans/OwnerPlanDto.cs`):
- Add `string PlanName { get; init; } = string.Empty`.

**Backend** (`CravePlan.Application/Mapping/PlanMappingProfile.cs`):
- Update `CreateMap<OwnerPlan, OwnerPlanDto>()` with:
  `.ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan != null ? s.Plan.Name : "Unknown Plan"))`.

**Frontend** (TypeScript `OwnerPlanDto` type):
- Add `planName: string`.

**Frontend** (`frontend/src/pages/Admin/AdminOwnersPage.tsx`):
- Line 197: Replace `selectedOwner.activePlan.planId` with `selectedOwner.activePlan.planName`.
- Line 212: Replace `plan.planId` with `plan.planName` in history item heading.

---

### Step 3 — Menu Image Delete (Backend → Frontend)

**Backend** (`CravePlan.Application/Interfaces/IMenuService.cs`):
- Add `Task RemoveDishImageAsync(Guid menuId, Guid assignmentId, string userId)`.

**Backend** (`CravePlan.Application/Services/MenuService.cs`):
- Implement `RemoveDishImageAsync`:
  1. Load the menu; throw `NotFoundException` if not found.
  2. Verify the menu's restaurant is owned by `userId`; throw `ForbiddenException` if not.
  3. Find the `DishImageAssignment` by `assignmentId` where `MenuId == menuId`.
  4. Get the associated `DishImage`.
  5. Remove the assignment from the UoW.
  6. If the `DishImage` has no other assignments, delete the `DishImage` entity and call
     the file storage service to delete the file.
  7. `SaveChangesAsync`.

**Backend** (`CravePlan.Api/Controllers/MenusController.cs`):
- Add:
  ```csharp
  [Authorize(Policy = "OwnerOnly")]
  [HttpDelete("{menuId:guid}/dish-images/{assignmentId:guid}")]
  public async Task<IActionResult> DeleteDishImage(Guid menuId, Guid assignmentId)
  ```

**Frontend** (`frontend/src/services/menuService.ts`):
- Add `deleteDishImageAssignment(menuId: string, assignmentId: string): Promise<void>`.

**Frontend** (`frontend/src/pages/Owner/ManageTab/MenusSection/DishImageGallery.tsx`):
- Accept an optional `onDelete?: (assignmentId: string) => Promise<void>` prop.
- Add a delete button (×) overlay on each image tile.

**Frontend** (`frontend/src/pages/Owner/ManageTab/MenusSection/PhotosSectionContent.tsx`):
- Pass `onDelete` handler to `DishImageGallery`: calls `deleteDishImageAssignment` then
  reloads the gallery.
- Use `readManageTabError` + toast for error handling.

---

### Step 4 — Menu Section Remove (Backend → Frontend)

**Backend** (`CravePlan.Application/Interfaces/IMenuService.cs`):
- Add `Task DeleteSectionAsync(Guid sectionId, string userId)`.

**Backend** (`CravePlan.Application/Services/MenuService.cs`):
- Implement `DeleteSectionAsync`:
  1. Load the section; throw `NotFoundException` if not found.
  2. Load the menu; verify ownership; throw `ForbiddenException` if not owned.
  3. Remove the section (DB cascade deletes items).
  4. `SaveChangesAsync`.

**Backend** (`CravePlan.Api/Controllers/MenusController.cs`):
- Add:
  ```csharp
  [Authorize(Policy = "OwnerOnly")]
  [HttpDelete("menu-sections/{sectionId:guid}")]
  public async Task<IActionResult> DeleteSection(Guid sectionId)
  ```

**Frontend** (`frontend/src/pages/Owner/ManageTab/MenusSection/MenuItemSectionContent.tsx`):
- Add a "Remove Section" button near the Save button.
- On click: call `deleteMenuSection(menuId, sectionId)` (function already in `menuService.ts`).
- On success: notify the parent (`MenusSection`) to reload menus and clear the active section.
- On error: `addToast("error", readManageTabError(error))`.

---

### Step 5 — FormattedAddress as Computed Property (Backend → Frontend)

**Backend** (`CravePlan.Domain/Entities/Address.cs`):
- Remove `formattedAddress` parameter from constructor.
- Remove `ArgumentException.ThrowIfNullOrWhiteSpace(formattedAddress)`.
- Remove `FormattedAddress = formattedAddress` assignment.
- Add computed property:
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

**Backend** (`CravePlan.Application/Services/RestaurantService.cs`):
- Lines 80 and 105: Remove the 4th `dto.Address.FormattedAddress` argument from `new Address(...)`.

**Frontend** (`frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx`):
- Remove `formattedAddress` from form state.
- Remove the Formatted Address `<input>` field from the form.
- Optionally add a read-only display showing the composed address:
  `{form.streetAndNumber}, {form.city} {form.postalCode}`.
- Stop sending `formattedAddress` in the update API call.

**Frontend** (TypeScript `AddressDto` type):
- Keep `formattedAddress?: string` in the response type (it will still come from the API).
- Remove `formattedAddress` from `UpdateRestaurantDto.address` type if it is there.

---

### Step 6 — Error Handling Consistency Check

This step is a cross-cutting verification, not a new implementation:

1. **All new backend service methods** in Steps 3 and 4: confirm they throw `NotFoundException`
   and `ForbiddenException` rather than returning null or silently failing.
2. **All new frontend components** in Steps 3 and 4: confirm they have try-catch blocks with
   `addToast("error", readManageTabError(error))`.
3. **Admin panel edit user form** (Step 1): confirm the editUser catch block uses
   `addToast("error", readErrorMessage(error))` — it should already, but verify.
4. No changes to `ErrorHandlingMiddleware` — it is already complete.

---

## Testing Notes

- **Phone number**: edit a user in admin panel, add a phone number, save, verify it persists
  and is shown on subsequent form open.
- **Plan names**: assign a plan to an owner via admin panel, then view the owner — plan name
  should appear in active plan section and in history.
- **Menu image delete**: upload a dish image for a menu item, navigate to Photos section,
  delete it — verify it disappears and backend confirms it is gone.
- **Section remove**: create a menu section with items, click Remove Section — verify the
  section and its items are gone.
- **Formatted address**: open owner details form, verify no "Formatted Address" input exists.
  Update city/postal code, save, reload — verify the displayed composed address updates.
- **Error handling**: submit an empty required field — verify a toast appears. Trigger a
  server error (e.g., invalid data) — verify a toast appears with a meaningful message.

---

## Key File Locations

| File | Purpose |
|------|---------|
| `backend/src/CravePlan.Domain/Entities/Address.cs` | Remove FormattedAddress stored field |
| `backend/src/CravePlan.Domain/Entities/OwnerPlan.cs` | Add Plan navigation property |
| `backend/src/CravePlan.Domain/Interfaces/IUserService.cs` | Add phoneNumber param |
| `backend/src/CravePlan.Application/DTOs/Admin/UpdateUserDto.cs` | Add PhoneNumber |
| `backend/src/CravePlan.Application/DTOs/Admin/UserDto.cs` | Add PhoneNumber |
| `backend/src/CravePlan.Application/DTOs/OwnerPlans/OwnerPlanDto.cs` | Add PlanName |
| `backend/src/CravePlan.Application/Mapping/PlanMappingProfile.cs` | Map PlanName |
| `backend/src/CravePlan.Application/Services/AdminUserService.cs` | Pass phoneNumber |
| `backend/src/CravePlan.Application/Services/MenuService.cs` | New delete methods |
| `backend/src/CravePlan.Application/Services/RestaurantService.cs` | Fix Address ctor calls |
| `backend/src/CravePlan.Infrastructure/Identity/IdentityUserService.cs` | Set phone in update |
| `backend/src/CravePlan.Infrastructure/<OwnerPlanRepo>.cs` | Add .Include(Plan) |
| `backend/src/CravePlan.Api/Controllers/MenusController.cs` | New delete endpoints |
| `frontend/src/pages/Admin/AdminUsersPage.tsx` | Add PhoneNumber field |
| `frontend/src/pages/Admin/AdminOwnersPage.tsx` | Show planName |
| `frontend/src/pages/Owner/ManageTab/RestaurantDetailsSection.tsx` | Remove formattedAddress |
| `frontend/src/pages/Owner/ManageTab/MenusSection/DishImageGallery.tsx` | Add delete button |
| `frontend/src/pages/Owner/ManageTab/MenusSection/PhotosSectionContent.tsx` | Wire delete |
| `frontend/src/pages/Owner/ManageTab/MenusSection/MenuItemSectionContent.tsx` | Remove Section btn |
| `frontend/src/services/menuService.ts` | Add deleteDishImageAssignment |
