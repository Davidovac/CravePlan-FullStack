# API Contracts: Owner Panel — Work Schedule Section

**Feature Branch**: `014-work-schedule-ui`
**Base URL**: `/api`

---

## GET /restaurants/{id}/schedule

Returns the full work schedule for the specified restaurant, including all 7 entries and the announcement.

### Authorization

- `OwnerOnly` — only the owning user may fetch; admin access via existing `AdminOnly` exemption pattern is not required here.
- The controller validates that the requesting user owns the restaurant (same pattern as other owner-specific restaurant endpoints).

### Path Parameters

| Name | Type | Description |
|---|---|---|
| `id` | `Guid` | Restaurant identifier |

### Response — 200 OK

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "restaurantId": "9b1deb4d-3b7d-4bad-9bdd-2b0d7b3dcb6d",
  "announcement": "Closed for renovation until 15 April.",
  "entries": [
    {
      "id": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
      "dayOfWeek": 1,
      "dayName": "Monday",
      "isDayOff": false,
      "openTime": "09:00:00",
      "closeTime": "22:00:00"
    },
    {
      "id": "...",
      "dayOfWeek": 0,
      "dayName": "Sunday",
      "isDayOff": true,
      "openTime": null,
      "closeTime": null
    }
  ]
}
```

**Note**: `dayOfWeek` follows `System.DayOfWeek` enum: `0 = Sunday`, `1 = Monday`, …, `6 = Saturday`.
`openTime` / `closeTime` use ISO 8601 time string `HH:mm:ss` (no date component).
`announcement` is `null` when not set.

### Response — 404 Not Found

Returned if the restaurant does not exist or the caller does not own it.

---

## PUT /restaurants/{id}/schedule

Replaces all 7 schedule entries and the announcement for the specified restaurant in a single atomic save.

### Authorization

- `OwnerOnly` — controller validates ownership.

### Path Parameters

| Name | Type | Description |
|---|---|---|
| `id` | `Guid` | Restaurant identifier |

### Request Body

```json
{
  "announcement": "Closed for renovation until 15 April.",
  "entries": [
    {
      "entryId": "1b9d6bcd-bbfd-4b2d-9b5d-ab8dfbbd4bed",
      "isDayOff": false,
      "openTime": "09:00:00",
      "closeTime": "22:00:00"
    },
    {
      "entryId": "...",
      "isDayOff": true,
      "openTime": null,
      "closeTime": null
    }
  ]
}
```

**Notes**:
- `announcement` is optional (`null` or omitted = save as null/clear the announcement).
- All 7 entries **must** be included in the request; partial updates are not supported.
  Sending fewer than 7 entries returns `400 Bad Request`.
- `entryId` must match an existing `WorkScheduleEntry.Id` that belongs to the restaurant's
  `WorkSchedule`. Unknown entry IDs return `400 Bad Request`.
- If `isDayOff` is `true`, `openTime` and `closeTime` are ignored even if provided.
- If `isDayOff` is `false` and both `openTime` and `closeTime` are provided, backend
  validates `closeTime > openTime`; violation returns `400 Bad Request` with a descriptive message.

### Response — 200 OK

Same shape as `GET /restaurants/{id}/schedule` — returns the updated schedule.

```json
{
  "id": "...",
  "restaurantId": "...",
  "announcement": "Closed for renovation until 15 April.",
  "entries": [ ... ]
}
```

### Response — 400 Bad Request

Examples:
```json
{ "errors": { "entries[1].closeTime": ["Close Time must be after Open Time."] } }
{ "errors": { "entries": ["All 7 entries must be provided."] } }
```

### Response — 404 Not Found

Returned if the restaurant or its schedule does not exist.

### Response — 403 Forbidden

Returned if the authenticated user does not own the restaurant.
