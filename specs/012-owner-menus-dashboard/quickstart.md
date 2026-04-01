# Quickstart: Owner Panel — Menus Section Dashboard

**Branch**: `012-owner-menus-dashboard`

---

## What This Feature Delivers

The **Menus section** of the Owner Panel Manage tab — previously a placeholder — is replaced with a
fully functional dual-dashboard UI:

- **Vertical left tab bar**: one tab per saved menu + "+" tab (plan-gated)
- **Horizontal section tab bar**: Photos (virtual, fixed), named sections, "+" tab — appears once a
  menu is selected
- **Content area**: switches between menu name field (tab selected) and section content (section tab selected)
- **Section content**: section name field (auto-save), item rows (name + price + "+ add photo"), Save button
- **Photos section**: aggregated DishImage gallery queried via Menu FK, MenuItem names, PhotosPriority
  checkbox
- **Drag-to-reorder**: section tabs draggable left/right (except Photos); updates `PriorityNumber` server-side

---

## Running the Stack

```bash
# Backend (from /backend)
dotnet run --project src/CravePlan.Api

# Frontend (from /frontend)
npm run dev
```

---

## Applying Migrations

Three migrations must be applied in order:

```bash
# From /backend
dotnet ef database update --project src/CravePlan.Infrastructure --startup-project src/CravePlan.Api
```

Migrations (in order):
1. `AddMenuPhotoPriority` — adds `PhotosPriority BOOLEAN NOT NULL DEFAULT FALSE` to `Menus`
2. `AddMenuSectionPriorityNumber` — adds `PriorityNumber INTEGER NOT NULL DEFAULT 0` to `MenuSections`,
   backfills with row-number per menu
3. `AddDishImageAndAssignment` — creates `DishImages` table and `DishImageAssignments` join entity
   table with unique constraint `{MenuId, MenuItemId, DishImageId}`

---

## New Endpoints to Exercise

### Create a menu (and auto-creates "Main" section)
```http
POST /api/restaurants/{restaurantId}/menus
Content-Type: application/json

{ "name": "Lunch" }
```
Returns `201 Created` with `MenuDto` (includes `photosPriority`, sections with `priorityNumber`).

---

### Rename a menu / toggle PhotosPriority
```http
PATCH /api/menus/{menuId}
Content-Type: application/json

{ "name": "Dinner" }
{ "photosPriority": true }
```
Returns `200 OK` with updated `MenuDto`.

---

### Rename a section
```http
PATCH /api/menu-sections/{sectionId}
Content-Type: application/json

{ "name": "Starters" }
```
Returns `200 OK` with `MenuSectionDto`.

---

### Add a section
```http
POST /api/menus/{menuId}/sections
Content-Type: application/json

{ "name": "Desserts" }
```
Returns `201 Created` with `MenuSectionDto` (PriorityNumber auto-assigned).

---

### Reorder sections (drag-and-drop result)
```http
PUT /api/menus/{menuId}/sections/reorder
Content-Type: application/json

{
  "sectionIds": ["section-b-guid", "section-a-guid", "section-c-guid"]
}
```
Returns `200 OK` with `MenuSectionDto[]` (updated PriorityNumbers 1, 2, 3).

---

### Save all item rows in a section
```http
PUT /api/menu-sections/{sectionId}/items
Content-Type: application/json

{
  "items": [
    { "id": "existing-item-guid", "name": "Grilled Chicken", "price": 14.50 },
    { "id": null, "name": "Pasta Carbonara", "price": 11.00 }
  ]
}
```
Returns `200 OK` with `MenuItemDto[]`.

---

### Upload a dish image
```http
POST /api/menus/{menuId}/items/{menuItemId}/images
Content-Type: multipart/form-data

form-data: file = <image binary>
```
Returns `201 Created` with `DishImageAssignmentDto`.

---

### Get all dish images for a menu (Photos gallery)
```http
GET /api/menus/{menuId}/dish-images
```
Returns `200 OK` with `DishImageAssignmentDto[]` (sorted by `Order`).

---

## Frontend Component Tree

```
ManageTab
└── MenusSection                        (replaces placeholder in ManageTab.tsx)
    ├── MenuVerticalTabs                (left sidebar — menu list + "+" tab)
    └── [when menu selected]
        ├── MenuNameField               (auto-save, visible until a section tab is clicked)
        ├── SectionHorizontalTabs       (drag-reorderable; Photos fixed in slot 0)
        └── [when section tab selected]
            ├── PhotosSectionContent    (when Photos tab active)
            │   ├── DishImageGallery    (scrollable horizontal, with MenuItem name labels)
            │   └── PhotosPriorityToggle
            └── MenuItemSectionContent  (when any other section tab active)
                ├── SectionNameField    (auto-save)
                ├── MenuItemRow[]       (name, price, "+ add photo")
                └── SaveButton
```

---

## Auto-Save Behaviour Reference

| Field | Trigger | API call |
|-------|---------|----------|
| Menu name | 1s debounce after last keystroke | `PATCH /api/menus/{menuId}` |
| Section name | 1s debounce after last keystroke | `PATCH /api/menu-sections/{sectionId}` |
| PhotosPriority checkbox | Immediate on toggle | `PATCH /api/menus/{menuId}` |
| MenuItem rows | **Manual** — Save button only | `PUT /api/menu-sections/{sectionId}/items` |
| Section reorder | On drag drop | `PUT /api/menus/{menuId}/sections/reorder` |

---

## Plan Limit Check

The frontend reads `activePlan.maxMenusPerRestaurant` (already present in `ActivePlanDto`) and
compares it to `menus.length`. When `menus.length >= maxMenusPerRestaurant`, the "+" menu tab is
not rendered (no new menu can be created).

---

## Key Design-Token Usage

| UI element | Token |
|------------|-------|
| Active menu/section tab | `$color-primary` left/bottom border |
| Tab text | `$color-text` |
| Tab bar background | `$color-surface` with `$shadow-card` |
| Save button | `$color-primary` bg |
| "+ add photo" thin button | `$color-accent` outline, smaller padding |
| PhotosPriority checkbox accent | `$color-primary` |
| Section drag handle cursor | `grab` / `grabbing` |
