# API Contracts: CravePlan — Owner, Restaurant Domain Model & Infrastructure

**Branch**: `007-owner-restaurant-domain` | **Date**: 2026-03-25

All endpoints follow existing project conventions:
- Base URL: `/api`
- Auth: HttpOnly JWT cookie (`accessToken`) sent via `withCredentials: true`
- Error shape: `{ "errors": ["message"] }` (consistent with existing pattern)
- Dates: ISO 8601 UTC strings
- All GUIDs as lowercase hyphenated strings
- 401 → returned when cookie is absent/expired; axiosConfig interceptor will clear session and redirect to `/login`

---

## Owners

### `GET /api/owners`
**Auth**: Administrator  
**Response 200**:
```json
[
  {
    "id": "guid",
    "userId": "string",
    "createdAt": "2026-03-25T12:00:00Z"
  }
]
```

### `GET /api/owners/{id:guid}`
**Auth**: Administrator  
**Response 200**: single owner object (same shape as above)  
**Response 404**: `{ "errors": ["Owner not found."] }`

### `POST /api/owners`
**Auth**: Administrator  
**Request body**:
```json
{ "userId": "string (required)" }
```
**Response 201**: created owner object + `Location` header  
**Response 400**: `{ "errors": ["User with the given userId does not exist."] }`  
**Response 409**: `{ "errors": ["An owner for this user already exists."] }`

### `PUT /api/owners/{id:guid}`
**Auth**: Administrator  
**Request body**: `{}` (placeholder; no mutable fields yet, matching Customer pattern)  
**Response 200**: updated owner object  
**Response 404**: `{ "errors": ["Owner not found."] }`

### `DELETE /api/owners/{id:guid}`
**Auth**: Administrator  
**Response 204**: no content  
**Response 404**: `{ "errors": ["Owner not found."] }`

---

## Plans

### `GET /api/plans`
**Auth**: Administrator  
**Response 200**:
```json
[
  {
    "id": "guid",
    "name": "string",
    "description": "string",
    "maxRestaurants": 5,
    "maxMenusPerRestaurant": 3,
    "price": 1990.00,
    "reservationEnabled": true,
    "trialDays": 14,
    "isActive": true,
    "createdAt": "2026-03-25T12:00:00Z",
    "features": { "analyticsEnabled": true, "supportLevel": "email" }
  }
]
```

### `GET /api/plans/{id:guid}`
**Auth**: Administrator  
**Response 200**: single plan object  
**Response 404**: `{ "errors": ["Plan not found."] }`

### `POST /api/plans`
**Auth**: Administrator  
**Request body**:
```json
{
  "name": "string (required)",
  "description": "string (required)",
  "maxRestaurants": 5,
  "maxMenusPerRestaurant": 3,
  "price": 1990.00,
  "reservationEnabled": true,
  "trialDays": 14,
  "isActive": true,
  "features": {}
}
```
**Response 201**: created plan object + `Location` header  
**Response 400**: validation errors

### `PUT /api/plans/{id:guid}`
**Auth**: Administrator  
**Request body**: same shape as POST (all fields optional, patch semantics)  
**Response 200**: updated plan object  
**Response 404**: `{ "errors": ["Plan not found."] }`

### `DELETE /api/plans/{id:guid}`
**Auth**: Administrator  
**Response 204**: no content  
**Response 404**: `{ "errors": ["Plan not found."] }`  
**Response 409**: `{ "errors": ["Plan cannot be deleted while active OwnerPlans reference it."] }`

---

## OwnerPlans

### `GET /api/owners/{ownerId:guid}/plans`
**Auth**: Administrator  
**Response 200**: list of OwnerPlan objects for the owner

### `GET /api/owners/{ownerId:guid}/plans/active`
**Auth**: Administrator OR the Owner themselves  
**Response 200**:
```json
{
  "id": "guid",
  "ownerId": "guid",
  "planId": "guid",
  "planName": "string",
  "createdAt": "...",
  "startedAt": "...",
  "expiresAt": "...",
  "trialEndsAt": null,
  "maxRestaurants": 5,
  "maxMenusPerRestaurant": 3,
  "reservationEnabled": true,
  "isActive": true,
  "isCancelled": false,
  "cancelledAt": null,
  "autoRenew": true,
  "effectiveFeatures": { "analyticsEnabled": true }
}
```
`effectiveFeatures` = `featuresSnapshot` merged with `featuresOverrides` (server-computed, not a DB column)  
**Response 404**: `{ "errors": ["No active plan found for this owner."] }`

### `POST /api/owners/{ownerId:guid}/plans`
**Auth**: Administrator  
**Request body**:
```json
{
  "planId": "guid (required)",
  "startedAt": "2026-03-25T12:00:00Z",
  "autoRenew": true
}
```
**Response 201**: created OwnerPlan object  
**Response 409**: `{ "errors": ["Owner already has an active plan. Cancel the current plan first."] }`

