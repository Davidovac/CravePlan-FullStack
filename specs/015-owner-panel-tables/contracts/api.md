# API Contract: Owner Panel — Tables Section

**Feature Branch**: `015-owner-panel-tables`
**Base URL**: `/api/restaurants`
**Auth**: All endpoints require `Authorization: Bearer {token}` with `OwnerOnly` policy  
**Content-Type**: `application/json`

---

## Endpoints

### GET `/api/restaurants/{restaurantId}/tables`

Retrieve all tables for the specified restaurant.

**Authorisation**: OwnerOnly — the authenticated owner must own the restaurant.

**Path Parameters**:

| Parameter | Type | Required | Description |
|---|---|---|---|
| `restaurantId` | `Guid` | Yes | Restaurant identifier |

**Response: 200 OK**

```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "restaurantId": "2fa85f64-5717-4562-b3fc-2c963f66afa5",
    "maxGuests": 4,
    "minGuests": null,
    "placedAt": 2,
    "smokingArea": false,
    "code": "2-01",
    "reservableFrom": null,
    "reservableTo": null
  },
  {
    "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "restaurantId": "2fa85f64-5717-4562-b3fc-2c963f66afa5",
    "maxGuests": 8,
    "minGuests": 6,
    "placedAt": 3,
    "smokingArea": true,
    "code": "3-01",
    "reservableFrom": "16:00:00",
    "reservableTo": "22:00:00"
  }
]
```

Returns an empty array `[]` if the restaurant has no tables. Tables are ordered by `code` ascending.

**Error Responses**:

| Status | Condition |
|---|---|
| 401 | No valid JWT token |
| 403 | Authenticated user is not an owner, or does not own this restaurant |
| 404 | `restaurantId` does not match any restaurant |

---

### PUT `/api/restaurants/{restaurantId}/tables`

Create a new batch of tables **or** update/reconcile an existing batch.

**Authorisation**: OwnerOnly — the authenticated owner must own the restaurant.

**Path Parameters**:

| Parameter | Type | Required | Description |
|---|---|---|---|
| `restaurantId` | `Guid` | Yes | Restaurant identifier |

**Request Body** (`UpdateTableBatchDto`):

```json
{
  "batchIds": null,
  "tableCount": 3,
  "placedAt": 2,
  "maxGuests": 6,
  "minGuests": 5,
  "smokingArea": false,
  "isRegularTimes": false,
  "reservableFrom": "16:00:00",
  "reservableTo": "22:00:00"
}
```

| Field | Type | Required | Description |
|---|---|---|---|
| `batchIds` | `Guid[]` \| `null` | No | `null` or omitted = **create mode**. Populated array = **edit mode** (IDs of the tables to reconcile). |
| `tableCount` | `int` | Yes | Number of table instances to end up with. Must be ≥ 1. |
| `placedAt` | `int` | Yes | `TablePlacement` enum integer value (0–7). |
| `maxGuests` | `int` | Yes | Maximum guest capacity. Must be ≥ 1. |
| `minGuests` | `int?` | No | Minimum guest capacity. When provided: > 0 and ≤ `maxGuests`. |
| `smokingArea` | `bool` | Yes | Whether the table area permits smoking. |
| `isRegularTimes` | `bool` | Yes | `true` = regular business hours (no custom window). `false` = custom time window required. |
| `reservableFrom` | `string?` | Conditional | `"HH:mm:ss"` format. Required when `isRegularTimes = false`. |
| `reservableTo` | `string?` | Conditional | `"HH:mm:ss"` format. Required when `isRegularTimes = false`. Must be after `reservableFrom`. |

---

**Create mode** (`batchIds` = `null` or omitted):

The service creates exactly `tableCount` new `Table` records, all sharing the supplied properties.
Codes are auto-generated as `{placedAt}-{NN}` starting from the next available sequence number for
that placement (e.g., if two Terrace tables `2-01` and `2-02` already exist, the next batch starts
at `2-03`).

---

**Edit mode** (`batchIds` is a non-empty array):

The service reconciles the count:

- **Same count**: All `batchIds` tables are updated with the new properties. No records are created or deleted.
- **Higher count**: All existing `batchIds` tables are updated; `(tableCount - batchIds.length)` new tables are created continuing the sequence.
- **Lower count**: `(batchIds.length - tableCount)` tables with the **highest** sequence numbers in the batch are deleted; the remaining are updated.
- **Placement change**: If `placedAt` differs from the existing records' placement, all `batchIds` records are deleted and `tableCount` new records are created under the new placement.

---

**Response: 200 OK**

Returns the **full updated table list** for the restaurant after the operation (same shape as `GET`).

```json
[
  {
    "id": "...",
    "restaurantId": "...",
    "maxGuests": 6,
    "minGuests": 5,
    "placedAt": 2,
    "smokingArea": false,
    "code": "2-01",
    "reservableFrom": "16:00:00",
    "reservableTo": "22:00:00"
  }
]
```

**Error Responses**:

| Status | Condition |
|---|---|
| 400 | Request body fails validation (invalid `tableCount`, `placedAt` out of enum range, `reservableFrom` ≥ `reservableTo` when custom times required, etc.) |
| 401 | No valid JWT token |
| 403 | Authenticated user is not an owner, or does not own this restaurant |
| 404 | `restaurantId` not found, or one or more `batchIds` not found under this restaurant |
| 422 | `tableCount` would exceed plan's table resource limit (if plan enforcement is active) |

---

## DTO Shapes (Summary)

### `TableDto` (Response)

| Field | Type | Notes |
|---|---|---|
| `id` | `string` (UUID) | |
| `restaurantId` | `string` (UUID) | |
| `maxGuests` | `number` | |
| `minGuests` | `number \| null` | |
| `placedAt` | `number` | Integer enum value — see TablePlacement |
| `smokingArea` | `boolean` | |
| `code` | `string` | Format: `"{placementIndex}-{NN}"` |
| `reservableFrom` | `string \| null` | `"HH:mm:ss"` |
| `reservableTo` | `string \| null` | `"HH:mm:ss"` |

### `UpdateTableBatchDto` (Request)

| Field | Type | Required |
|---|---|---|
| `batchIds` | `string[] \| null` | No |
| `tableCount` | `number` (int ≥ 1) | Yes |
| `placedAt` | `number` (0–7) | Yes |
| `maxGuests` | `number` (int ≥ 1) | Yes |
| `minGuests` | `number \| null` | No |
| `smokingArea` | `boolean` | Yes |
| `isRegularTimes` | `boolean` | Yes |
| `reservableFrom` | `string \| null` | Conditional |
| `reservableTo` | `string \| null` | Conditional |

---

## TablePlacement Enum Reference

| Integer | Name |
|---|---|
| 0 | Indoor |
| 1 | Bar |
| 2 | Terrace |
| 3 | Patio |
| 4 | Rooftop |
| 5 | Outdoor |
| 6 | PrivateRoom |
| 7 | Lounge |
