# API Contracts: Owner Panel — Manage Tab Restaurant UI

**Feature**: `011-owner-manage-restaurant`
**Base URL**: `/api`
**Auth**: Cookie-based session. All owner-facing endpoints require `[Authorize(Policy = "OwnerOnly")]` or `[Authorize]` with ownership verification — matching existing `RestaurantsController` pattern.

---

## Existing Endpoints — Extended

### `PUT /api/restaurants/{id}` ← extended body

**Purpose**: Update restaurant details, images, thumbnail, and tags in one atomic save.  
**Authorization**: Owner of the restaurant (or Admin).

**Request body (new fields in bold)**:
```json
{
  "name": "Bella Cucina",
  "phoneNumber": "+381 11 123 4567",
  "description": "Authentic Italian dining in the heart of Belgrade.",
  "website": "https://bellacucina.rs",
  "email": "info@bellacucina.rs",
  "images": [
    "/images/restaurant-uploads/3f2a.../photo1.jpg",
    "/images/restaurant-uploads/3f2a.../photo2.jpg"
  ],
  "thumbnail": "/images/restaurant-uploads/3f2a.../photo1.jpg",
  "reservationEnabled": true,
  "address": {
    "streetAndNumber": "Knez Mihailova 14",
    "city": "Belgrade",
    "postalCode": "11000",
    "formattedAddress": "Knez Mihailova 14, 11000 Belgrade, Serbia"
  },
  "coordinates": null,
  "tagIds": ["a1b2c3d4-...", "e5f6a7b8-..."],
  "customTags": [
    { "tagTypeId": "custom-tagtype-guid-...", "value": "Wood-fired oven" }
  ]
}
```

**Response** `200 OK` — `RestaurantDetailDto` (now includes `tags` array):
```json
{
  "id": "3f2a9c10-...",
  "name": "Bella Cucina",
  "tags": [
    {
      "tagId": "a1b2c3d4-...",
      "tagName": "Italian",
      "tagTypeId": "cuisine-type-guid-...",
      "tagTypeName": "Cuisine",
      "customValue": null
    },
    {
      "tagId": null,
      "tagName": null,
      "tagTypeId": "custom-tagtype-guid-...",
      "tagTypeName": "Custom",
      "customValue": "Wood-fired oven"
    }
  ],
  "... (all other RestaurantDetailDto fields)"
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | Missing required fields (Name, PhoneNumber, Description, Address) |
| `403 Forbidden` | Caller does not own the restaurant and is not Admin |
| `404 Not Found` | Restaurant with `{id}` does not exist |

---

## New Endpoints

### `POST /api/restaurants/{id}/images`

**Purpose**: Upload a single image file for a restaurant. File is stored locally and the URL is returned for the frontend to append to the images array.  
**Authorization**: Owner of the restaurant (or Admin).  
**Content-Type**: `multipart/form-data`  
**Max file size**: 5 MB (enforced via `[RequestSizeLimit]`).  
**Allowed extensions**: `.jpg`, `.jpeg`, `.png`, `.webp`

**Request**:
```
POST /api/restaurants/3f2a9c10-.../images
Content-Type: multipart/form-data

file: <binary image data>
```

Form field name: `file`

**Response** `200 OK`:
```json
{
  "imageUrl": "/images/restaurant-uploads/3f2a9c10-.../a8b3c2d1-photo.jpg"
}
```

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | No file in request, file is empty, unsupported extension, or file exceeds 5 MB |
| `403 Forbidden` | Caller does not own the restaurant |
| `404 Not Found` | Restaurant does not exist |

---

### `DELETE /api/restaurants/{id}/images`

**Purpose**: Immediately remove a single image from the restaurant's image list and delete the physical file. If the deleted image was the restaurant's thumbnail, `Thumbnail` is also cleared.  
**Authorization**: Owner of the restaurant (or Admin).  
**Content-Type**: `application/json`

**Request**:
```
DELETE /api/restaurants/3f2a9c10-.../images
Content-Type: application/json

{
  "imageUrl": "/images/restaurant-uploads/3f2a9c10-.../a8b3c2d1-photo.jpg"
}
```

**Response** `204 No Content` (success — file deleted and restaurant updated)

**Error responses**:

| Status | Condition |
|--------|-----------|
| `400 Bad Request` | `imageUrl` is missing or empty |
| `403 Forbidden` | Caller does not own the restaurant |
| `404 Not Found` | Restaurant does not exist, or `imageUrl` is not in the restaurant's images list |

---

## Existing Endpoints — Unchanged (referenced for completeness)

### `POST /api/restaurants/{id}/publish`
Immediately publishes the restaurant. Called when owner toggles `IsPublished` from off → on.

**Response** `200 OK`: `{ "isPublished": true }`

### `POST /api/restaurants/{id}/unpublish`
Immediately unpublishes the restaurant. Called when owner toggles `IsPublished` from on → off.

**Response** `200 OK`: `{ "isPublished": false }`

### `GET /api/restaurants/mine`
Returns all `RestaurantDetailDto[]` for the current owner. Used to populate the sidebar card list on Manage tab load.

**Response** `200 OK`: `RestaurantDetailDto[]` (now includes `tags` array per item)

### `POST /api/restaurants`
Creates a new restaurant. Called when owner completes the "New Restaurant" blank form and clicks Save.

**Response** `201 Created` with Location header and `RestaurantDetailDto` body.

---

## Frontend Service Changes

### `restaurantService.ts` — new/modified functions

```typescript
// NEW
export async function unpublishRestaurant(id: string): Promise<void>
export async function uploadRestaurantImage(id: string, file: File): Promise<{ imageUrl: string }>
export async function deleteRestaurantImage(id: string, imageUrl: string): Promise<void>
```

`uploadRestaurantImage` sends `multipart/form-data` using `FormData`:
```typescript
const form = new FormData();
form.append("file", file);
await apiClient.post(`/restaurants/${id}/images`, form, {
  headers: { "Content-Type": "multipart/form-data" }
});
```