### `POST /api/owners/{ownerId:guid}/plans/{ownerPlanId:guid}/cancel`
**Auth**: Administrator  
**Response 200**: updated OwnerPlan showing `isCancelled: true`, `isActive: false`  
**Response 404**: not found  
**Response 422**: `{ "errors": ["OwnerPlan is already cancelled."] }`

---

## Restaurants

### `GET /api/restaurants`
**Auth**: Anonymous (public listing)  
**Query params**: `?tagSlug=italian&page=1&pageSize=20`  
**Response 200**: paginated list; only `IsPublished=true AND IsSuspended=false` rows  
```json
{
  "items": [
    {
      "id": "guid",
      "name": "string",
      "thumbnail": "url",
      "averageRating": 4.3,
      "ratingCount": 120,
      "tags": [{ "id": "guid", "name": "Italian", "slug": "italian", "icon": "🍕" }],
      "address": {
        "streetAndNumber": "string",
        "city": "string",
        "postalCode": "string",
        "formattedAddress": "string"
      },
      "coordinates": { "latitude": 44.8178, "longitude": 20.4569 },
      "reservationEnabled": true
    }
  ],
  "totalCount": 42,
  "page": 1,
  "pageSize": 20
}
```

### `GET /api/restaurants/{id:guid}`
**Auth**: Anonymous (public)  
**Response 200**: full restaurant detail including address, tags, reservation flag  
**Response 404**: not found OR restaurant is unpublished/suspended (returns 404 to mask existence)

### `GET /api/owners/{ownerId:guid}/restaurants`
**Auth**: Owner (own restaurants) OR Administrator  
**Response 200**: all restaurants for owner (including unpublished)

### `POST /api/owners/{ownerId:guid}/restaurants`
**Auth**: Owner (self) OR Administrator  
**Request body**:
```json
{
  "name": "string (required)",
  "phoneNumber": "string (required)",
  "description": "string (required)",
  "website": "string?",
  "email": "string?",
  "reservationEnabled": true,
  "address": {
    "streetAndNumber": "string (required)",
    "city": "string (required)",
    "postalCode": "string (required)",
    "formattedAddress": "string (required)"
  },
  "coordinates": {
    "latitude": 44.8178,
    "longitude": 20.4569
  }
}
```
**Response 201**: created restaurant (unpublished state)  
**Response 422**: `{ "errors": ["Restaurant limit reached for current plan. Upgrade to add more restaurants."] }`  
**Response 403**: insufficient permissions

### `PUT /api/restaurants/{id:guid}`
**Auth**: Owner (own restaurant) OR Administrator  
**Request body**: any updatable fields (name, phone, description, website, email, images, thumbnail, reservationEnabled, address, coordinates)  
**Response 200**: updated restaurant  
**Response 404**: not found

### `POST /api/restaurants/{id:guid}/publish`
**Auth**: Owner (own restaurant)  
**Response 200**: `{ "isPublished": true }`  
**Response 422**: `{ "errors": ["Restaurant cannot be published without an address."] }`

### `POST /api/restaurants/{id:guid}/unpublish`
**Auth**: Owner (own restaurant)  
**Response 200**: `{ "isPublished": false }`

### `POST /api/restaurants/{id:guid}/suspend`
**Auth**: Administrator  
**Response 200**: `{ "isSuspended": true }`

### `POST /api/restaurants/{id:guid}/unsuspend`
**Auth**: Administrator  
**Response 200**: `{ "isSuspended": false }`

### `DELETE /api/restaurants/{id:guid}`
**Auth**: Owner (own restaurant) OR Administrator  
**Response 204**: no content

---

## Work Schedule

### `GET /api/restaurants/{restaurantId:guid}/schedule`
**Auth**: Owner (own) OR Anonymous (read)  
**Response 200**:
```json
{
  "id": "guid",
  "restaurantId": "guid",
  "entries": [
    {
      "id": "guid",
      "dayOfWeek": 1,
      "dayName": "Monday",
      "isDayOff": false,
      "openTime": "09:00",
      "closeTime": "22:00"
    }
  ]
}
```

### `PUT /api/restaurants/{restaurantId:guid}/schedule/entries/{entryId:guid}`
**Auth**: Owner (own restaurant)  
**Request body**:
```json
{
  "isDayOff": false,
  "openTime": "09:00",
  "closeTime": "22:00"
}
```
**Response 200**: updated entry  
**Response 422**: `{ "errors": ["OpenTime must be before CloseTime."] }` (if times invalid)

---

## Tables

### `GET /api/restaurants/{restaurantId:guid}/tables`
**Auth**: Owner (own) OR Anonymous  
**Response 200**: list of table objects

