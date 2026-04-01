# API Contracts: Owner Panel — Menus Section Dashboard

**Feature**: `012-owner-menus-dashboard`  
**Base URL**: `/api`  
**Auth**: Cookie-based session. All owner-facing endpoints require `[Authorize(Policy = "OwnerOnly")]`
with ownership verification (menu → restaurant → owner) matching the existing `RestaurantsController`
pattern.

---

## Extended Existing Endpoints

### `GET /api/restaurants/{restaurantId}/menus`

**Purpose**: List all menus for a restaurant including sections (with `priorityNumber`) and items.  
**Authorization**: Public for published restaurants; owner/admin for unpublished.

**Response** `200 OK` — `MenuDto[]` *(extended)*:
```json
[
  {
    "id": "menu-guid",
    "restaurantId": "restaurant-guid",
    "name": "Lunch",
    "photosPriority": false,
    "sections": [
      {
        "id": "section-guid",
        "menuId": "menu-guid",
        "name": "Main",
        "priorityNumber": 1,
        "items": [
          {
            "id": "item-guid",
            "menuSectionId": "section-guid",
            "name": "Grilled Chicken",
            "description": null,
            "price": 14.50,
            "isAvailable": true,
            "images": [],
            "dietaryFlags": [],
            "allergens": [],
            "sku": null
          }
        ]
      }
    ]
  }
]
```

**New fields vs previous contract**:
- `Menu.photosPriority` (bool) — was absent
- `MenuSection.priorityNumber` (int) — was absent

---

### `POST /api/restaurants/{restaurantId}/menus`

**Purpose**: Create a new named menu **and** its default "Main" section in one atomic operation.  
**Authorization**: Owner of the restaurant.

**Request body**:
```json
{
  "name": "Lunch"
}
```

