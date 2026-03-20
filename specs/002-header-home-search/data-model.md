# Data Model: CravePlan — Header & Home Page with Search

**Phase**: 1  
**Feature**: [plan.md](plan.md)  
**Date**: 2026-03-20

## Summary

This feature is a **pure frontend UI shell**. It introduces no data entities, no database schema
changes, and no API endpoints. The data model for CravePlan (Restaurants, Bookings, Users, etc.)
will be defined in the first backend feature.

No data model work is required or produced for this iteration.

## Future Entities (out of scope — for awareness only)

The following entities are anticipated for future features and are documented here to inform the
header/home page shell design (e.g., avoiding hardcoded navigation that contradicts future data
structures):

| Entity | Anticipated Feature | Relevance to this feature |
|---|---|---|
| `User` | Authentication feature | Login link stub points to `/login` — no user model needed yet |
| `Restaurant` | Search & Browse feature | Search bar submit target — no model needed; event captured but not processed |
| `Booking` | Booking flow feature | None — out of scope for this iteration |

## Routing State (client-side only)

The only "state" introduced in this feature is ephemeral client-side UI state — no persistence:

| State | Component | Type | Persistence |
|---|---|---|---|
| `isMenuOpen` | `Header` | `boolean` | In-memory (React `useState`) |
| `searchQuery` | `SearchBar` | `string` | In-memory (React `useState`) |

Neither value is stored, sent to an API, or persisted across sessions in this iteration.