### `POST /api/restaurants/{restaurantId:guid}/tables`
**Auth**: Owner (own restaurant)  
**Request body**:
```json
{
  "maxGuests": 4,
  "minGuests": null,
  "placedAt": 0,
  "smokingArea": false,
  "reservableFrom": null,
  "reservableTo": null
}
```
**Response 201**: created table with auto-generated `code`  
```json
{
  "id": "guid",
  "restaurantId": "guid",
  "maxGuests": 4,
  "minGuests": null,
  "placedAt": 0,
  "placedAtName": "Indoor",
  "smokingArea": false,
  "code": "0-01",
  "reservableFrom": null,
  "reservableTo": null
}
```

### `PUT /api/restaurants/{restaurantId:guid}/tables/{id:guid}`
**Auth**: Owner (own restaurant)  
**Response 200**: updated table

### `DELETE /api/restaurants/{restaurantId:guid}/tables/{id:guid}`
**Auth**: Owner (own restaurant)  
**Response 204**: no content

---

## Menus

### `GET /api/restaurants/{restaurantId:guid}/menus`
**Auth**: Anonymous  
**Response 200**: list of menus with sections and items

### `POST /api/restaurants/{restaurantId:guid}/menus`
**Auth**: Owner (own restaurant)  
**Request body**: `{ "name": "string (required)" }`  
**Response 201**: created menu  
**Response 422**: `{ "errors": ["Menu limit reached for current plan."] }`

### `POST /api/restaurants/{restaurantId:guid}/menus/{menuId:guid}/sections`
**Auth**: Owner (own restaurant)  
**Request body**: `{ "name": "string (required)" }`  
**Response 201**: created section

### `POST /api/restaurants/{restaurantId:guid}/menus/{menuId:guid}/sections/{sectionId:guid}/items`
**Auth**: Owner (own restaurant)  
**Request body**:
```json
{
  "name": "string (required)",
  "description": "string?",
  "price": 850.00,
  "isAvailable": true,
  "images": [],
  "dietaryFlags": ["vegan"],
  "allergens": [
    { "name": "Gluten", "ingredient": "Wheat flour" }
  ],
  "sku": "string?"
}
```
**Response 201**: created item

### `PUT /api/restaurants/{restaurantId:guid}/menus/{menuId:guid}/sections/{sectionId:guid}/items/{itemId:guid}`
**Auth**: Owner  
**Response 200**: updated item

### `DELETE` endpoints for menu/section/item: follow same auth + 204 response pattern.

---

## Tags

### `GET /api/tags`
**Auth**: Anonymous  
**Query params**: `?typeId=guid&active=true`  
**Response 200**:
```json
[
  {
    "id": "guid",
    "tagTypeId": "guid",
    "tagTypeName": "cuisine",
    "name": "Italian",
    "slug": "italian",
    "icon": "🍕",
    "isActive": true,
    "createdAt": "..."
  }
]
```

### `GET /api/tags/{id:guid}`
**Auth**: Anonymous  
**Response 200**: single tag

### `POST /api/tags`
**Auth**: Administrator  
**Request body**:
```json
{
  "tagTypeId": "guid (required)",
  "name": "string (required)",
  "slug": "string (required)",
  "icon": "string?",
  "isActive": true
}
```
**Response 201**: created tag  
**Response 409**: `{ "errors": ["A tag with this slug already exists."] }`

### `PUT /api/tags/{id:guid}`
**Auth**: Administrator  
**Response 200**: updated tag

### `DELETE /api/tags/{id:guid}`
**Auth**: Administrator  
**Response 204**: no content  
**Response 409**: `{ "errors": ["Tag cannot be deleted while associated with restaurants."] }`

---

## TagTypes

### `GET /api/tag-types`
**Auth**: Anonymous  
**Response 200**: list of all tag types

### `POST /api/tag-types`
**Auth**: Administrator  
**Request body**: `{ "name": "string (required)" }`  
**Response 201**: created tag type  
**Response 409**: duplicate name

### `DELETE /api/tag-types/{id:guid}`
**Auth**: Administrator  
**Response 204**: no content  
**Response 409**: `{ "errors": ["TagType cannot be deleted while tags reference it."] }`

---

## Restaurant Tags (Association)

### `POST /api/restaurants/{restaurantId:guid}/tags`
**Auth**: Owner (own restaurant)  
**Request body**: `{ "tagId": "guid (required)" }`  
**Response 201**: `{ "restaurantId": "guid", "tagId": "guid" }`  
**Response 409**: already associated

### `DELETE /api/restaurants/{restaurantId:guid}/tags/{tagId:guid}`
**Auth**: Owner (own restaurant)  
**Response 204**: no content
