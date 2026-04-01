# Quickstart: Owner Panel — Manage Tab Restaurant UI

**Branch**: `011-owner-manage-restaurant`

---

## Developer Quick Reference

### What This Feature Delivers

The Owner Panel's **Manage tab** — previously an empty placeholder in `OwnerDashboard.tsx` — is replaced with a fully functional restaurant management UI:

- **Right sidebar**: gradient-hover restaurant cards + "New Restaurant" button
- **Content area Section 1**: Images row, all restaurant details + toggle switches, tag manager — with Save
- **Content area Sections 2 & 3**: Empty placeholders for Menus and Reservations (future iterations)

---

## Running the Stack

```bash
# Backend (from /backend)
dotnet run --project src/CravePlan.Api

# Frontend (from /frontend)
npm run dev
```

---

## New Endpoints to Exercise

### Upload an image
```http
POST /api/restaurants/{restaurantId}/images
Content-Type: multipart/form-data

form-data: file = <image file>
```
Returns:
```json
{ "imageUrl": "/images/restaurant-uploads/{restaurantId}/{filename}" }
```

### Delete an image
```http
DELETE /api/restaurants/{restaurantId}/images
Content-Type: application/json

{ "imageUrl": "/images/restaurant-uploads/{restaurantId}/{filename}" }
```
Returns: `204 No Content`

### Publish / Unpublish (existing)
```http
POST /api/restaurants/{restaurantId}/publish
POST /api/restaurants/{restaurantId}/unpublish
```

### Save with tags (extended PUT)
```http
PUT /api/restaurants/{restaurantId}
Content-Type: application/json

{
  "name": "...",
  "tagIds": ["guid1", "guid2"],
  "customTags": [{ "tagTypeId": "custom-type-guid", "value": "My custom tag" }],
  ... (all required fields)
}
```

---

## EF Core Migration

After implementing the `RestaurantTag` entity changes, apply the migration:

```bash
# From /backend
dotnet ef migrations add AddImageEndpointsAndRestaurantTagExtension \
  --project src/CravePlan.Infrastructure \
  --startup-project src/CravePlan.Api

dotnet ef database update \
  --project src/CravePlan.Infrastructure \
  --startup-project src/CravePlan.Api
```

Migration changes:
- `RestaurantTags` table: drop composite PK, add surrogate `Id UUID`, nullable `TagId`, add `CustomTagTypeId UUID NULL`, `CustomValue TEXT NULL`, check constraint

---

## Frontend Component Tree (new)

```text
OwnerDashboard.tsx
└── ManageTab/
    ├── ManageTab.tsx              ← Grid: sidebar + content
    ├── ManageTab.module.scss
    ├── RestaurantSidebarCard.tsx  ← Gradient hover card
    ├── RestaurantSidebarCard.module.scss
    ├── RestaurantDetailsSection.tsx  ← Section 1 wrapper + Save
    ├── RestaurantDetailsSection.module.scss
    ├── ImageRow.tsx               ← Slider + Add tile + thumbnails
    ├── ImageRow.module.scss
    ├── ToggleSwitch.tsx           ← IsPublished & ReservationEnabled
    ├── ToggleSwitch.module.scss
    ├── TagManager.tsx             ← Type picker + multi-select/text + chips
    ├── TagManager.module.scss
    ├── TagChip.tsx                ← Removable chip
    └── TagChip.module.scss
```

---

## Key State Flows

### "Select restaurant" flow
1. `ManageTab` mounts, calls `getMyRestaurants()`
2. First item auto-selected → `selected` state set → `RestaurantDetailsSection` renders with that restaurant
3. User clicks a different card → `selected` updated → section re-renders

### "Save" flow
1. User edits fields, adds/removes tags, picks thumbnail — all in local component state
2. User clicks Save → `PUT /api/restaurants/{id}` with full updated DTO (including `tagIds[]` and `customTags[]`)
3. Success → optimistic update to sidebar card name if changed; full `RestaurantDetailDto` returned and state refreshed

### "Toggle IsPublished" flow
1. User clicks toggle → immediate `POST .../publish` or `.../unpublish`
2. On success → local `isPublished` state flipped; no Save required
3. On error → toggle reverted; toast error shown

### "Upload image" flow
1. User clicks Add Image tile → `<input type="file" accept="image/*">` triggered
2. File selected → `POST .../images` multipart request
3. On success → returned `imageUrl` appended to local `images` state; tile appears immediately
4. On error → toast error; no state change

### "Delete image" flow
1. User clicks × on an image tile → `DELETE .../images` with `{ imageUrl }`
2. On success → tile removed from local state; if deleted image was thumbnail, thumbnail cleared with toast prompt
3. On error → toast error; no state change

---

## SCSS Conventions for This Feature

All new `.module.scss` files must use design tokens from `tokens.scss`:

```scss
@use "@/styles/tokens" as t;

// e.g.:
background: t.$color-surface;
box-shadow: t.$shadow-card;
border-radius: t.$radius-card;
```

Toggle switch uses a CSS-only implementation:
- `input[type="checkbox"]` hidden, styled `label` as track + thumb
- Track: `$color-primary` (on) / `#ccc` (off)
- Transition: `transform 0.2s ease` on thumb

Gradient card variables fed via inline CSS custom properties from parent:
```scss
.card {
  background: linear-gradient(135deg, var(--grad-start, #f4f1ee), var(--grad-end, #e4572e22));
}
```