**Response** `201 Created` — `MenuDto` (see full shape above):
```json
{
  "id": "new-menu-guid",
  "restaurantId": "restaurant-guid",
  "name": "Lunch",
  "photosPriority": false,
  "sections": [
    {
      "id": "new-section-guid",
      "menuId": "new-menu-guid",
      "name": "Main",
      "priorityNumber": 1,
      "items": []
    }
  ]
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `name` is null, empty, or whitespace |
| `403 Forbidden` | Caller does not own the restaurant |
| `404 Not Found` | Restaurant not found |
| `422 Unprocessable Entity` | Owner's plan menu limit reached for this restaurant |

---

## New Endpoints

### `PATCH /api/menus/{menuId}`

**Purpose**: Update one or more top-level menu fields. Both fields are optional; omitting (or sending
`null`) means "no change".  
**Authorization**: Owner of the menu's restaurant.

**Request body** (`UpdateMenuDto`):
```json
{
  "name": "Dinner",
  "photosPriority": true
}
```

Both fields are optional. Send only the field(s) you want to change:
```json
{ "name": "Dinner" }
{ "photosPriority": true }
```

**Response** `200 OK` — `MenuDto` (full shape, sections excluded for brevity):
```json
{
  "id": "menu-guid",
  "restaurantId": "restaurant-guid",
  "name": "Dinner",
  "photosPriority": true,
  "sections": [ "..." ]
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `name` sent but is empty/whitespace |
| `403 Forbidden` | Caller does not own the menu |
| `404 Not Found` | Menu not found |

---

### `PATCH /api/menu-sections/{sectionId}`

**Purpose**: Rename a menu section.  
**Authorization**: Owner of the section's menu's restaurant.

**Request body** (`UpdateMenuSectionDto`):
```json
{
  "name": "Starters"
}
```

**Response** `200 OK` — `MenuSectionDto` (full shape):
```json
{
  "id": "section-guid",
  "menuId": "menu-guid",
  "name": "Starters",
  "priorityNumber": 2,
  "items": [ "..." ]
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `name` is null, empty, or whitespace |
| `400 Bad Request` | A section with the same name (case-insensitive) already exists in this menu |
| `403 Forbidden` | Caller does not own the section |
| `404 Not Found` | Section not found |

---

### `POST /api/menus/{menuId}/sections`

**Purpose**: Create a new menu-item section. `PriorityNumber` is assigned server-side as
`max(existing PriorityNumber for this menu) + 1`.  
**Authorization**: Owner of the menu's restaurant.

**Request body** (`CreateMenuSectionDto` — unchanged):
```json
{
  "name": "Desserts"
}
```

**Response** `201 Created` — `MenuSectionDto`:
```json
{
  "id": "new-section-guid",
  "menuId": "menu-guid",
  "name": "Desserts",
  "priorityNumber": 3,
  "items": []
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `name` is null, empty, or whitespace |
| `400 Bad Request` | Section name already exists in this menu (case-insensitive) |
| `403 Forbidden` | Caller does not own the menu |
| `404 Not Found` | Menu not found |

---

### `PUT /api/menus/{menuId}/sections/reorder`

**Purpose**: Atomically reassign `PriorityNumber` values for all sections of a menu based on the
provided ordered list of section IDs. PriorityNumber 1 is assigned to the first id in the array,
PriorityNumber 2 to the second, and so on.  
**Authorization**: Owner of the menu's restaurant.

**Request body** (`ReorderSectionsDto`):
```json
{
  "sectionIds": [
    "section-guid-B",
    "section-guid-A",
    "section-guid-C"
  ]
}
```

**Response** `200 OK` — `MenuSectionDto[]` (all sections for the menu, now with updated `priorityNumber` values):
```json
[
  { "id": "section-guid-B", "name": "Starters", "priorityNumber": 1, "items": [] },
  { "id": "section-guid-A", "name": "Main",     "priorityNumber": 2, "items": [] },
  { "id": "section-guid-C", "name": "Desserts", "priorityNumber": 3, "items": [] }
]
```

**Validation rules**:
- `sectionIds` must not be null or empty
- `sectionIds` must contain every section ID belonging to `{menuId}` — no partial reorders; prevents
  PriorityNumber gaps
- All IDs must belong to the specified menu

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `sectionIds` is empty |
| `400 Bad Request` | `sectionIds` does not match the complete set of sections for this menu |
| `400 Bad Request` | An ID in `sectionIds` does not belong to this menu |
| `403 Forbidden` | Caller does not own the menu |
| `404 Not Found` | Menu not found |

---

### `PUT /api/menu-sections/{sectionId}/items`

**Purpose**: Batch-save all item rows for a section (upsert semantics). Items with a non-null `id`
are updated; items with a null `id` are created. The full ordered list replaces the logical state
for that section.  
**Authorization**: Owner of the section's menu's restaurant.

**Request body** (`SaveMenuItemsDto`):
```json
{
  "items": [
    { "id": "existing-item-guid", "name": "Grilled Chicken", "price": 14.50 },
    { "id": null,                 "name": "Pasta Carbonara",  "price": 11.00 }
  ]
}
```

**Response** `200 OK` — `MenuItemDto[]` (all items for the section after save):
```json
[
  {
    "id": "existing-item-guid",
    "menuSectionId": "section-guid",
    "name": "Grilled Chicken",
    "description": null,
    "price": 14.50,
    "isAvailable": true,
    "images": [],
    "dietaryFlags": [],
    "allergens": [],
    "sku": null
  },
  {
    "id": "new-item-guid",
    "menuSectionId": "section-guid",
    "name": "Pasta Carbonara",
    "description": null,
    "price": 11.00,
    "isAvailable": true,
    "images": [],
    "dietaryFlags": [],
    "allergens": [],
    "sku": null
  }
]
```

**Validation rules**:
- At least one item in the list
- Each item `name` must not be empty
- Each item `price` must be ≥ 0
- An item with a non-null `id` must belong to this section

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | Any validation rule above violated |
| `403 Forbidden` | Caller does not own the section |
| `404 Not Found` | Section not found |

---

### `POST /api/menus/{menuId}/items/{menuItemId}/images`

**Purpose**: Upload an image for a specific menu item within a menu. Creates both a `DishImage`
record and a `DishImageAssignment` record in one request.  
**Authorization**: Owner of the menu's restaurant.  
**Content-Type**: `multipart/form-data`  
**Max file size**: 5 MB (enforced via `[RequestSizeLimit]`).  
**Allowed extensions**: `.jpg`, `.jpeg`, `.png`, `.webp`

**Request**:
```
POST /api/menus/{menuId}/items/{menuItemId}/images
Content-Type: multipart/form-data

form-data: file = <binary image data>
```

Form field name: `file`

**Response** `201 Created` — `DishImageAssignmentDto`:
```json
{
  "id": "assignment-guid",
  "menuId": "menu-guid",
  "menuItemId": "item-guid",
  "menuItemName": "Grilled Chicken",
  "dishImage": {
    "id": "dish-image-guid",
    "url": "/images/dish-uploads/{menuId}/{filename}",
    "fileName": "chicken.jpg",
    "uploadedAt": "2026-04-01T12:34:56Z"
  },
  "order": 1
}
```

**Business rules**:
- `menuItemId` must belong to a section that is a child of `menuId`
- `Order` is assigned server-side: `count of existing DishImageAssignment rows for this menuItemId + 1`
- Image is stored under `wwwroot/images/dish-uploads/{menuId}/` via `IImageStorageService`

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | No file in form data, or file is empty |
| `400 Bad Request` | Unsupported file extension |
| `403 Forbidden` | Caller does not own the menu |
| `404 Not Found` | Menu or MenuItem not found |
| `422 Unprocessable Entity` | `menuItemId` does not belong to this menu |

---

### `GET /api/menus/{menuId}/dish-images`

**Purpose**: Return all `DishImageAssignment` records for a menu (across all sections), joined with
`DishImage` and the associated `MenuItem` name. Used to populate the Photos section gallery.  
**Authorization**: Same as `GET /api/restaurants/{id}/menus` — public for published menus, owner/admin otherwise.

**Response** `200 OK` — `DishImageAssignmentDto[]`:
```json
[
  {
    "id": "assignment-guid",
    "menuId": "menu-guid",
    "menuItemId": "item-guid",
    "menuItemName": "Grilled Chicken",
    "dishImage": {
      "id": "dish-image-guid",
      "url": "/images/dish-uploads/{menuId}/chicken.jpg",
      "fileName": "chicken.jpg",
      "uploadedAt": "2026-04-01T12:34:56Z"
    },
    "order": 1
  }
]
```

**Sorting**: by `DishImageAssignment.Order` ascending.

**Error responses**:

| Status | Condition |
|--------|-----------|
| `404 Not Found` | Menu not found |
| `403 Forbidden` | Menu's restaurant is not published and caller is not owner/admin |
